namespace PumpBot;

/// <summary>지정가 매수·매도 창: 위는 보유 중, 아래는 매매 내역</summary>
public partial class MainForm
{
    private Form? _planHistoryForm;

    private void ShowPlanHistory()
    {
        if (_planHistoryForm is { IsDisposed: false }) { _planHistoryForm.Activate(); return; }

        var area = Screen.FromControl(this).WorkingArea;
        var form = _planHistoryForm = new Form
        {
            Text = "Limit trades", StartPosition = FormStartPosition.CenterParent,
            Size = new Size(Math.Min(1200, area.Width), Math.Min(700, area.Height))
        };

        static ListView MakeList(params (string Title, int Width)[] columns)
        {
            var list = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, GridLines = true };
            foreach (var (title, width) in columns) list.Columns.Add(title, width);
            return list;
        }
        var held = MakeList(("Name", 120), ("Status", 80), ("Invested SOL", 90), ("Avg buy mcap", 160), ("Mcap now", 160), ("Peak since buy", 160), ("Return (before fees)", 130), ("Token address", 320));
        var done = MakeList(("Time", 140), ("Mode", 60), ("Side", 50), ("Name", 100), ("Mcap", 160), ("Amount SOL", 80), ("P/L SOL", 90), ("Return", 70), ("Reason", 110), ("Token address", 320));
        var summary = new Label { Dock = DockStyle.Top, AutoSize = false, Height = 30, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(6, 0, 0, 0) };

        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal };
        void Section(Control panel, string title, ListView list)
        {
            panel.Controls.Add(list);
            panel.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 22, TextAlign = ContentAlignment.MiddleLeft });
        }
        Section(split.Panel1, "Held", held);
        Section(split.Panel2, "Trade history (newest first)", done);
        form.Controls.Add(split);
        form.Controls.Add(summary);

        // 항목을 더블클릭하면 pump.fun 을 Edge 로
        foreach (var list in new[] { held, done })
            list.DoubleClick += (_, _) =>
            {
                if (list.SelectedItems.Count == 0 || list.SelectedItems[0].Tag is not string mint) return;
                try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("msedge.exe", "https://pump.fun/coin/" + mint) { UseShellExecute = true }); }
                catch (Exception ex) { MessageBox.Show(form, "Could not open Edge: " + ex.Message, "Limit orders"); }
            };

        string heldKey = "", doneKey = "";
        void FillList(ListView list, ref string key, List<(string[] Cells, Color Color, string Mint)> rows)
        {
            string next = string.Join("|", rows.Select(r => string.Join(";", r.Cells)));
            if (next == key) return;                    // 바뀐 것이 없으면 다시 그리지 않음 (선택 유지)
            key = next;
            list.BeginUpdate();
            list.Items.Clear();
            foreach (var r in rows) list.Items.Add(new ListViewItem(r.Cells) { ForeColor = r.Color, Tag = r.Mint });
            list.EndUpdate();
        }
        static Color Tone(double v) => v > 0 ? Color.SeaGreen : v < 0 ? Color.Firebrick : SystemColors.WindowText;

        void Refresh()
        {
            var holdings = RunningBot?.PlanHoldings() ?? new();
            FillList(held, ref heldKey, holdings.Select(h =>
            {
                double pct = h.Entry > 0 ? (h.Now / h.Entry - 1) * 100 : 0;
                return (new[] { h.Name, h.Active ? (h.BrokeOut ? "Holding on breakout" : "Running") : "Stopped", h.Sol.ToString("0.###"), McapText(h.Entry), McapText(h.Now), McapText(h.Peak), $"{pct:+0.0;-0.0;0.0}%", h.Mint }, Tone(pct), h.Mint);
            }).ToList());

            List<Bot.PlanTrade> trades;
            try { trades = Bot.LoadPlanTrades(); }
            catch (IOException) { return; }             // 저장 중이면 다음에 다시 읽음
            FillList(done, ref doneKey, trades.Select(t => (new[]
            {
                t.Time, t.Mode, t.Side, t.Name, McapText(t.Mcap), t.Sol.ToString("0.###"),
                t.Pnl?.ToString("+0.0000;-0.0000;0.0000") ?? "", t.Pct is { } p ? $"{p:+0.0;-0.0;0.0}%" : "", t.Reason, t.Mint
            }, Tone(t.Pnl ?? 0), t.Mint)).ToList());

            var sells = trades.Where(t => t.Side == "Sell").ToList();
            string Total(string mode)
            {
                var x = sells.Where(t => t.Mode == mode).ToList();
                return x.Count == 0 ? "" : $"   {mode}: {x.Count} sells · {x.Count(t => t.Pnl > 0)} wins · P/L {x.Sum(t => t.Pnl ?? 0):+0.0000;-0.0000;0.0000} SOL";
            }
            summary.Text = $"Holding {holdings.Count} · invested {holdings.Sum(h => h.Sol):0.###} SOL{Total("Paper")}{Total("Live")}" + (sells.Any(t => t.Mode == "Live") ? " (estimate)" : "");
        }

        var timer = new System.Windows.Forms.Timer { Interval = 1000 };
        timer.Tick += (_, _) => Refresh();
        form.FormClosed += (_, _) => timer.Dispose();
        form.Shown += (_, _) => { split.SplitterDistance = Math.Max(120, split.Height / 3); Refresh(); };
        timer.Start();
        form.Show(this);
    }
}
