namespace PumpBot;

/// <summary>가격 정체 처리, 최소 진입 시총, 수익 코인 자동 감시 등록</summary>
public sealed partial class Bot
{
    private bool Moved(double from, double to) => from <= 0 || Math.Abs(to / from - 1) * 100 > _cfg.StaleChangePct;

    private bool McapAllowed(double mc) => !_cfg.UseMinEntryMcap || mc >= _cfg.EntryMcapAtLeast;

    /// <summary>시총이 기준 이상이면 그 구간의 매수 금액. 두 구간 모두 해당하면 기준 시총이 높은 쪽</summary>
    internal double BuyAmountFor(double mcap, double basic)
    {
        if (!_cfg.UseTierBuy) return basic;
        var hit = new[] { (At: _cfg.Tier1Mcap, Sol: _cfg.Tier1BuySol), (At: _cfg.Tier2Mcap, Sol: _cfg.Tier2BuySol) }
            .Where(x => x.At > 0 && x.Sol > 0 && mcap >= x.At)
            .OrderByDescending(x => x.At).ToList();
        return hit.Count > 0 ? hit[0].Sol : basic;
    }

    /// <summary>보유 중인 토큰이 정해진 시간 동안 움직이지 않으면 매도. 시세를 받았을 때만 판단</summary>
    private void CheckStaleSell(Position p, double mc, DateTime now)
    {
        if (Moved(p.StaleMcap, mc)) { p.StaleMcap = mc; p.StaleAt = now; return; }
        if (!_cfg.UseStaleSell || p.Manual || p.Closing || (now - p.StaleAt).TotalSeconds < _cfg.StaleSellSeconds) return;
        Log($"[Price stall] {p.Symbol}  no change for {_cfg.StaleSellSeconds}s → sell");
        BeginExit(p, mc, "Price stall", now);
    }

    /// <summary>감시 중(미보유)인 토큰이 움직이지 않으면 제외. 지정 감시 토큰은 남김</summary>
    private bool RemoveIfStale(TokenState t, double mc, DateTime now)
    {
        if (Moved(t.StaleMcap, mc)) { t.StaleMcap = mc; t.StaleAt = now; return false; }
        if (!_cfg.UseStaleRemove || t.Pinned || (now - t.StaleAt).TotalSeconds < _cfg.StaleRemoveSeconds) return false;
        CountReject("No price movement");
        Drop(t);
        return true;
    }

    private void AutoWatchWinner(string mint, string symbol, double pnl)
    {
        if (!_cfg.AutoWatchWinners || pnl <= 0 || !_tokens.TryGetValue(mint, out var t) || t.Pinned) return;
        t.AutoWatch = true;
        Pin(mint, symbol);
        t.Evaluated = false;                   // 지정 감시지만 자동 재매수 판단은 계속
        Log($"[Auto-watch] {symbol} — winning coin pinned.");
    }
}
