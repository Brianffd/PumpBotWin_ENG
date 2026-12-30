namespace PumpBot;

/// <summary>추가 조건 설정 칸 ([설정] 탭). Tag 로 BotConfig 와 자동 연결</summary>
public partial class MainForm
{
    private void InitExtraPanel()
    {
        var table = new TableLayoutPanel { AutoSize = true, ColumnCount = 3, Dock = DockStyle.Fill, Padding = new Padding(8) };
        int row = 0;

        CheckBox Check(string tag, string text)
        {
            var c = new CheckBox { Tag = tag, Text = text, AutoSize = true, Margin = new Padding(3, 6, 12, 3) };
            c.CheckedChanged += (_, _) => ApplyRsiEnabled();
            return c;
        }
        NumericUpDown Num(string tag, decimal min, decimal max, int decimals = 0) =>
            new() { Tag = tag, Minimum = min, Maximum = max, Value = min, DecimalPlaces = decimals, Width = 100 };
        Label Text(string text) => new() { Text = text, AutoSize = true, Anchor = AnchorStyles.Left };
        void Row(Control first, Control? input = null, string unit = "")
        {
            table.Controls.Add(first, 0, row);
            if (input != null) table.Controls.Add(input, 1, row);
            if (unit.Length > 0) table.Controls.Add(Text(unit), 2, row);
            if (input != null && first is CheckBox use) _rsiRows.Add((use, new[] { input }));
            row++;
        }

        Row(Check("UseStaleSell", "Sell held coin if price stalls"), Num("StaleSellSeconds", 5, 3600), "s");
        Row(Check("UseStaleRemove", "Drop watched coin if price stalls"), Num("StaleRemoveSeconds", 5, 3600), "s");
        Row(Text("No change means within"), Num("StaleChangePct", 0, 20, 1), "% or less");
        Row(Check("UseMinEntryMcap", "Buy only if entry mcap is at least"), Num("EntryMcapAtLeast", 0, 100000, 1), "SOL");
        Row(Check("UseTargetReturn", "Stop at target return"), Num("TargetReturnPct", 0.1m, 10000, 1), "%");
        Row(Text("Return base capital (0 = auto)"), Num("BaseCapitalSol", 0, 10000, 3), "SOL");
        Row(Check("AutoWatchWinners", "Auto-watch winning coins"));
        Row(Text("Max buys per coin"), Num("BreakoutMaxEntries", 1, 100), "x");
        Row(Check("SoundOnBuy", "Buy sound"));
        Row(Check("SoundOnSell", "Sell sound (profit / loss differ)"));
        Row(Check("OpenChartOnBuy", "Open pump.fun chart on buy"));
        var tier = Check("UseTierBuy", "Change buy amount at high mcap");
        Row(tier);
        var tierInputs = new List<Control>();
        for (int n = 1; n <= 2; n++)
        {
            var at = Num($"Tier{n}Mcap", 0, 100000, 1);
            var sol = Num($"Tier{n}BuySol", 0.001m, 100, 3);
            var line = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0) };
            line.Controls.AddRange(new Control[] { Text("Mcap"), at, Text("SOL or more →"), sol, Text("SOL buy") });
            table.Controls.Add(line, 0, row);
            table.SetColumnSpan(line, 3);
            tierInputs.Add(at); tierInputs.Add(sol);
            row++;
        }
        _rsiRows.Add((tier, tierInputs.ToArray()));
        Row(Check("LiveBreakout", "Use breakout entry in LIVE too (real money)"));
        Row(Check("ExcludeMayhem", "Exclude Mayhem coins"));
        var usd = Check("UseUsdRange", "Set entry mcap in USD (K·M)");
        Row(usd);
        var usdMin = new TextBox { Tag = "UsdMinMcap", Width = 80, PlaceholderText = "10K" };
        var usdMax = new TextBox { Tag = "UsdMaxMcap", Width = 80, PlaceholderText = "1M" };
        var range = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0) };
        range.Controls.AddRange(new Control[] { Text("Min"), usdMin, Text("~ Max"), usdMax, Text("(blank = no limit)") });
        table.Controls.Add(range, 0, row);
        table.SetColumnSpan(range, 3);
        _rsiRows.Add((usd, new Control[] { usdMin, usdMax }));
        row++;
        Row(Text("Time to wait for a rise"), Num("BreakoutWindowSeconds", 30, 86400), "s");
        var ride = Check("UseRideSell", "Ride the rise, sell when it fades");
        Row(ride);
        var rideInputs = new List<Control>();
        void RideRow(string text, Control input, string unit)
        {
            Row(Text(text), input, unit);
            rideInputs.Add(input);
        }
        RideRow("  Start riding (rise from buy)", Num("RideStartPct", 0, 500, 1), "%");
        RideRow("  Price drop (from peak)", Num("RidePriceDropPct", 1, 90, 1), "%");
        RideRow("  Holder drop (from max)", Num("RideHolderDrop", 1, 1000), "holders");
        RideRow("  Sell at once on crash (from peak)", Num("RideMaxDropPct", 1, 95, 1), "%");
        var either = Check("RideSellEither", "  Sell if either price or holders drop");
        Row(either);
        rideInputs.Add(either);
        _rsiRows.Add((ride, rideInputs.ToArray()));
        var floor = Check("UseProfitFloor", "Sell when profit shrinks (profit guard)");
        Row(floor);
        var arm = Num("ProfitArmPct", 0, 1000, 1);
        var keep = Num("ProfitFloorPct", -50, 1000, 1);
        Row(Text("  After return reaches"), arm, "%");
        Row(Text("  Sell if it falls below"), keep, "%");
        _rsiRows.Add((floor, new Control[] { arm, keep }));
        Row(Check("UseDupNameBlock", "Exclude names used by 2+ coins (blacklist)"));
        Row(Check("OpenChartInEdge", "Open pump.fun in MS Edge"));
        var top = Check("UseTopHolderFilter", "Exclude top-10 wallet concentration");
        var topPct = Num("MaxTop10Pct", 1, 100, 1);
        Row(top, topPct, "% over");
        Row(Check("UseDevSellFilter", "Exclude coins the developer sold"));
        Row(Check("UseDevSellExit", "Sell held coin if developer sells"));
        Row(Text("  Developer sell threshold"), Num("DevSoldPctLimit", 1, 100, 1), "% or more");
        Row(Check("UseRealtime", "Live price stream (WebSocket)"));
        var below = Check("DropBelowMin", "Drop coins below min entry mcap");
        Row(below, Num("DropBelowMinSeconds", 0, 86400), "s after watching");
        Row(Check("UseDevZeroOnly", "Buy only if developer holds 0%"));
        var age = Check("UseAgeHold", "Buy on coin age + stable price");
        Row(age);
        var ageSec = Num("MinAgeSeconds", 0, 86400);
        var holdSec = Num("HoldSeconds", 5, 3600);
        var holdRange = Num("HoldRangePct", 0.5m, 100, 1);
        Row(Text("  Age since creation"), ageSec, "s or more");
        Row(Text("  Price held for"), holdSec, "s");
        Row(Text("  Stable means within"), holdRange, "% range");
        _rsiRows.Add((age, new Control[] { ageSec, holdSec, holdRange }));
        table.RowCount = row;

        var group = new GroupBox { Text = "More conditions", AutoSize = true, MinimumSize = new Size(600, 0) };
        group.Controls.Add(table);
        flowSettings.Controls.Add(group);
        flowSettings.Controls.SetChildIndex(group, Math.Min(3, flowSettings.Controls.Count - 1));
    }
}
