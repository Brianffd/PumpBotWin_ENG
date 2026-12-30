using System.Globalization;

namespace PumpBot;

/// <summary>밈코인 위험 필터: 상위 지갑 쏠림, 개발자 매도. 그리고 진입 당시 데이터 기록</summary>
public sealed partial class Bot
{
    private const int SafetyFreshSeconds = 30;
    private bool _safetyErrorLogged;

    /// <summary>매수해도 되는지. 아직 조회 전이면 조회를 시작하고 false (다음 가격 때 다시 판단)</summary>
    private bool SafetyOk(TokenState t, DateTime now)
    {
        if (!_cfg.UseTopHolderFilter && !_cfg.UseDevSellFilter && !_cfg.UseDevZeroOnly) return true;
        if ((now - t.SafetyAt).TotalSeconds >= SafetyFreshSeconds)
        {
            if (!t.SafetyChecking) { t.SafetyChecking = true; _ = Task.Run(() => CheckSafetyAsync(t, now)); }
            return false;
        }
        if (_cfg.UseTopHolderFilter && !(t.Top10Pct <= _cfg.MaxTop10Pct)) return false;      // 모르면 사지 않음
        if (_cfg.UseDevZeroOnly) return t.DevHeld == 0;      // 개발자 보유 0% 만 (모르면 사지 않음)
        if (_cfg.UseDevSellFilter && t.DevSoldPct >= _cfg.DevSoldPctLimit) return false;
        return true;
    }

    private async Task CheckSafetyAsync(TokenState t, DateTime now)
    {
        double? top = null, sold = null, devHeld = null;
        try
        {
            using var reader = new CurvePriceReader(_cfg.RpcUrl);
            if (_cfg.UseTopHolderFilter) top = await reader.TopHolderPctAsync(t.Mint, CancellationToken.None);
            if (_cfg.UseDevZeroOnly) { if (t.Dev.Length > 0) devHeld = await reader.OwnerBalanceAsync(t.Dev, t.Mint, CancellationToken.None); }
            else if (_cfg.UseDevSellFilter) sold = await DevSoldPctAsync(reader, t);
        }
        catch (Exception ex)
        {
            if (!_safetyErrorLogged) { _safetyErrorLogged = true; Log($"[Risk filter failed] {ex.Message} — unchecked coins are not bought. Use a dedicated RPC."); }
        }
        lock (_lock)
        {
            t.Top10Pct = top; t.DevSoldPct = sold; t.DevHeld = devHeld; t.SafetyAt = now; t.SafetyChecking = false;
            if (top > _cfg.MaxTop10Pct) CountReject("Top wallets concentrated");
            if (sold >= _cfg.DevSoldPctLimit) CountReject("Developer sold");
            if (devHeld > 0) CountReject("Developer still holds");
        }
    }

    /// <summary>개발자가 최초 매수분 중 몇 % 를 내보냈는지. 최초 매수가 없으면 null</summary>
    private static async Task<double?> DevSoldPctAsync(CurvePriceReader reader, TokenState t)
    {
        if (t.Dev.Length == 0 || !t.Balances.TryGetValue(t.Dev, out var first) || first < 1) return null;
        double left = await reader.OwnerBalanceAsync(t.Dev, t.Mint, CancellationToken.None);
        return Math.Max(0, (1 - left / first) * 100);
    }

    /// <summary>보유 중인 토큰의 개발자 잔고를 약 5초마다 확인</summary>
    private async Task DevLoopAsync(CancellationToken ct)
    {
        using var reader = new CurvePriceReader(_cfg.RpcUrl);
        while (!ct.IsCancellationRequested)
        {
            TokenState[] held;
            lock (_lock) held = _pos.Values.Where(p => !p.Manual && _tokens.ContainsKey(p.Mint)).Select(p => _tokens[p.Mint]).Where(t => !t.DevZeroAtBuy).ToArray();
            foreach (var t in held)
            {
                try
                {
                    double? sold = await DevSoldPctAsync(reader, t);
                    lock (_lock)
                        if (sold >= _cfg.DevSoldPctLimit && _pos.TryGetValue(t.Mint, out var p) && !p.Closing)
                        {
                            Log($"[Developer sale] {p.Symbol}  developer holding down {sold:0}% → sell");
                            BeginExit(p, t.LastMcap, "Developer sale", DateTime.UtcNow);
                        }
                }
                catch (Exception ex) when (!ct.IsCancellationRequested)
                {
                    if (!_safetyErrorLogged) { _safetyErrorLogged = true; Log("[Developer balance check failed] " + ex.Message); }
                }
            }
            try { await Task.Delay(5000, ct); } catch (OperationCanceledException) { return; }
        }
    }

    // ── 진입 데이터 기록 ──
    private void RememberEntry(TokenState t, double mc, DateTime now)
    {
        var ci = CultureInfo.InvariantCulture;
        t.DevZeroAtBuy = _cfg.UseDevZeroOnly;
        double rise = t.RefMcap > 0 ? (mc / t.RefMcap - 1) * 100 : 0;
        t.EntryInfo = string.Join(",", mc.ToString("0.0", ci), rise.ToString("0.0", ci), t.Rsi?.ToString("0", ci) ?? "",
            (now - t.WatchStart).TotalSeconds.ToString("0", ci), t.Top10Pct?.ToString("0.0", ci) ?? "", t.Mayhem ? "1" : "0", (t.Entries + 1).ToString(ci));
    }

    private void WriteEntryLog(Position p, string reason, double pnl)
    {
        if (!_tokens.TryGetValue(p.Mint, out var t) || t.EntryInfo.Length == 0 || p.Manual) return;
        try
        {
            string file = DataFile("entries.csv");
            if (!File.Exists(file))
                File.AppendAllText(file, "Time,Token,PnlSOL,ExitReason,EntryMcap,Rise,RSI,WatchSec,Top10Pct,Mayhem,BuyNo" + Environment.NewLine);
            var ci = CultureInfo.InvariantCulture;
            File.AppendAllText(file, string.Join(",", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", ci), p.Mint, pnl.ToString("0.000000", ci), reason, t.EntryInfo) + Environment.NewLine);
        }
        catch (Exception ex) { Log("[Failed to save entry record] " + ex.Message); }
        t.EntryInfo = "";
    }
}
