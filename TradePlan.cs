using System.Globalization;
using System.Text.Json;

namespace PumpBot;

/// <summary>지정 코인 1개의 분할매수·전량매도 계획. 가격은 시총: "40" = 40 SOL, "10K"·"1.5M" = 달러</summary>
public sealed class TradePlan
{
    public bool Enabled { get; set; } = true;
    public string Mint { get; set; } = "";
    public string Name { get; set; } = "";
    public string Buys { get; set; } = "";       // 쉼표로 여러 단계. 예: 10K, 8K, 6K
    public double SolEach { get; set; } = 0.02;
    public string TargetPct { get; set; } = "";  // 평균 매수가보다 이 % 오르면 전량 매도
    public string StopPct { get; set; } = "";    // 평균 매수가보다 이 % 내리면 전량 매도. 비우면 손절 없음
    public string TrailPct { get; set; } = "";   // 최고 수익률에서 이 %p 낮아지면 전량 매도. 비우면 사용 안 함
    public bool HoldAbove { get; set; }          // 목표 수익률을 넘으면 팔지 않고, 최고점에서 TrailPct 만큼 내려오면 매도
    public int Filled { get; set; }              // 체결된 매수 단계 수

    public readonly record struct Price(double Value, bool Usd)
    {
        /// <summary>현재 시총(SOL)을 같은 단위로 바꿈. 달러인데 시세를 모르면 null</summary>
        public double? Current(double mcSol, double solUsd) => !Usd ? mcSol : solUsd > 0 ? mcSol * solUsd : null;
    }

    public static Price? Parse(string? text)
    {
        string s = (text ?? "").Trim().Replace("$", "").ToUpperInvariant();
        if (s.Length == 0) return null;
        bool usd = (text ?? "").Contains('$') || s[^1] is 'K' or 'M';
        double unit = s[^1] == 'K' ? 1_000 : s[^1] == 'M' ? 1_000_000 : 1;
        if (unit > 1) s = s[..^1];
        return double.TryParse(s, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var v) && v > 0
            ? new Price(v * unit, usd) : null;
    }

    /// <summary>매수 단계 (높은 가격부터)</summary>
    public List<Price> BuyLevels() =>
        Buys.Split(new[] { ',', '/' }, StringSplitOptions.RemoveEmptyEntries).Select(x => Parse(x)).Where(x => x != null)
            .Select(x => x!.Value).OrderByDescending(x => x.Value).ToList();

    /// <summary>문제가 없으면 null</summary>
    public string? Validate()
    {
        try { if (Base58.Decode(Mint.Trim()).Length != 32) return "Invalid token address."; }
        catch { return "Invalid token address."; }
        var buys = BuyLevels();
        if (buys.Count == 0 || buys.Count != Buys.Split(new[] { ',', '/' }, StringSplitOptions.RemoveEmptyEntries).Length)
            return "Check the buy prices. Example: 10K, 8K, 6K (no thousands commas)";
        if (SolEach <= 0) return "Invalid amount per buy.";
        if (buys.Any(b => b.Usd != buys[0].Usd)) return "Use one unit for all buy prices (SOL or K/M).";
        if (Percent(TargetPct) is not { } target || target <= 0) return "Enter the target return (%). Example: 50";
        if (StopPct.Trim().Length > 0 && (Percent(StopPct) is not { } stop || stop <= 0 || stop >= 100)) return "Stop % must be above 0 and below 100.";
        if (TrailPct.Trim().Length > 0 && (Percent(TrailPct) is not { } trail || trail <= 0 || trail >= 100))
            return "Drop from peak % must be above 0 and below 100.";
        if (!HoldAbove && Percent(TrailPct) is { } d && (1 + target / 100) * (1 - d / 100) <= 1)
            return "The drop % is too large for the target, so it would never act. Lower it or turn on 'Hold on breakout'.";
        if (HoldAbove && Percent(TrailPct) is null) return "'Hold on breakout' needs 'Drop from peak %'.";
        return null;
    }

    public static double? Percent(string? text) =>
        double.TryParse((text ?? "").Trim().TrimEnd('%'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var v) ? v : null;

    public static List<TradePlan> LoadAll(string path) =>
        File.Exists(path) ? JsonSerializer.Deserialize<List<TradePlan>>(File.ReadAllText(path)) ?? new() : new();

    public static void SaveAll(string path, List<TradePlan> plans) =>
        File.WriteAllText(path, JsonSerializer.Serialize(plans, new JsonSerializerOptions { WriteIndented = true }));
}
