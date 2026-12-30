namespace PumpBot;

/// <summary>지정 코인: 지정가에 분할 매수, 목표가(또는 손절가)에 전량 매도. 자동매매 조건과 별개</summary>
public sealed partial class Bot
{
    private readonly HashSet<string> _planTargetWarned = new();
    private readonly Dictionary<string, TradePlan> _plans = new();     // 이번 실행에서 감시할 계획
    private List<TradePlan> _allPlans = new();
    private readonly Dictionary<string, DateTime> _planRetryAt = new();

    public static string PlanPath => Path.Combine(Path.GetDirectoryName(CsvPath) ?? "", "plans.json");

    private void LoadPlans()
    {
        lock (_lock)
        {
            try { _allPlans = TradePlan.LoadAll(PlanPath); }
            catch (Exception ex) { Log("[Limit] Could not read the list: " + ex.Message); return; }
            foreach (var plan in _allPlans.Where(p => p.Enabled))
            {
                plan.Mint = plan.Mint.Trim();
                if (plan.Validate() is { } error) { Log($"[Limit] {PlanName(plan)} skipped: {error}"); continue; }
                if (plan.Filled > 0) { Log($"[Limit] {PlanName(plan)} skipped: it has earlier buys. Check the wallet, then 'Reset progress'."); continue; }
                _plans[plan.Mint] = plan;
                Log($"[Limit] {PlanName(plan)}  buy {plan.Buys} ({plan.SolEach} SOL each) → target +{plan.TargetPct}%"
                    + (plan.StopPct.Trim().Length > 0 ? $", stop -{plan.StopPct}%" : ", no stop loss")
                    + (plan.TrailPct.Trim().Length > 0 ? $", sell on {plan.TrailPct}% drop from peak" : ""));
            }
        }
    }

    private static string PlanName(TradePlan p) => p.Name.Trim().Length > 0 ? p.Name.Trim() : Short(p.Mint);

    private void SavePlans()
    {
        try { TradePlan.SaveAll(PlanPath, _allPlans); }
        catch (Exception ex) { Log("[Limit] Failed to save progress: " + ex.Message); }
    }

    /// <summary>계획이 끝남: 목록에서 '사용'을 끔</summary>
    private void EndPlan(string mint)
    {
        _plans.Remove(mint);
        _planSellNow.Remove(mint);
        if (_allPlans.FirstOrDefault(x => x.Mint == mint) is not { } plan) return;
        plan.Enabled = false;
        plan.Filled = 0;
        SavePlans();
        Log($"[Limit] {PlanName(plan)} done — select the row and press Start to use it again.");
    }

    /// <summary>새 가격을 받았을 때 (호출자가 _lock 을 잡고 있어야 함)</summary>
    private void RunPlan(TradePlan plan, double mc, bool complete)
    {
        string mint = plan.Mint;
        _pos.TryGetValue(mint, out var p);
        if (_pending.Contains(mint) || p?.Closing == true) return;
        if (p != null && !p.Plan) return;                    // 같은 코인을 다른 방식으로 보유 중이면 손대지 않음

        if (complete)                                        // 졸업하면 커브 시세가 없음
        {
            Log($"[Limit] {PlanName(plan)} graduated coin, no curve price.");
            if (p != null) BeginExit(p, p.PeakMcap > 0 ? p.PeakMcap : p.EntryMcap, "Graduated", DateTime.UtcNow);
            else EndPlan(mint);
            return;
        }
        if (mc <= 0) return;

        if (p != null)
        {
            p.PeakMcap = mc;                                 // 마지막 시세 기억
            p.PeakSinceBuy = Math.Max(p.PeakSinceBuy, mc);
            double ret = (mc / p.EntryMcap - 1) * 100;       // 평균 매수가 대비 (수수료 전)
            p.PeakRet = Math.Max(p.PeakRet, ret);
            p.TrailPeak = Math.Max(p.TrailPeak, mc);
            double drop = (1 - mc / p.TrailPeak) * 100;      // 최고 가격에서 내려온 비율
            double target = TradePlan.Percent(plan.TargetPct)!.Value;
            double? stop = TradePlan.Percent(plan.StopPct), trail = TradePlan.Percent(plan.TrailPct);
            if (plan.HoldAbove && !p.BrokeOut && ret >= target - 1e-9)
            {
                p.BrokeOut = true;
                Log($"[Limit] {PlanName(plan)} broke +{target:0.#}% — holding, will sell on a {trail:0.#}% drop from the peak.");
            }
            // 돌파 보류를 쓰면 목표에서 팔지 않고, 돌파한 뒤에만 고점 대비 매도
            if (plan.HoldAbove && !p.BrokeOut) trail = null;
            string? reason = !plan.HoldAbove && ret >= target - 1e-9 ? "Target reached"
                : stop is { } s && ret <= -s + 1e-9 ? "Limit stop loss"
                // 돌파 보류가 아니면, 하락선이 평균 매수가 이상일 만큼 오른 뒤에만 작동
                : trail is { } t && (p.BrokeOut || p.TrailPeak * (1 - t / 100) >= p.EntryMcap) && drop >= t - 1e-9 ? "Drop from peak"
                : null;
            if (reason != null)
            {
                Log($"[Limit] {PlanName(plan)} {reason}  now {ret:+0.0;-0.0;0.0}% (best {p.PeakRet:+0.0;-0.0;0.0}%, -{drop:0.#}% from peak) → sell all");
                BeginExit(p, mc, reason, DateTime.UtcNow);
                return;
            }
        }

        var levels = plan.BuyLevels();
        if (plan.Filled >= levels.Count || p?.BrokeOut == true) return;
        double usd = (DateTime.UtcNow - _solUsdAt).TotalMinutes <= 10 ? _solUsd : 0;
        if (levels[plan.Filled].Current(mc, usd) is not { } now || now > levels[plan.Filled].Value) return;
        if (_planRetryAt.TryGetValue(mint, out var retry) && DateTime.UtcNow < retry) return;
        if (PauseEntries || _targetHit || File.Exists(StopFile)) return;
        PlanBuy(plan, mc);
    }

