using System.Globalization;

namespace PumpBot;

/// <summary>지정가 매수·매도 기록 (plan_trades.csv). 봇이 꺼져 있어도, 다시 켜도 볼 수 있음</summary>
public sealed partial class Bot
{
    public sealed record PlanTrade(string Time, string Mode, string Side, string Name, string Mint,
                                   double Mcap, double Sol, double? Pnl, double? Pct, string Reason);

    public static string PlanTradeFile => Path.Combine(Path.GetDirectoryName(CsvPath) ?? "", "plan_trades.csv");

    private void RecordPlanTrade(string side, string name, string mint, double mcap, double sol, double? pnl, string reason)
    {
        var ci = CultureInfo.InvariantCulture;
        try
        {
            string line = string.Join(",", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", ci), _live == null ? "Paper" : "Live", side,
                name.Replace(',', ' ').Replace('\n', ' '), mint, mcap.ToString("0.0###", ci), sol.ToString("0.######", ci),
                pnl?.ToString("0.000000", ci) ?? "", pnl is { } x && sol > 0 ? (x / sol * 100).ToString("0.0", ci) : "", reason);
            if (!File.Exists(PlanTradeFile))
                File.AppendAllText(PlanTradeFile, "Time,Mode,Side,Name,Token,McapSOL,AmountSOL,PnlSOL,Return%,Reason" + Environment.NewLine);
            File.AppendAllText(PlanTradeFile, line + Environment.NewLine);
        }
        catch (Exception ex) { Log("[Limit] Failed to save trade record: " + ex.Message); }
    }

    // 한글판에서 저장한 기록도 합계에 포함
    private static string English(string v) => v switch { "\uBAA8\uC758" => "Paper", "\uC2E4\uAC70\uB798" => "Live", "\uB9E4\uC218" => "Buy", "\uB9E4\uB3C4" => "Sell", _ => v };

    /// <summary>최근 기록부터 돌려줌</summary>
    public static List<PlanTrade> LoadPlanTrades(int max = 500)
    {
        var list = new List<PlanTrade>();
        if (!File.Exists(PlanTradeFile)) return list;
        var ci = CultureInfo.InvariantCulture;
        double? Num(string s) => double.TryParse(s, NumberStyles.Float, ci, out var v) ? v : null;
        foreach (var line in File.ReadLines(PlanTradeFile).Skip(1).Reverse().Take(max))
        {
            var c = line.Split(',');
            if (c.Length >= 10) list.Add(new PlanTrade(c[0], English(c[1]), English(c[2]), c[3], c[4], Num(c[5]) ?? 0, Num(c[6]) ?? 0, Num(c[7]), Num(c[8]), c[9]));
        }
        return list;
    }

    /// <summary>지금 보유 중인 지정가 코인</summary>
    public List<(string Name, string Mint, double Sol, double Entry, double Now, bool Active, double Peak, bool BrokeOut)> PlanHoldings()
    {
        lock (_lock)
            return _pos.Values.Where(p => p.Plan)
                .Select(p => (p.Symbol, p.Mint, p.SolIn, p.EntryMcap, p.PeakMcap > 0 ? p.PeakMcap : p.EntryMcap, _plans.ContainsKey(p.Mint), Math.Max(p.PeakSinceBuy, p.EntryMcap), p.BrokeOut)).ToList();
    }
}
