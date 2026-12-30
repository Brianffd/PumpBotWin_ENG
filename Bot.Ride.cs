namespace PumpBot;

/// <summary>
/// 상승 지켜보기 매도: 매수 뒤 가격이 오르는 동안은 익절·시간초과를 미루고,
/// 고점에서 가격과 보유자 수가 함께 줄어들면 매도합니다.
/// </summary>
public sealed partial class Bot
{
    private const int HolderFreshSeconds = 30;
    private bool _holderErrorLogged;

    private bool Riding(Position p, DateTime now) =>
        _cfg.UseRideSell && !p.Manual && p.Riding && (now - p.RideQuoteAt).TotalSeconds < HolderFreshSeconds;

    /// <summary>새 가격을 받을 때마다 호출 (호출자가 _lock 을 잡고 있어야 함)</summary>
    private void CheckRide(Position p, double mc, DateTime now)
    {
        if (!_cfg.UseRideSell || p.Manual || p.Closing) return;
        p.RideQuoteAt = now;
        p.RidePeak = Math.Max(p.RidePeak, mc);
        bool known = p.HoldersPeak > 0 && (now - p.HoldersAt).TotalSeconds < HolderFreshSeconds;

        if (!p.Riding)
        {
            if ((p.RidePeak / p.EntryMcap - 1) * 100 < _cfg.RideStartPct) return;
            p.Riding = true;
            Log($"[Riding] {p.Symbol}  rising — take profit and time limit postponed. Holders {(known ? p.Holders.ToString() : "not checked")}");
        }

        double drop = (1 - mc / p.RidePeak) * 100;
        bool priceDown = drop >= _cfg.RidePriceDropPct;
        bool holdersDown = known && p.HoldersPeak - p.Holders >= _cfg.RideHolderDrop;

        bool sell = drop >= _cfg.RideMaxDropPct                       // 급락은 보유자와 무관하게
            || (_cfg.RideSellEither ? priceDown || holdersDown
                                    : priceDown && (holdersDown || !known));   // 보유자를 모르면 가격만으로
        if (!sell) return;

        string holders = known ? $"holders {p.HoldersPeak} → {p.Holders}" : "holders unknown";
        Log($"[Rise ended] {p.Symbol}  -{drop:0.#}% from peak, {holders} → sell");
        BeginExit(p, mc, "Rise ended", now);
    }

    internal void OnHolders(string mint, int count, DateTime now)
    {
        if (!_pos.TryGetValue(mint, out var p)) return;
        p.Holders = count;
        p.HoldersPeak = Math.Max(p.HoldersPeak, count);
        p.HoldersAt = now;
    }

    /// <summary>보유 중인 토큰의 보유자 수를 약 5초마다 조회</summary>
    private async Task HolderLoopAsync(CancellationToken ct)
    {
        using var reader = new CurvePriceReader(_cfg.RpcUrl);
        while (!ct.IsCancellationRequested)
        {
            string[] mints;
            lock (_lock) mints = _pos.Values.Where(p => !p.Manual).Select(p => p.Mint).ToArray();
            foreach (var mint in mints)
            {
                try
                {
                    int count = await reader.CountHoldersAsync(mint, ct);
                    lock (_lock) OnHolders(mint, count, DateTime.UtcNow);
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested) { return; }
                catch (Exception ex)
                {
                    if (!_holderErrorLogged)
                    {
                        _holderErrorLogged = true;
                        Log($"[Holder count failed] {ex.Message} — selling on price drop only for now. A dedicated RPC may be needed.");
                    }
                }
            }
            try { await Task.Delay(5000, ct); } catch (OperationCanceledException) { return; }
        }
    }
}