    private void PlanBuy(TradePlan plan, double mc)
    {
        double sol = plan.SolEach;
        string mint = plan.Mint, name = PlanName(plan);
        var live = _live;
        if (live == null)
        {
            Log($"[Paper limit buy #{plan.Filled + 1}] {name}  mcap {mc:0.0} SOL  {sol:0.###} SOL");
            AddPlanFill(plan, mc * (1 + _cfg.SlipModelPct / 100), sol);
            return;
        }
        if (LiveBuyStopped(sol)) return;
        _spentSol += sol;
        _pending.Add(mint);
        Log($"[LIVE limit buy #{plan.Filled + 1} order] {name}  {sol} SOL");
        _ = Task.Run(() => PlanBuyLiveAsync(live, plan, mc, sol));
    }

    private async Task PlanBuyLiveAsync(LiveTrader live, TradePlan plan, double mc, double sol)
    {
        DateTime started = DateTime.UtcNow;
        bool bought;
        decimal? before = await live.TokenBalanceAsync(plan.Mint);
        try
        {
            string sig = await live.TradeAsync("buy", plan.Mint, sol, true);
            var (ok, detail) = await live.ConfirmAsync(sig);
            bought = ok == true;
            if (ok != true)
            {
                Log($"[Checking limit buy] {PlanName(plan)}: {detail}  https://solscan.io/tx/{sig}");
                decimal? after = await live.TokenBalanceAsync(plan.Mint);
                // 잔고를 모르면 산 것으로 봄 (중복 매수 방지)
                bought = before == null || after == null || after > before;
            }
        }
        catch (Exception ex)
        {
            Log($"[Limit buy failed] {PlanName(plan)}: {ex.Message}");
            decimal? after = await live.TokenBalanceAsync(plan.Mint);
            bought = before != null && after != null && after > before;
        }

        lock (_lock)
        {
            _pending.Remove(plan.Mint);
            if (!bought)
            {
                _planSellNow.Remove(plan.Mint);
                _spentSol -= sol;
                _buyFails++;
                _planRetryAt[plan.Mint] = DateTime.UtcNow.AddSeconds(30);
                return;
            }
            _buyFails = 0;
            AddPlanFill(plan, mc, sol);
            if ((_closeAllAt > started || _planSellNow.Remove(plan.Mint)) && _pos.TryGetValue(plan.Mint, out var p) && !p.Closing)
                BeginExit(p, mc, "Close all", DateTime.UtcNow);
        }
    }

    /// <summary>체결분을 포지션에 합침 (진입 시총은 수량 가중 평균)</summary>
    private void AddPlanFill(TradePlan plan, double entryMc, double sol)
    {
        if (_pos.TryGetValue(plan.Mint, out var p))
        {
            p.EntryMcap = (p.SolIn + sol) / (p.SolIn / p.EntryMcap + sol / entryMc);
            p.SolIn += sol;
            p.PeakRet = 0;                                   // 평균가가 바뀌었으니 최고점을 다시 잼
            p.TrailPeak = 0;
        }
        else
            _pos[plan.Mint] = new Position { Mint = plan.Mint, Symbol = PlanName(plan), EntryMcap = entryMc, SolIn = sol, Manual = true, Plan = true };
        plan.Filled++;
        SavePlans();
        RecordPlanTrade("Buy", PlanName(plan), plan.Mint, entryMc, sol, null, $"Buy #{plan.Filled}");
        OnBought?.Invoke(plan.Mint, PlanName(plan));
    }
}
