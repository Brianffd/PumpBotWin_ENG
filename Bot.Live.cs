namespace PumpBot;

/// <summary>실거래 주문 결과 처리. 확인이 안 되면 지갑 잔고로 실제 보유 여부를 판단합니다.</summary>
public sealed partial class Bot
{
    private const int MaxBuyFails = 3;
    private int _buyFails;                       // 연속 매수 실패 횟수
    private bool _limitLogged;
    private DateTime _closeAllAt;

    private async Task LogWalletAsync(LiveTrader live)
    {
        double? sol = await live.SolBalanceAsync();
        if (sol == null) { Log("[Wallet] Could not read the SOL balance. Check the RPC URL."); return; }
        Log($"[Wallet] balance {sol:0.####} SOL");
        if (sol < _cfg.BuySol + 0.01)
            Log($"[Warning] Low balance. A {_cfg.BuySol} SOL buy also needs about 0.01 SOL for fees and account rent.");
    }

    /// <summary>실거래에서 더 살 수 없는 상태인지 (안내는 한 번만)</summary>
    private bool LiveBuyStopped(double sol)
    {
        if (_live == null) return false;
        string? why = _buyFails >= MaxBuyFails ? $"{MaxBuyFails} buys in a row failed, so"
            : _spentSol + sol > _cfg.MaxTotalSpendSol + 1e-9 ? $"The total spend limit ({_cfg.MaxTotalSpendSol} SOL) is reached, so" : null;
        if (why == null) return false;
        if (!_limitLogged) { _limitLogged = true; Log($"[Buying stopped] {why} no more buys. Selling continues."); }
        return true;
    }

    private async Task BuyLiveAsync(LiveTrader live, string mint, string symbol, double sol, bool manual, bool tpsl, string copyOf)
    {
        DateTime started = DateTime.UtcNow;
        string sig;
        try { sig = await live.TradeAsync("buy", mint, sol, true); }
        catch (Exception ex)                     // 전송 전 오류
        {
            Log($"[LIVE buy error] {symbol}: {ex.Message}");
            decimal? b = await live.TokenBalanceAsync(mint);
            if (b == 0) { lock (_lock) BuyFailed(mint, sol); return; }
            sig = "";
        }

        var (ok, detail) = sig.Length > 0 ? await live.ConfirmAsync(sig) : (null, "Send result unknown");
        if (ok != true)
        {
            Log($"[Checking buy] {symbol}: {detail}  https://solscan.io/tx/{sig}  — checking the wallet balance.");
            decimal? balance = await live.TokenBalanceAsync(mint);
            if (balance == 0)
            {
                Log($"[LIVE buy failed] {symbol}: no token in the wallet.");
                lock (_lock) { BuyFailed(mint, sol); }   // 재전송 90초 뒤에도 없으면 안 산 것으로 보고 지출 한도를 돌려줌
                return;
            }
            Log(balance == null
                ? $"[Warning] {symbol}: balance check also failed. It may have been bought, so it is tracked as held. Check the wallet."
                : $"[Balance check] {symbol}: bought. Tracked as held.");
        }

        lock (_lock)
        {
            _pending.Remove(mint);
            _buyFails = 0;
            if (!_tokens.TryGetValue(mint, out var cur))
                _tokens[mint] = cur = new TokenState { Mint = mint, Symbol = symbol };
            var p = new Position { Mint = mint, Symbol = symbol, EntryMcap = cur.LastMcap, SolIn = sol, Manual = manual, TpSl = tpsl, CopyOf = copyOf };
            _pos[mint] = p;
            OnBought?.Invoke(mint, symbol);
            Log($"[LIVE held] {symbol}  https://solscan.io/tx/{sig}");
            if (_closeAllAt > started) BeginExit(p, cur.LastMcap, "Close all", DateTime.UtcNow);   // 주문 중에 정지·청산을 누른 경우
        }
    }

    /// <summary>호출자가 _lock 을 잡고 있어야 함</summary>
    private void BuyFailed(string mint, double refund)
    {
        _pending.Remove(mint);
        _spentSol -= refund;
        _buyFails++;
        RemoveUnlessPinned(mint);
    }

    private async Task SellLiveAsync(LiveTrader live, Position p, double mcap, double held, string reason)
    {
        for (int attempt = 1; attempt <= 3; attempt++)
        {
            string note;
            try
            {
                string sig = await live.TradeAsync("sell", p.Mint, "100%", false);
                var (ok, detail) = await live.ConfirmAsync(sig);
                note = $"{detail}  https://solscan.io/tx/{sig}";
                if (ok == true) { Done($"[LIVE sold] {p.Symbol} ({reason})  https://solscan.io/tx/{sig}"); return; }
            }
            catch (Exception ex) { note = ex.Message; }

            Log($"[Checking LIVE sell {attempt}/3] {p.Symbol}: {note}");
            if (await live.TokenBalanceAsync(p.Mint) == 0) { Done($"[Balance check] {p.Symbol}: no tokens left, treated as sold."); return; }
            await Task.Delay(1500);
        }
        Log($"[Warning] Selling {p.Symbol} failed. Retrying in 30s. If urgent, sell in the wallet: {p.Mint}");
        await Task.Delay(30000);
        lock (_lock) p.Closing = false;          // 보유 목록에 남겨 손절 감시를 계속

        void Done(string message) { Log(message); lock (_lock) FinishTrade(p, mcap, held, reason, "LIVE (est.)"); }
    }
}
