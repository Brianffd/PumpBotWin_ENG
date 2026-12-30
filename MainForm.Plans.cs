namespace PumpBot;

/// <summary>지정가 분할매매 목록 창 (실행 중에도 줄마다 시작·정지·매도)</summary>
public partial class MainForm
{
    private Form? _planForm;

    private void InitPlanPanel()
    {
        var open = new Button { Text = "Open limit order list", AutoSize = true, Margin = new Padding(8) };
        open.Click += (_, _) => ShowPlanEditor();
        var row = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        row.Controls.Add(open);
        var group = new GroupBox { Text = "Limit orders for chosen coins", AutoSize = true, MinimumSize = new Size(600, 0) };
        group.Controls.Add(row);
        flowSettings.Controls.Add(group);
        flowSettings.Controls.SetChildIndex(group, 2);

        InitQuickBar();
    }

    private Button? _quickLoadKey;

    /// <summary>메인 화면 위쪽의 바로가기 줄 (기존 버튼 줄이 좁아도 잘리지 않게 새 줄로 만듦)</summary>
    private void InitQuickBar()
    {
        var bar = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, Margin = new Padding(0), Padding = new Padding(6, 2, 6, 2) };
        var plans = new Button { Text = "Limit order list", AutoSize = true, MinimumSize = new Size(180, 34) };
        plans.Click += (_, _) => ShowPlanEditor();
        var load = _quickLoadKey = new Button { Text = "Load saved key", AutoSize = true, MinimumSize = new Size(160, 34) };
        load.Click += (_, _) => LoadKey();
        var history = new Button { Text = "Limit trades", AutoSize = true, MinimumSize = new Size(160, 34) };
        history.Click += (_, _) => ShowPlanHistory();
        bar.Controls.Add(plans);
        bar.Controls.Add(history);
        var only = new CheckBox { Text = "Limit orders only", AutoSize = true, Checked = _cfg.PlanOnly, Margin = new Padding(12, 9, 3, 3) };
        only.CheckedChanged += (_, _) =>
        {
            _cfg.PlanOnly = only.Checked;          // 실행 중에도 바로 적용
            SaveConfig(false);
            AddLog(only.Checked ? "Limit orders only: other coin watching and auto buys stop. Held coins are still sold." : "Limit-only off: watching other coins again.");
        };
        bar.Controls.Add(only);
        bar.Controls.Add(load);

