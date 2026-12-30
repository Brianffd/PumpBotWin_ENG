namespace PumpBot;

/// <summary>지정가 계획을 실행 중에 한 줄씩 시작·정지·매도 (화면에서 호출)</summary>
public sealed partial class Bot
{
    private readonly HashSet<string> _planSellNow = new();     // 매수 확인 중에 매도를 누른 코인

    private TradePlan? FindPlan(string mint) => _allPlans.FirstOrDefault(p => p.Mint.Trim() == mint);

    private void CopyPlan(TradePlan from, TradePlan to)
    {
        to.Name = from.Name; to.Buys = from.Buys; to.SolEach = from.SolEach;
        to.TargetPct = from.TargetPct; to.StopPct = from.StopPct; to.TrailPct = from.TrailPct; to.HoldAbove = from.HoldAbove;
        if (!from.HoldAbove && _pos.TryGetValue(to.Mint.Trim(), out var held)) held.BrokeOut = false;
    }

    public (string Status, int Filled) PlanState(string mint)
    {
        lock (_lock)
        {
            var plan = FindPlan(mint);
            bool held = _pos.TryGetValue(mint, out var p) && p.Plan;
            string status = _pending.Contains(mint) ? "Confirming buy"
                : held && p!.Closing ? "Selling"
                : _plans.ContainsKey(mint) ? (held ? "Running · held" : "Running · waiting")
                : held ? "Stopped · held (no stop loss)" : "Stopped";
            return (status, plan?.Filled ?? 0);
        }
    }

    /// <summary>한 줄 시작. 문제가 있으면 이유를 돌려줌</summary>
    public string? StartPlan(TradePlan edited)
    {
        lock (_lock)
        {
            if (edited.Validate() is { } error) return error;
            string mint = edited.Mint = edited.Mint.Trim();
            bool held = _pos.TryGetValue(mint, out var p);
            if (held && !p!.Plan) return "This coin is already held by auto or manual buying.";
            var plan = FindPlan(mint);
            if (plan == null) _allPlans.Add(plan = edited);
            else CopyPlan(edited, plan);
            if (plan.Filled > 0 && !held && !_pending.Contains(mint)) return "This row has earlier buys. Check the wallet, then press 'Reset progress'.";
            plan.Enabled = true;
            _plans[mint] = plan;
            _planSellNow.Remove(mint);
            SavePlans();
            Log($"[Limit start] {PlanName(plan)}  buy {plan.Buys} → target +{plan.TargetPct}%");
            return null;
        }
    }

    /// <summary>한 줄 정지: 매수와 목표가·손절가 매도를 멈춤. 보유분은 그대로 남음</summary>
    public void StopPlan(string mint)
    {
        lock (_lock)
        {
            _plans.Remove(mint);
            if (FindPlan(mint) is not { } plan) return;
            plan.Enabled = false;
            SavePlans();
            bool held = _pos.TryGetValue(mint, out var p) && p.Plan;
            Log($"[Limit stop] {PlanName(plan)}" + (held ? "  — the holding stays and has no stop loss." : "")
                + (_pending.Contains(mint) ? "  (a buy already sent may still fill)" : ""));
        }
    }

    /// <summary>한 줄 즉시 매도 (보유분 전량). 결과 안내를 돌려줌</summary>
    public string? SellPlan(string mint)
    {
        lock (_lock)
        {
            if (_pending.Contains(mint))
            {
                _planSellNow.Add(mint);
                StopPlan(mint);
                return "Buy is being confirmed. It will be sold as soon as it fills.";
            }
            if (!_pos.TryGetValue(mint, out var p) || !p.Plan) return "No holding.";
            if (p.Closing) return "Already selling.";
            StopPlan(mint);                                  // 매도 뒤에 다시 사지 않도록 먼저 정지
            double mc = p.PeakMcap > 0 ? p.PeakMcap : p.EntryMcap;
            BeginExit(p, mc, "Sold by hand (limit)", DateTime.UtcNow);
            return null;
        }
    }

    /// <summary>실행 중에 목록 저장. 진행 단계는 봇이 가진 값을 유지</summary>
    public string? SavePlanList(List<TradePlan> edited)
    {
        lock (_lock)
        {
            var mints = edited.Select(e => e.Mint.Trim()).ToHashSet();
            foreach (var old in _allPlans)
                if (!mints.Contains(old.Mint.Trim()) && (_pos.ContainsKey(old.Mint) || _pending.Contains(old.Mint) || _plans.ContainsKey(old.Mint)))
                    return $"{PlanName(old)}: running or held rows cannot be removed or re-addressed.";
            var result = new List<TradePlan>();
            foreach (var e in edited)
            {
                e.Mint = e.Mint.Trim();
                var plan = FindPlan(e.Mint);
                if (plan == null) { e.Enabled = false; e.Filled = 0; result.Add(e); continue; }   // 새 줄은 [시작]을 눌러야 작동
                if (_plans.ContainsKey(e.Mint) && e.Validate() is { } error) return $"{PlanName(plan)}: {error}";
                CopyPlan(e, plan);
                if (!_plans.ContainsKey(e.Mint)) plan.Enabled = e.Enabled;
                result.Add(plan);
            }
            _allPlans = result;
            SavePlans();
            return null;
        }
    }

    public string? ResetPlan(string mint)
    {
        lock (_lock)
        {
            if (_pos.ContainsKey(mint) || _pending.Contains(mint)) return "Held or pending coins cannot be reset.";
            if (FindPlan(mint) is { } plan) { plan.Filled = 0; SavePlans(); }
            return null;
        }
    }
}
