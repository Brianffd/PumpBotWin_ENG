using System.Text.Json;

namespace PumpBot;

/// <summary>
/// 상승 돌파 진입 (실거래는 LiveBreakout 을 켠 경우만).
/// 체결 데이터 없이 pump.fun 공개 API 로 가격(시총)을 주기적으로 조회해서,
/// 기준가보다 BreakoutPct% 이상 오르면 매수합니다. 매도는 기존 익절/손절/트레일링/시간초과를 사용합니다.
/// </summary>
public sealed partial class Bot
{
    private bool Breakout => _cfg.BreakoutEntry && (_live == null || _cfg.LiveBreakout);
    private int Capacity => Breakout ? Math.Min(_cfg.BreakoutSlots, _cfg.MaxTrackedTokens) : _cfg.MaxTrackedTokens;
    private int _notices;

    private void LogServerNotice(JsonElement m)
    {
        if (_notices >= 5) return;
        string text = Str(m, "errors") ?? Str(m, "error") ?? Str(m, "message") ?? "";
        if (text.Length == 0) return;
        _notices++;
        Log("[Server] " + text);
    }

    private async Task PriceLoopAsync(CancellationToken ct)
    {
        using var reader = new CurvePriceReader(_cfg.RpcUrl);
        int fails = 0; bool first = true;
        if (Breakout) Log($"[Breakout] {(_live == null ? "Paper" : "★LIVE★")} — buys at +{_cfg.BreakoutPct:0.#}% or more over the reference. Prices come from Solana RPC.");
        using var dex = new DexPriceReader(DexUrl);
        CurveStream? stream = _cfg.UseRealtime
            ? new CurveStream(_cfg.RpcUrl, reader.CurveOf, WatchedMints, (mint, q) => ApplyQuote(mint, q), Log) : null;
        var streaming = stream?.RunAsync(ct) ?? Task.CompletedTask;
        while (!ct.IsCancellationRequested)
        {
            string[] mints = WatchedMints();
            // 모두 실시간 구독 중이면 조회는 가끔(정체 판단·누락 대비), 아니면 2초마다
            bool covered = stream != null && stream.Covers(mints) && _graduated.Count == 0;
            // 지정가 전용이면 코인이 적으므로 더 자주 조회
            int wait = _cfg.PlanOnly ? (covered ? 2000 : 1000) : (covered ? 5000 : 2000);
            try
            {
                if (mints.Length > 0)
                {
                    var prices = await reader.FetchAsync(mints, ct);
                    foreach (var (mint, q) in prices) ApplyQuote(mint, q);
                    await FetchGraduatedAsync(dex, mints, prices.Keys, ct);
                    if (first && prices.Count > 0) { first = false; Log($"[Price OK] got {prices.Count} of {mints.Length} quotes."); }
                    fails = 0;
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { break; }
            catch (Exception ex)
            {
                if (++fails == 1 || fails % 10 == 0) Log($"[Price fetch failed x{fails}] {ex.Message}");
                wait = Math.Min(2000 * fails, 15000);          // 요청 제한이면 천천히
            }
            try { await Task.Delay(wait, ct); } catch (OperationCanceledException) { break; }
        }
        await streaming;
    }

    private readonly Dictionary<string, long> _quoteSlot = new();    // 토큰별 마지막 시세의 블록(slot)

    private string[] WatchedMints()
    {
        lock (_lock)                                                   // 보유 중인 토큰을 먼저
            if (_cfg.PlanOnly) return _pos.Keys.Concat(_plans.Keys).Distinct().ToArray();
            return _pos.Keys.Concat(_plans.Keys).Concat(Breakout ? _tokens.Keys : Enumerable.Empty<string>()).Distinct().ToArray();
    }

    /// <summary>실시간 알림과 주기 조회의 시세를 반영. 더 오래된 블록의 값은 버림</summary>
    internal void ApplyQuote(string mint, (double McapSol, bool Complete, bool Mayhem, long Slot) q)
    {
        lock (_lock)
        {
            if (_quoteSlot.TryGetValue(mint, out var last) && q.Slot < last) return;
            _quoteSlot[mint] = q.Slot;
            if (q.Complete && IsPlanCoin(mint)) { MarkGraduated(mint); return; }   // 지정가 코인은 거래소 가격으로 계속
            if (_tokens.TryGetValue(mint, out var tk)) tk.Mayhem = q.Mayhem;
            OnPrice(mint, q.McapSol, q.Complete);
        }
    }

    /// <summary>새 가격 반영 (호출자가 _lock 을 잡고 있어야 함)</summary>
    internal void OnPrice(string mint, double mc, bool complete, DateTime? at = null)
    {
        if (_plans.TryGetValue(mint, out var plan)) { RunPlan(plan, mc, complete); return; }
        if (_pos.TryGetValue(mint, out var stopped) && stopped.Plan) { if (mc > 0) { stopped.PeakMcap = mc; stopped.PeakSinceBuy = Math.Max(stopped.PeakSinceBuy, mc); } return; }   // 정지한 지정가 보유분
        if (!Breakout) return;                                 // 지정가만 쓰는 경우 자동매매는 하지 않음
        if (!_tokens.TryGetValue(mint, out var t)) return;
        if (_pending.Contains(mint)) { if (mc > 0) t.LastMcap = mc; return; }   // 주문 확정 전에는 감시에서 빼지 않음
        if (complete)                                          // 졸업하면 커브 시세가 없으므로 마지막 가격으로 정리
        {
            if (_pos.TryGetValue(mint, out var g)) { if (!g.Closing) BeginExit(g, t.LastMcap, "Graduated", DateTime.UtcNow); }
            else if (!t.Pinned) Drop(t);
            return;
        }
        if (mc <= 0) return;
        t.LastMcap = mc;
        var now = at ?? DateTime.UtcNow;
        UpdateRsi(t, mc, now);
        UpdateHold(t, mc, now);
        if (_pos.TryGetValue(mint, out var p))
        {
            CheckRide(p, mc, now);                             // 상승 중이면 익절을 미루도록 먼저 판단
            CheckExit(p, t, now);                              // 익절·손절 등
            if (_pos.ContainsKey(mint)) CheckStaleSell(p, mc, now);
            if (!p.Manual && !p.Closing && _pos.ContainsKey(mint) && !Riding(p, now) && RsiSellSignal(t)) {
                Log($"[RSI sell] {t.Symbol}  RSI {t.PrevRsi:0} → {t.Rsi:0} (level {_cfg.RsiSellLevel:0})");
                BeginExit(p, mc, "RSI sell", now);
            }
            return;
        }
        if (_cfg.PlanOnly) return;                             // 지정가 전용: 자동 매수 판단 안 함
        if (t.Pinned && !t.AutoWatch) { if (t.Dip != null) CheckDip(t); return; }
        if (_cfg.ExcludeMayhem && t.Mayhem && !t.Pinned) { CountReject("Mayhem coin"); Drop(t); return; }
        if (IsDupName(t.Symbol, t.Name) && !t.Pinned) { CountReject("Duplicate name"); Drop(t); return; }
        if (RemoveIfStale(t, mc, now)) return;
        if (DropIfBelowMin(t, mc, now)) return;
        if (t.AutoWatch && t.Entries >= _cfg.BreakoutMaxEntries) return;
        if (!McapAllowed(mc)) return;                          // 기준가는 아래에서 잡으므로 넘을 때까지 대기
        if (t.Evaluated || _targetHit) return;
        if (t.RebuyBelow > 0) { TryRebuy(t, mc); return; }
        if (IsBanned(mint)) { Drop(t); return; }
        // 달러 범위를 쓸 때는 하한에 들어온 가격을 기준가로 삼음 (그 전의 상승 때문에 추격 방지에 걸리지 않게)
        if (_cfg.UseUsdRange && t.Entries == 0 && mc < EntryRange(t).Min) { t.RefMcap = 0; return; }
        if (t.RefMcap <= 0) { t.RefMcap = mc; return; }        // 첫 조회 값이 기준가

        double rise = (mc / t.RefMcap - 1) * 100;
        if (_cfg.UseRsiRebound)                                // 과매도 반등
        {
            if (!(t.PrevRsi < _cfg.RsiOversold && t.Rsi >= _cfg.RsiOversold)) return;
        }
        else if (_cfg.UseAgeHold)                              // 생성 후 시간 + 가격 유지 (상승 돌파 대신)
        {
            if (!AgeHoldOk(t, mc, now)) return;
            if (_cfg.UseRsiBuy && !(t.Rsi >= _cfg.RsiBuyMin && t.Rsi <= _cfg.RsiBuyMax)) return;
        }
        else
        {
            if (rise < _cfg.BreakoutPct) return;
            if (_cfg.BreakoutMaxChasePct > 0 && rise > _cfg.BreakoutMaxChasePct) return;
            if (_cfg.UseRsiBuy && !(t.Rsi >= _cfg.RsiBuyMin && t.Rsi <= _cfg.RsiBuyMax)) return;   // 봉이 모자라면 대기
        }
        var (min, max) = EntryRange(t);
        if (mc > max || (min > 0 && mc < min) || HolderFails(t).Count > 0) return;
        if (PauseEntries || File.Exists(StopFile) || RiskBlock() != null) return;
        if (_pos.Count + _pending.Count >= _cfg.MaxOpenPositions) return;       // 자리가 나면 다시 판단
        if (LiveBuyStopped(BuyAmountFor(mc, _cfg.BuySol))) return;
        if (!SafetyOk(t, now)) return;
        RememberEntry(t, mc, now);

        string rsi = t.Rsi is { } v ? $"  RSI {v:0}" : "";
        if (t.Mayhem) rsi += "  [Mayhem]";
        Log(_cfg.UseRsiRebound ? $"[RSI rebound] {t.Symbol}  now {mc:0.0} SOL{rsi}"
            : $"[Breakout] {t.Symbol}  ref {t.RefMcap:0.0} → now {mc:0.0} SOL (+{rise:0.#}%){rsi}");
        if (OpenPosition(t, _cfg.BuySol, false, false, "Buy") is { } err) { Log(err); return; }
        t.Entries++;
        _entered++;
    }

    /// <summary>수익 청산한 코인: 가격이 재매수 가격 이하로 내려오면 매수 (돌파·RSI 조건은 보지 않음)</summary>
    private void TryRebuy(TokenState t, double mc)
    {
        if (!RebuyAllowed(t) || HolderFails(t).Count > 0) return;
        if (PauseEntries || File.Exists(StopFile) || RiskBlock() != null) return;
        if (_pos.Count + _pending.Count >= _cfg.MaxOpenPositions) return;

        if (LiveBuyStopped(BuyAmountFor(mc, _cfg.BuySol))) return;
        if (!SafetyOk(t, DateTime.UtcNow)) return;
        RememberEntry(t, mc, DateTime.UtcNow);
        Log($"[Dip rebuy] {t.Symbol}  now {mc:0.0} SOL ≤ rebuy price {t.RebuyBelow:0.0} SOL");
        if (OpenPosition(t, _cfg.BuySol, false, false, "Rebuy") is { } err) { Log(err); return; }
        t.RebuyBelow = 0;
        t.Entries++;
        _entered++;
    }

    /// <summary>청산 후 계속 감시할지</summary>
    private bool KeepForReentry(TokenState t, Position p, double pnl)
    {
        if (!Breakout || p.Manual || (t.Pinned && !t.AutoWatch) || t.Entries >= _cfg.BreakoutMaxEntries || IsLossBanned(p.Mint)) return false;
        if (pnl < 0 && _cfg.BlockLossRebuy) return false;

        t.RebuyBelow = 0;
        if (pnl > 0 && _cfg.RebuyWinBelow) t.RebuyBelow = p.EntryMcap * (1 - _cfg.RebuyWinBelowPct / 100);
        else if (IsBanned(p.Mint) || (pnl > 0 && _cfg.BlockWinRebuy)) return false;
        else t.RefMcap = p.EntryMcap;                          // 직전 매수가보다 다시 올라야 매수
        t.WatchStart = DateTime.UtcNow;
        return true;
    }

    private string BreakoutStatus(TokenState t) => (t.Mayhem ? "[Mayhem] " : "") + BreakoutStatusText(t);

    private string BreakoutStatusText(TokenState t) => t.RebuyBelow > 0 ? $"Rebuy at {t.RebuyBelow:0.0} SOL or less"
        : t.RefMcap <= 0 ? "Getting reference price"
        : (_cfg.UseRsiBuy || _cfg.UseRsiRebound) && t.Rsi == null ? $"RSI warming up ({t.Closes.Count}/{_cfg.RsiPeriod + 1} candles)"
        : _cfg.UseRsiRebound ? $"RSI {t.Rsi:0} · waiting for rebound below {_cfg.RsiOversold:0}"
        : (t.Rsi is { } v ? $"RSI {v:0} · " : "") + $"{(t.Entries > 0 ? "Re-entry" : "Breakout")} at {t.RefMcap * (1 + _cfg.BreakoutPct / 100):0.0} SOL or more";
}