        int row = tblTop.RowCount++;
        tblTop.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblTop.Controls.Add(bar, 0, row);
        tblTop.SetColumnSpan(bar, Math.Max(1, tblTop.ColumnCount));
    }

    private Bot? RunningBot => _running && !_stopping ? _bot : null;

    private void ShowPlanEditor()
    {
        if (_planForm is { IsDisposed: false }) { _planForm.Activate(); return; }

        List<TradePlan> plans;
        try { plans = TradePlan.LoadAll(Bot.PlanPath); }
        catch (Exception ex) { MessageBox.Show(this, "Could not read the list file: " + ex.Message, "Limit orders"); return; }

        var area = Screen.FromControl(this).WorkingArea;
        var form = _planForm = new Form
        {
            Text = "Limit orders", StartPosition = FormStartPosition.CenterParent,
            Size = new Size(Math.Min(1920, area.Width), Math.Min(768, area.Height))
        };
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = true
        };
        grid.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "Auto start", FillWeight = 35 });
        void Column(string title, float weight) => grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = title, FillWeight = weight });
        Column("Token address", 200); Column("Name (memo)", 60); Column("Buy prices (e.g. 10K, 8K)", 110);
        Column("SOL each", 45); Column("Target %", 50); Column("Stop loss %", 55); Column("Filled", 40); Column("Status", 90);
        grid.Columns[7].ReadOnly = grid.Columns[8].ReadOnly = true;
        Column("Drop from peak %", 70);
        grid.Columns[9].DisplayIndex = 7;                       // 화면에서는 손절가 옆에 표시
        Column("Price (SOL · $)", 75);
        grid.Columns[10].ReadOnly = true;
        grid.Columns[10].DisplayIndex = 3;                      // 이름 옆에 표시
        grid.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "Hold on breakout", FillWeight = 50 });   // 11
        Column("Peak since buy", 70);                                                                           // 12
        grid.Columns[12].ReadOnly = true;
        grid.Columns[11].DisplayIndex = grid.Columns[5].DisplayIndex + 1;     // 목표 수익 옆
        grid.Columns[12].DisplayIndex = grid.Columns[10].DisplayIndex + 1;    // 현재가 옆
        foreach (var p in plans) grid.Rows.Add(p.Enabled, p.Mint, p.Name, p.Buys, p.SolEach, p.TargetPct, p.StopPct, p.Filled, "Stopped", p.TrailPct, null, p.HoldAbove);

        // 주소 칸에 URL 을 넣으면 토큰 주소만 남김
        // 새 코인: 비어 있는 칸에 기본값을 채움. 매수가는 현재가를 받은 뒤 채움(Tag)
        void FillDefaults(DataGridViewRow r)
        {
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            void Set(int i, double v)
            {
                if (v > 0 && string.IsNullOrWhiteSpace(r.Cells[i].Value?.ToString())) r.Cells[i].Value = v.ToString("0.###", ci);
            }
            Set(4, _cfg.PlanDefSol);
            Set(5, _cfg.PlanDefTargetPct);
            Set(6, _cfg.PlanDefStopPct);
            Set(9, _cfg.PlanDefTrailPct);
            r.Cells[7].Value ??= 0;
            r.Cells[8].Value ??= "Stopped";
            r.Tag = "fill";
        }

        grid.CellEndEdit += (_, e) =>
        {
            if (e.ColumnIndex != 1 || e.RowIndex < 0) return;
            var cell = grid.Rows[e.RowIndex].Cells[1];
            if (MintText.Extract(cell.Value?.ToString()) is [var mint, ..])
            {
                bool isNew = string.IsNullOrWhiteSpace(grid.Rows[e.RowIndex].Cells[3].Value?.ToString());
                cell.Value = mint;
                if (isNew) FillDefaults(grid.Rows[e.RowIndex]);
            }
        };

        void PasteUrls()
        {
            string text;
            try { text = Clipboard.GetText(); }
            catch (Exception ex) { MessageBox.Show(form, "Paste failed: " + ex.Message, "Limit orders"); return; }
            var found = MintText.Extract(text);
            var have = grid.Rows.Cast<DataGridViewRow>().Select(r => r.Cells[1].Value?.ToString()?.Trim()).ToHashSet();
            var added = found.Where(x => !have.Contains(x)).ToList();
            foreach (var mint in added) FillDefaults(grid.Rows[grid.Rows.Add(false, mint, "", "", "", "", "", 0, "Stopped", "")]);
            MessageBox.Show(form, found.Count == 0 ? "No token address found in the copied text."
                : $"Added {added.Count} (already listed: {found.Count - added.Count}).\nDefaults were filled in. Check them, then press [Start selected].", "Limit orders");
        }

        TradePlan Read(DataGridViewRow r)
        {
            string Cell(int i) => r.Cells[i].Value?.ToString()?.Trim() ?? "";
            double.TryParse(Cell(4), out var sol);
            int.TryParse(Cell(7), out var filled);
            return new TradePlan { Enabled = r.Cells[0].Value is true, Mint = Cell(1), Name = Cell(2), Buys = Cell(3), SolEach = sol, TargetPct = Cell(5), StopPct = Cell(6), TrailPct = Cell(9), HoldAbove = r.Cells[11].Value is true, Filled = filled };
        }
        List<DataGridViewRow> Rows() => grid.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).ToList();
        List<DataGridViewRow> Selected() => Rows().Where(r => r.Selected || r.Index == grid.CurrentCell?.RowIndex).ToList();
        void Warn(string text) => MessageBox.Show(form, text, "Limit orders");

        bool Save()
        {
            grid.EndEdit();
            var result = new List<TradePlan>();
            foreach (var r in Rows())
            {
                var plan = Read(r);
                string? error = plan.Enabled ? plan.Validate() : null;
                if (error == null && result.Any(x => x.Mint == plan.Mint)) error = "The same token is listed twice.";
                if (error != null) { Warn($"Row {r.Index + 1}: {error}"); return false; }
                result.Add(plan);
            }
            try
            {
                if (RunningBot is { } bot) { if (bot.SavePlanList(result) is { } e) { Warn(e); return false; } }
                else TradePlan.SaveAll(Bot.PlanPath, result);
                return true;
            }
            catch (Exception ex) { Warn("Save failed: " + ex.Message); return false; }
        }

        void Start()
        {
            if (!Save()) return;
            foreach (var r in Selected())
            {
                if (RunningBot is { } bot)
                {
                    if (bot.StartPlan(Read(r)) is { } error) Warn($"Row {r.Index + 1}: {error}");
                    else r.Cells[0].Value = true;
                }
                else
                {
                    if (Read(r).Validate() is { } error) { Warn($"Row {r.Index + 1}: {error}"); continue; }
                    r.Cells[0].Value = true;
                }
            }
            if (RunningBot == null && Save()) Warn("Saved as 'Auto start'. Press [Start] on the main window to run.");
        }

        void Stop()
        {
            grid.EndEdit();
            foreach (var r in Selected()) { r.Cells[0].Value = false; RunningBot?.StopPlan(Read(r).Mint); }
            if (RunningBot == null) Save();
        }

        void Sell()
        {
            if (RunningBot is not { } bot) { Warn("Selling works only after [Start] on the main window."); return; }
            var rows = Selected();
            if (rows.Count == 0) return;
            if (MessageBox.Show(form, $"Sell all of the {rows.Count} selected coin(s) now?", "Sell now",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            foreach (var r in rows)
            {
                var mint = Read(r).Mint;
                if (bot.SellPlan(mint) is { } message) Warn($"Row {r.Index + 1}: {message}");
                else r.Cells[0].Value = false;
            }
        }

        void Reset()
        {
            grid.EndEdit();
            foreach (var r in Selected())
            {
                if (RunningBot?.ResetPlan(Read(r).Mint) is { } error) Warn($"Row {r.Index + 1}: {error}");
                else r.Cells[7].Value = 0;
            }
            if (RunningBot == null) Save();
        }

        void Delete()
        {
            grid.EndEdit();
            var removed = Selected();
            if (RunningBot is { } bot && removed.Any(r => bot.PlanState(Read(r).Mint).Status != "Stopped")) { Warn("Running or held rows cannot be deleted."); return; }
            foreach (var r in removed) grid.Rows.Remove(r);
            Save();
        }

        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(6) };
        void AddButton(string text, Action action)
        {
            var b = new Button { Text = text, AutoSize = true, Margin = new Padding(4) };
            b.Click += (_, _) => action();
            bottom.Controls.Add(b);
        }
        AddButton("Paste URLs", PasteUrls);
        AddButton("Trades", ShowPlanHistory);
        AddButton("▶ Start selected", Start);
        AddButton("■ Stop selected", Stop);
        AddButton("Sell selected now", Sell);
        AddButton("Save", () => Save());
        AddButton("Reset progress", Reset);
        AddButton("Delete", Delete);
        bottom.Controls.Add(new Label { AutoSize = true, Margin = new Padding(12, 10, 0, 0), Text = "Click a row to select · Buy price: number = SOL mcap, K·M = USD · target/stop/drop in %" });
        form.Controls.Add(grid);
        // 새 줄 기본값 설정
        var defaults = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(6, 0, 6, 2) };
        void Label(string text) => defaults.Controls.Add(new Label { Text = text, AutoSize = true, Margin = new Padding(6, 7, 2, 0) });
        void Default(string text, double value, double max, Action<double> apply)
        {
            Label(text);
            var n = new NumericUpDown { Minimum = 0, Maximum = (decimal)max, DecimalPlaces = 3, Width = 80, Value = (decimal)Math.Clamp(value, 0, max) };
            n.ValueChanged += (_, _) => { apply((double)n.Value); SaveConfig(false); };
            defaults.Controls.Add(n);
        }
        Label("New row defaults:");
        Default("Target %", _cfg.PlanDefTargetPct, 10000, v => _cfg.PlanDefTargetPct = v);
        Default("Stop %", _cfg.PlanDefStopPct, 99, v => _cfg.PlanDefStopPct = v);
        Default("Peak drop %", _cfg.PlanDefTrailPct, 99, v => _cfg.PlanDefTrailPct = v);
        Default("SOL each", _cfg.PlanDefSol, 100, v => _cfg.PlanDefSol = v);
        Default("Buy % below price", _cfg.PlanDefBuyBelowPct, 99, v => _cfg.PlanDefBuyBelowPct = v);
        form.Controls.Add(defaults);
        form.Controls.Add(bottom);

        // 1초마다 상태와 체결 단계를 갱신 (입력 중인 칸은 건드리지 않는 열만)
        var timer = new System.Windows.Forms.Timer { Interval = 1000 };
        timer.Tick += (_, _) =>
        {
            foreach (var r in Rows())
            {
                if (RunningBot is not { } bot) { r.Cells[8].Value = "Bot off"; continue; }
                var (status, filled) = bot.PlanState(r.Cells[1].Value?.ToString()?.Trim() ?? "");
                r.Cells[7].Value = filled;
                if (r.Cells[8].Value as string != status && status == "Stopped") r.Cells[0].Value = false;
                r.Cells[8].Value = status;
                var mine = bot.PlanHoldings().FirstOrDefault(h => h.Mint == (r.Cells[1].Value?.ToString()?.Trim() ?? ""));
                r.Cells[12].Value = mine.Mint == null ? "" : McapText(mine.Peak) + (mine.BrokeOut ? " (breakout)" : "");
            }
        };
        timer.Start();
        // 현재가·상태·체결 단계 칸이나 줄 왼쪽 끝을 클릭하면 Edge 로 pump.fun 열기 (입력 칸은 열지 않음)
        foreach (int i in new[] { 7, 8, 10 })
        {
            grid.Columns[i].DefaultCellStyle.ForeColor = Color.RoyalBlue;
            grid.Columns[i].DefaultCellStyle.Font = new Font(grid.Font, FontStyle.Underline);
        }
        var lastOpen = DateTime.MinValue;
        grid.CellClick += (_, e) =>
        {
            if (e.RowIndex < 0 || grid.Rows[e.RowIndex].IsNewRow || e.ColumnIndex is not (-1 or 7 or 8 or 10)) return;
            if (ModifierKeys != Keys.None) return;                          // Ctrl·Shift 는 여러 줄 선택용
            if ((DateTime.UtcNow - lastOpen).TotalSeconds < 1) return;      // 더블클릭으로 두 번 열리지 않게
            var mint = grid.Rows[e.RowIndex].Cells[1].Value?.ToString()?.Trim() ?? "";
            if (MintText.Extract(mint) is not [var only] || only != mint) return;
            lastOpen = DateTime.UtcNow;
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("msedge.exe", "https://pump.fun/coin/" + mint) { UseShellExecute = true });
            }
            catch (Exception ex) { MessageBox.Show(form, "Could not open Edge: " + ex.Message, "Limit orders"); }
        };

        // 현재가: 정지한 줄도 볼 수 있게 창에서 직접 3초마다 조회
        var curve = new CurvePriceReader(txtRpc.Text);
        var dex = new DexPriceReader();
        var priceTimer = new System.Windows.Forms.Timer { Interval = 3000 };
        bool busy = false;
        async Task RefreshPrices()
        {
            if (busy || form.IsDisposed) return;
            busy = true;
            string MintOf(DataGridViewRow r) => r.Cells[1].Value?.ToString()?.Trim() ?? "";
            var mints = Rows().Select(MintOf).Where(x => MintText.Extract(x) is [var only] && only == x).Distinct().ToArray();
            var prices = new Dictionary<string, string>();
            var sols = new Dictionary<string, double>();
            string failed = "Loading";
            try
            {
                var onCurve = await curve.FetchAsync(mints, CancellationToken.None);
                foreach (var (mint, q) in onCurve)
                    if (!q.Complete) { prices[mint] = McapText(q.McapSol); sols[mint] = q.McapSol; }
                var others = mints.Where(x => !prices.ContainsKey(x)).ToArray();     // 졸업했거나 커브가 없는 코인
                if (others.Length > 0)
                    foreach (var (mint, mc) in await curve.FetchPoolAsync(others, CancellationToken.None))
                        { prices[mint] = McapText(mc) + " (graduated)"; sols[mint] = mc; }
                others = others.Where(x => !prices.ContainsKey(x)).ToArray();       // 풀을 못 찾은 코인만 DexScreener
                if (others.Length > 0)
                    foreach (var (mint, mc) in await dex.FetchAsync(others, _solUsd, CancellationToken.None))
                        { prices[mint] = McapText(mc) + " (Dex)"; sols[mint] = mc; }
                failed = "No price";
            }
            catch { failed = "Fetch failed"; }
            if (!form.IsDisposed)
                foreach (var r in Rows())
                {
                    var mint = MintOf(r);
                    if (r.Tag as string == "fill" && sols.TryGetValue(mint, out var sol) && sol > 0)
                    {
                        if (string.IsNullOrWhiteSpace(r.Cells[3].Value?.ToString()))
                        {
                            double buy = sol * (1 - _cfg.PlanDefBuyBelowPct / 100);
                            var ci = System.Globalization.CultureInfo.InvariantCulture;
                            r.Cells[3].Value = _solUsd > 0 ? (buy * _solUsd / 1000).ToString("0.0##", ci) + "K" : buy.ToString("0.0", ci);
                        }
                        r.Tag = null;                   // 한 번만 채움 (지운 값을 다시 채우지 않음)
                    }
                    if (prices.TryGetValue(mint, out var text)) r.Cells[10].Value = text;
                    else if (failed != "Fetch failed" || r.Cells[10].Value == null) r.Cells[10].Value = mints.Contains(mint) ? failed : "";
                    // 조회 실패 때는 직전 가격 뒤에 표시해서 멈춘 값임을 알림
                    else if (r.Cells[10].Value is string old && old.Length > 0 && !old.EndsWith("(delayed)") && old != failed) r.Cells[10].Value = old + " (delayed)";
                }
            if (!form.IsDisposed) grid.Columns[10].HeaderText = $"Price (updated {DateTime.Now:HH:mm:ss})";
            busy = false;
        }
        priceTimer.Tick += async (_, _) => await RefreshPrices();
        priceTimer.Start();
        form.Shown += async (_, _) => await RefreshPrices();

        form.FormClosed += (_, _) => { timer.Dispose(); priceTimer.Dispose(); curve.Dispose(); dex.Dispose(); };
        form.Show(this);
    }
}
