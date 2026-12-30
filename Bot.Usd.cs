using System.Globalization;

namespace PumpBot;

/// <summary>진입 시총 범위를 pump.fun 처럼 달러 K·M 단위로 지정</summary>
public sealed partial class Bot
{
    private double _solUsd;
    private DateTime _solUsdAt;

    /// <summary>화면에서 조회한 SOL 시세(USD)를 전달</summary>
    public void SetSolPrice(double usd)
    {
        lock (_lock) { if (usd > 0) { _solUsd = usd; _solUsdAt = DateTime.UtcNow; } }
    }

    /// <summary>"10K", "1.5M", "$8,000" → 달러. 빈 칸은 0(제한 없음), 형식이 틀리면 null</summary>
    internal static double? ParseKm(string? text)
    {
        string s = (text ?? "").Trim().Replace("$", "").Replace(",", "").ToUpperInvariant();
        if (s.Length == 0) return 0;
        double unit = s[^1] == 'K' ? 1_000 : s[^1] == 'M' ? 1_000_000 : 1;
        if (unit > 1) s = s[..^1];
        return double.TryParse(s, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var v) ? v * unit : null;
    }

    /// <summary>진입 가능한 시총 범위(SOL). 시세를 모르거나 입력이 틀리면 아무것도 사지 않는 범위</summary>
    private (double Min, double Max) EntryRange(TokenState t)
    {
        if (!_cfg.UseUsdRange)
            return t.Scanned ? (_cfg.ExistMinMcapSol, _cfg.ExistMaxMcapSol) : (_cfg.MinEntryMarketCapSol, _cfg.MaxEntryMarketCapSol);

        double? min = ParseKm(_cfg.UsdMinMcap), max = ParseKm(_cfg.UsdMaxMcap);
        if (min == null || max == null || _solUsd <= 0 || (DateTime.UtcNow - _solUsdAt).TotalMinutes > 10)
            return (double.MaxValue, 0);
        return (min.Value / _solUsd, max.Value > 0 ? max.Value / _solUsd : double.MaxValue);
    }

    private void LogUsdRange()
    {
        if (!_cfg.UseUsdRange) return;
        if (ParseKm(_cfg.UsdMinMcap) == null || ParseKm(_cfg.UsdMaxMcap) == null)
            Log("[Warning] Bad USD mcap input, so nothing is bought. Example: 10K, 1.5M");
        else
            Log($"[Entry] mcap {(_cfg.UsdMinMcap.Trim().Length > 0 ? _cfg.UsdMinMcap : "0")} ~ {(_cfg.UsdMaxMcap.Trim().Length > 0 ? _cfg.UsdMaxMcap : "no limit")} (USD, replaces the SOL range)");
    }
}
