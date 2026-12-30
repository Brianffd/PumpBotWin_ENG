using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;

namespace PumpBot;

/// <summary>
/// 메인 화면의 동작(로직). 화면 모양은 MainForm.Designer.cs 에 있고,
/// Visual Studio 에서 MainForm.cs 를 [디자인 보기] 로 열면 마우스로 편집할 수 있습니다.
///
/// ※ 설정 칸 연결 규칙: 설정 탭의 NumericUpDown / CheckBox 는 Tag 속성에 BotConfig 의 속성 이름을 적어 두면
///    자동으로 불러오고 저장됩니다. (새 설정 칸을 디자이너로 추가할 때도 Tag 만 맞추면 됨)
/// </summary>
public sealed partial class MainForm : Form
{
    private static readonly Color Up = Color.SeaGreen, Down = Color.Firebrick, Caution = Color.DarkOrange;

    private readonly string _cfgPath = Path.Combine(AppContext.BaseDirectory, "botconfig.json");
    private BotConfig _cfg;
    private bool _ready;

    // 설정 화면 ↔ BotConfig 연결 (Tag = 속성 이름)
    private readonly Dictionary<string, NumericUpDown> _nuds = new();
    private readonly Dictionary<string, CheckBox> _flags = new();
    private readonly Dictionary<string, TextBox> _texts = new();     // 문자열 설정 (예: 따라할 지갑 목록)

    // 실행 상태
    private Bot? _bot;
    private PumpFeed? _feed;
    private LiveTrader? _trader;
    private CancellationTokenSource? _cts;
    private bool _running, _stopping, _closeAfterStop;

    // CA 검증 상태
    private string _caMint = "";
    private string _ctxMint = "";
    private bool _caBusy;
    private readonly CancellationTokenSource _caCts = new();

    public MainForm()
    {
        InitializeComponent();
        using var s = typeof(MainForm).Assembly.GetManifestResourceStream("logo.png");
        if (s != null)
        {
            using var img = Image.FromStream(s);
            picLink.Image = new Bitmap(img);   // 복사본을 써야 스트림을 닫아도 안전합니다
        }
        _cfg = BotConfig.Load(_cfgPath);

        string? envRpc = Environment.GetEnvironmentVariable("SOLANA_RPC_URL");
        if (!string.IsNullOrWhiteSpace(envRpc)) txtRpc.Text = envRpc;

        InitRsiPanel();                 // 연결(Bind)보다 먼저 만들어야 함
        InitRebuyPanel();
        InitExtraPanel();
        BindSettingControls();
        InitPresetPanel();
        LoadConfigToUi();
        InitAutoSave();
        InitWalletCheck();
        InitUsdDisplay();
        InitKeyPanel();
        InitPlanPanel();
        InitTimeColumns();
        _ready = true;
        UpdateModeText();
        SetRunningUi();
        ResetCaView();
        // [끝난 거래] 표의 '손익(SOL)' 앞에 매수 금액 열 추가 (RefreshUi 의 값 순서와 맞춤)
        lvClosed.Columns.Insert(6, new ColumnHeader { Text = "Buy SOL", Width = 90, TextAlign = HorizontalAlignment.Right });
        InitTokenExtras();
        InitManualPanel();
        // 중요 이벤트 연결은 디자이너가 아니라 여기서 합니다. Visual Studio 디자이너가 파일을 다시 저장하면서
        // 아래 두 줄을 지워버리면 목록이 갱신되지 않고(정지할 때만 표시) 우클릭 메뉴가 엉뚱하게 동작합니다.
        // -= 를 먼저 하는 이유: 디자이너가 연결을 남겨 둔 경우에도 두 번 실행되지 않게 하기 위해서입니다.
        tmrRefresh.Tick -= tmrRefresh_Tick; tmrRefresh.Tick += tmrRefresh_Tick;
        ctxList.Opening -= ctxList_Opening; ctxList.Opening += ctxList_Opening;
        tmrRefresh.Start();
        AddLog("Ready. Default is paper trading (no real orders). Press [Start].");
    }

    // ═════════════════════════════════════════════════════
    //  설정 <-> 화면
    // ═════════════════════════════════════════════════════
    private static IEnumerable<Control> Descendants(Control root)
    {
        foreach (Control c in root.Controls)
        {
            yield return c;
            foreach (var d in Descendants(c)) yield return d;
        }
    }

    /// <summary>설정 탭에서 Tag 가 적힌 칸을 찾아 BotConfig 속성과 연결</summary>
    private void BindSettingControls()
    {
        foreach (var c in Descendants(tabSettings))
        {
            if (c.Tag is not string prop || prop.Length == 0) continue;
            if (typeof(BotConfig).GetProperty(prop) == null)
            {
                AddLog($"[Settings] No BotConfig setting matches Tag '{prop}' of '{c.Name}'.");
                continue;
            }
            if (c is NumericUpDown n) _nuds[prop] = n;
            else if (c is CheckBox cb) _flags[prop] = cb;
            else if (c is TextBox tb) _texts[prop] = tb;
        }
    }

    private bool _loading;           // 화면에 값을 채우는 중에는 자동 저장하지 않음

    /// <summary>설정 칸을 바꾸면 바로 botconfig.json 에 저장</summary>
    private void InitAutoSave()
    {
        foreach (var n in _nuds.Values) n.ValueChanged += (_, _) => AutoSave();
        foreach (var c in _flags.Values) c.CheckedChanged += (_, _) => AutoSave();
        foreach (var tb in _texts.Values) tb.Leave += (_, _) => AutoSave();
    }

    private void AutoSave()
    {
        if (!_ready || _loading || _running) return;
        ApplyUiToConfig();
        SaveConfig(false);
    }

    private void LoadConfigToUi()
    {
        _loading = true;
        foreach (var (name, nud) in _nuds)
        {
            decimal v = Convert.ToDecimal(typeof(BotConfig).GetProperty(name)!.GetValue(_cfg), CultureInfo.InvariantCulture);
            nud.Value = Math.Clamp(v, nud.Minimum, nud.Maximum);
        }
        foreach (var (name, cb) in _flags)
            cb.Checked = (bool)typeof(BotConfig).GetProperty(name)!.GetValue(_cfg)!;
        foreach (var (name, tb) in _texts)
            tb.Text = ((string?)typeof(BotConfig).GetProperty(name)!.GetValue(_cfg) ?? "").Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
        _loading = false;
        UpdateModeText();
    }

    private void ApplyUiToConfig()
    {
        foreach (var (name, nud) in _nuds)
        {
            var prop = typeof(BotConfig).GetProperty(name)!;
            prop.SetValue(_cfg, prop.PropertyType == typeof(int) ? (object)(int)nud.Value : (object)(double)nud.Value);
        }
        foreach (var (name, cb) in _flags)
            typeof(BotConfig).GetProperty(name)!.SetValue(_cfg, cb.Checked);
        foreach (var (name, tb) in _texts)
            typeof(BotConfig).GetProperty(name)!.SetValue(_cfg, tb.Text);
        UpdateModeText();
    }

    private void SaveConfig(bool announce)
    {
        try { _cfg.Save(_cfgPath); if (announce) AddLog("Settings saved: " + _cfgPath); }
        catch (Exception ex) { AddLog("Failed to save settings: " + ex.Message); }
    }

    private void UpdateModeText()
    {
        if (!_ready) return;
        lblMode.Text = rbLive.Checked
            ? $"{(_walletText.Length > 0 ? _walletText + "  |  " : "")}LIVE: {_cfg.BuySol} SOL per buy · run spend limit {_cfg.MaxTotalSpendSol} SOL · max {_cfg.MaxOpenPositions} positions.  Real money is used."
            : $"Paper: simulated {_cfg.BuySol} SOL per trade (assumes fee {_cfg.FeePctPerSide}%, slippage {_cfg.SlipModelPct}%). Results go to trades.csv.";
    }

    private void btnSave_Click(object? sender, EventArgs e) { ApplyUiToConfig(); SaveConfig(true); }

    private void btnReset_Click(object? sender, EventArgs e)
    {
        _cfg = new BotConfig();
        LoadConfigToUi();
        AddLog("Settings reset to defaults (press [Save settings] to keep).");
    }

    private void rbMode_CheckedChanged(object? sender, EventArgs e) => UpdateModeText();

    // ═════════════════════════════════════════════════════
    //  시작 / 정지
    // ═════════════════════════════════════════════════════
    private void SetRunningUi()
    {
        btnStart.Enabled = !_running;
        btnStop.Enabled = _running && !_stopping;
        btnCloseAll.Enabled = _running;
        rbPaper.Enabled = rbLive.Enabled = !_running;
        foreach (var n in _nuds.Values) n.Enabled = !_running;
        foreach (var c in _flags.Values) c.Enabled = !_running;
        foreach (var tb in _texts.Values) tb.Enabled = !_running;
        txtKey.Enabled = txtRpc.Enabled = !_running;
        chkDump.Enabled = !_running;
        btnPresetVolume.Enabled = btnSave.Enabled = btnReset.Enabled = !_running;
        ApplyDevFilterEnabled();
        ApplyRsiEnabled();
        if (_presetGroup != null) _presetGroup.Enabled = !_running;
        if (_quickLoadKey != null) _quickLoadKey.Enabled = !_running;     // 실행 중에는 키를 바꾸지 않음
    }

    /// <summary>'개발자 조건 사용' 이 꺼져 있으면 개발자 관련 칸을 회색으로 (실행 중에는 어차피 잠김)</summary>
    private void ApplyDevFilterEnabled()
    {
        if (!_ready) return;
        bool on = !_running && chkUseDevFilter.Checked;
        foreach (var name in new[] { "MinDevBuySol", "MaxDevBuySol" })
            if (_nuds.TryGetValue(name, out var n)) n.Enabled = on;
        foreach (var name in new[] { "SkipIfDevSold", "ExitIfDevSells" })
            if (_flags.TryGetValue(name, out var c)) c.Enabled = on;
    }

    private void chkUseDevFilter_CheckedChanged(object? sender, EventArgs e) => ApplyDevFilterEnabled();

    /// <summary>거래량 흐름 중심 설정을 한 번에 채움. 저장은 하지 않으니 확인 후 [설정 저장]을 누르세요. (출발점일 뿐, 반드시 모의매매로 검증)</summary>
    private void btnPresetVolume_Click(object? sender, EventArgs e)
    {
        void N(string prop, decimal v) { if (_nuds.TryGetValue(prop, out var n)) n.Value = Math.Clamp(v, n.Minimum, n.Maximum); }
        chkUseDevFilter.Checked = false;
        N("ObserveSeconds", 8); N("WatchSeconds", 30);
        N("MinBuysInObserve", 5); N("MinUniqueBuyers", 4);
        N("MinBuyVolSol", 1); N("MinVolAccel", 1.5m); N("MinBuySellRatio", 1.2m); N("MinMcapGrowthPct", 10);
        N("ExitMinBuySellRatio", 0.7m); N("ExitVolDropPct", 60);
        AddLog("Filled volume-based values (not saved yet). They are only a starting point; test in paper mode.");
    }

    private async void btnStart_Click(object? sender, EventArgs e)
    {
        if (_running) return;
        ApplyUiToConfig();
        SaveConfig(false);
        if (!_cfg.WatchNewTokens && !_cfg.WatchExistingTokens)
        {
            MessageBox.Show(this, "All watch sources are off.\nTurn on new or existing tokens under 'What to watch' on the Settings tab.", "Nothing to watch", MessageBoxButtons.OK, MessageBoxIcon.Information);
            tabs.SelectedTab = tabSettings;
            return;
        }
        bool live = rbLive.Checked;

        LiveTrader? trader = null;
        if (live)
        {
            string key = txtKey.Text.Trim();
            if (key.Length == 0) key = Environment.GetEnvironmentVariable("PUMPBOT_PRIVATE_KEY") ?? "";
            if (key.Length == 0)
            {
                MessageBox.Show(this, "Live trading needs the bot wallet's private key.\nEnter it on the Settings tab or set PUMPBOT_PRIVATE_KEY.",
                    "Private key needed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tabs.SelectedTab = tabSettings;
                return;
            }
            try { trader = LiveTrader.Create(key, txtRpc.Text, _cfg); }
            catch (Exception ex)
            {
                MessageBox.Show(this, "The private key cannot be used.\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ConfirmLive(trader.PublicKey)) { trader.Dispose(); return; }
        }

        _cfg.Live = live;
        _cfg.RpcUrl = txtRpc.Text.Trim();
        var feed = new PumpFeed(chkDump.Checked) { Log = AddLog };
        var bot = new Bot(_cfg, feed, trader) { PauseEntries = chkPause.Checked };
        bot.SetSolPrice(_solUsd);
        bot.OnPinsChanged += () => { if (IsHandleCreated) BeginInvoke(() => SaveConfig(false)); };   // 지정 감시 목록이 바뀌면 바로 저장
        bot.OnLog += AddLog;
        if (live)                                        // 매수·매도 뒤에는 잔액을 다시 조회
        {
            bot.OnBought += (_, _) => { if (IsHandleCreated) BeginInvoke(() => _ = RefreshWalletAsync()); };
            bot.OnClosed += closed => { if (IsHandleCreated) BeginInvoke(() => _ = RefreshWalletAsync()); };
        }
        bot.OnBought += (mint, symbol) =>
        {
            if (_cfg.SoundOnBuy) PlayTradeSound(660, 988);                                      // 올라가는 음
            if (_cfg.OpenChartOnBuy && IsHandleCreated) BeginInvoke(() => ShowPump(mint, symbol));
        };
        bot.OnClosed += t =>
        {
            if (!_cfg.SoundOnSell) return;
            if (t.PnlSol >= 0) PlayTradeSound(988, 1319, 1568);                                  // 수익: 높은 음 3개
            else PlayTradeSound(440, 294);                                                      // 손실: 내려가는 음
        };
        bot.OnTargetReached += pct => { if (IsHandleCreated) BeginInvoke(async () => await StopOnTargetAsync(bot, pct)); };
        _feed = feed; _bot = bot; _trader = trader;
        _cts = new CancellationTokenSource();
        var token = _cts.Token;
        _running = true; _stopping = false;
        SetRunningUi();
        AddLog(live ? $"▶ LIVE started — bot wallet {trader!.PublicKey}" : "▶ Paper trading started (no real orders)");

        try { await Task.Run(() => bot.RunAsync(token)); }
        catch (Exception ex) { AddLog("[Error] " + ex.Message); }
        finally
        {
            _running = false; _stopping = false;
            trader?.Dispose(); _trader = null;
            _cts?.Dispose(); _cts = null;
            AddLog("■ Stopped");
            foreach (var line in bot.GetSummaryText().Split('\n')) AddLog("   " + line.TrimEnd('\r'));
            RefreshView();
            SetRunningUi();
            if (_closeAfterStop) Close();
        }
    }

    /// <summary>목표 수익률 도달: 알림음 → 보유분 청산 → 정지 → 안내창</summary>
    private async Task StopOnTargetAsync(Bot bot, double pct)
    {
        if (!_running || _stopping || !ReferenceEquals(bot, _bot)) return;
        _stopping = true;
        btnStop.Enabled = false;
        PlayAlarm();
        bot.CloseAll("Target-return exit");
        for (int i = 0; i < 90 && bot.OpenCount > 0; i++) await Task.Delay(500);
        bool left = bot.OpenCount > 0;
        _cts?.Cancel();
        MessageBox.Show(this,
            $"Stopped automatically at the target return. (reached {pct:+0.0}%)" +
            (left ? "\n\nSome positions were not closed. Check the wallet." : ""),
            "Target reached", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private int _soundBusy;          // 매매음이 겹치지 않도록
    private volatile bool _alarm;    // 목표 달성음이 울리는 동안은 매매음을 내지 않음

    /// <summary>목표 달성 알림음 (음 3개를 3번)</summary>
    private void PlayAlarm()
    {
        _alarm = true;
        _ = Task.Run(() =>
        {
            try { PlayTones(200, 3, 880, 1109, 1319); }
            catch (Exception ex) { AddLog("[Sound failed] " + ex.Message); }
            finally { _alarm = false; }
        });
    }

    /// <summary>매수·매도 알림음. 다른 소리가 나는 중이면 건너뜀</summary>
    private void PlayTradeSound(params double[] notes)
    {
        if (_alarm || Interlocked.CompareExchange(ref _soundBusy, 1, 0) != 0) return;
        _ = Task.Run(() =>
        {
            try { PlayTones(120, 1, notes); }
            catch (Exception ex) { AddLog("[Sound failed] " + ex.Message); }
            finally { Interlocked.Exchange(ref _soundBusy, 0); }
        });
    }

    /// <summary>파일 없이 메모리에서 WAV 를 만들어 재생</summary>
    private static void PlayTones(int millis, int repeat, params double[] notes)
    {
        const int rate = 22050;
        int len = rate * millis / 1000, bytes = notes.Length * len * 2;
        var ms = new MemoryStream();
        var w = new BinaryWriter(ms);
        w.Write("RIFF"u8); w.Write(36 + bytes); w.Write("WAVEfmt "u8);
        w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(rate); w.Write(rate * 2); w.Write((short)2); w.Write((short)16);
        w.Write("data"u8); w.Write(bytes);
        foreach (var f in notes)
            for (int i = 0; i < len; i++) w.Write((short)(Math.Sin(2 * Math.PI * f * i / rate) * 12000));
        using var player = new System.Media.SoundPlayer(ms);
        for (int i = 0; i < repeat; i++) { ms.Position = 0; player.Stream = ms; player.PlaySync(); }
    }

    private async void btnStop_Click(object? sender, EventArgs e) => await StopAsync();

    private async Task StopAsync()
    {
        if (!_running || _stopping || _bot == null) return;
        _stopping = true;
        btnStop.Enabled = false;
        var bot = _bot;
        try
        {
            if (bot.IsLive && bot.OpenCount > 0)
            {
                var r = MessageBox.Show(this,
                    $"You have {bot.OpenCount} open position(s).\n\n[Yes]  Sell all, then stop\n[No]  Stop without selling (handle them in the wallet)\n[Cancel]  Keep running",
                    "Stopped", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (r == DialogResult.Cancel) { _stopping = false; _closeAfterStop = false; SetRunningUi(); return; }
                if (r == DialogResult.Yes)
                {
                    bot.PauseEntries = true;
                    bot.CloseAll("Sold on stop");
                    AddLog("Selling all open positions...");
                    for (int i = 0; i < 90 && bot.OpenCount > 0; i++) await Task.Delay(500);
                    if (bot.OpenCount > 0) AddLog("[Warning] Some positions were not closed. Check the wallet.");
                }
            }
            _cts?.Cancel();
        }
        catch (Exception ex) { AddLog("Error while stopping: " + ex.Message); }
    }

    private void btnCloseAll_Click(object? sender, EventArgs e)
    {
        if (_bot == null || !_running) return;
        if (_bot.IsLive &&
            MessageBox.Show(this, "Sell all open positions at market. Continue?", "Sell all", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        _bot.CloseAll();
        AddLog("Sell-all requested");
    }

    private void chkPause_CheckedChanged(object? sender, EventArgs e)
    {
        if (_bot != null) _bot.PauseEntries = chkPause.Checked;
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!_running) { ApplyUiToConfig(); SaveConfig(false); _caCts.Cancel(); return; }   // 닫을 때도 저장
        e.Cancel = true;                 // 정지가 끝나면 스스로 닫힘
        _closeAfterStop = true;
        _ = StopAsync();
    }

    /// <summary>실거래 확인 창 (모양은 LiveConfirmForm.Designer.cs): [예] 를 눌러야 진행</summary>
    private bool ConfirmLive(string wallet)
    {
        using var f = new LiveConfirmForm();
        f.Configure(wallet, _cfg.BuySol, _cfg.MaxTotalSpendSol, _cfg.MaxOpenPositions);
        return f.ShowDialog(this) == DialogResult.OK;
    }

    // ═════════════════════════════════════════════════════
    //  화면 갱신 (1초마다)
    // ═════════════════════════════════════════════════════
    private static void Fill(ListView lv, List<(string[] Cells, Color? Color, string Tag)> rows)
    {
        // 1초마다 목록을 다시 채우므로, 선택한 줄과 스크롤 위치를 기억했다가 복원합니다 (우클릭 메뉴가 안정적으로 뜨도록)
        string? sel = lv.SelectedItems.Count > 0 ? lv.SelectedItems[0].Tag as string : null;
        int top = lv.TopItem?.Index ?? 0;
        lv.BeginUpdate();
        try
        {
            lv.Items.Clear();
            foreach (var r in rows)
            {
                var it = new ListViewItem(r.Cells) { Tag = r.Tag };
                if (r.Color.HasValue) it.ForeColor = r.Color.Value;
                lv.Items.Add(it);
                if (!string.IsNullOrEmpty(sel) && r.Tag == sel) it.Selected = true;
            }
            if (top > 0 && top < lv.Items.Count) lv.TopItem = lv.Items[top];
        }
        finally { lv.EndUpdate(); }
    }

    private static Color? PnlColor(double v) => v > 0 ? Up : v < 0 ? Down : null;

    private void tmrRefresh_Tick(object? sender, EventArgs e) => RefreshView();

    private void RefreshView()
    {
        var bot = _bot; var feed = _feed;
        if (bot == null || feed == null) { stConn.Text = "○ Stopped"; stConn.ForeColor = Color.DimGray; return; }

        if (_running)
        {
            stConn.Text = feed.Connected ? "● Connected" : "○ Disconnected (reconnecting)";
            stConn.ForeColor = feed.Connected ? Color.SeaGreen : Color.Firebrick;
        }
        else { stConn.Text = "○ Stopped"; stConn.ForeColor = Color.DimGray; }

        var st = bot.GetStats();
        stCounts.Text = $"Watching {st.Tracked} · held {st.Open}" + (st.Pending > 0 ? $" (pending {st.Pending})" : "") +
                        $" · closed {st.Closed} (won {st.Wins})" +
                        $" · held {st.HeldSol:0.###} SOL · bought {st.BoughtSol:0.###} SOL";
        stPnl.Text = $"Total P/L {st.PnlSol:+0.0000;-0.0000;0.0000} SOL" + (bot.IsLive ? " (estimate)" : "");
        stPnl.ForeColor = st.PnlSol > 0 ? Up : st.PnlSol < 0 ? Down : SystemColors.ControlText;

        var pos = bot.SnapshotPositions().Select(p => (new[]
        {
            p.Symbol, Bot.Short(p.Mint), Elapsed(p.HeldSec), McapText(p.EntryMcap), McapText(p.Mcap),
            p.PnlPct.ToString("+0.0;-0.0;0.0"), p.SolIn.ToString("0.000"), p.Closing ? "Closing" : "Held"
        }, PnlColor(p.PnlPct), p.Mint)).ToList();
        Fill(lvPos, pos);

        var tok = bot.SnapshotTokens().Select(t => (new[]
        {
            t.Symbol, Bot.Short(t.Mint), Elapsed(t.AgeSec), McapText(t.Mcap),
            t.Buys.ToString(), t.Sells.ToString(), t.Buyers.ToString(),
            t.Holders >= 0 ? t.Holders.ToString() : "-", t.Holders >= 0 ? t.TopPct.ToString("0.0") + "%" : "-", t.Status
        }, (Color?)null, t.Mint)).ToList();
        Fill(lvTok, tok);

        var closed = bot.SnapshotClosed().Select(c => (new[]
        {
            c.Symbol, c.Mode, c.Reason, Elapsed(c.HoldSeconds), McapText(c.EntryMcap), McapText(c.ExitMcap),
            c.SolIn.ToString("0.000"),
            c.PnlSol.ToString("+0.0000;-0.0000;0.0000"), c.PnlPct.ToString("+0.0;-0.0;0.0")
        }, PnlColor(c.PnlSol), c.Mint)).ToList();
        Fill(lvClosed, closed);
    }

    private void AddLog(string msg)
    {
        if (IsDisposed || Disposing) return;
        if (InvokeRequired)
        {
            try { BeginInvoke(new Action(() => AddLog(msg))); } catch { }
            return;
        }
        txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}{Environment.NewLine}");
        if (txtLog.TextLength > 200_000)
        {
            txtLog.Select(0, 50_000);
            txtLog.SelectedText = "";
            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.ScrollToCaret();
        }
    }

    // ═════════════════════════════════════════════════════
    //  로그 탭
    // ═════════════════════════════════════════════════════
    private void btnClearLog_Click(object? sender, EventArgs e) => txtLog.Clear();

    private void btnCsv_Click(object? sender, EventArgs e)
    {
        if (!File.Exists(Bot.CsvPath)) { MessageBox.Show(this, "No trades recorded yet.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        try { Process.Start(new ProcessStartInfo { FileName = Bot.CsvPath, UseShellExecute = true }); }
        catch (Exception ex) { AddLog("Could not open: " + ex.Message); }
    }

    // ═════════════════════════════════════════════════════
    //  목록: 더블클릭 = 주소 복사 / 우클릭 메뉴
    // ═════════════════════════════════════════════════════
    private static string? SelectedMint(ListView lv) =>
        lv.SelectedItems.Count > 0 && lv.SelectedItems[0].Tag is string m && m.Length > 0 ? m : null;

    private void lv_ItemActivate(object? sender, EventArgs e)
    {
        if (sender is ListView lv && SelectedMint(lv) is { } mint) CopyText(mint, "Copied token address: " + mint);
    }

    private void ctxList_Opening(object? sender, CancelEventArgs e)
    {
        _ctxMint = ctxList.SourceControl is ListView lv ? SelectedMint(lv) ?? "" : "";
        if (_ctxMint.Length == 0) e.Cancel = true;     // 선택한 줄이 없으면 메뉴를 띄우지 않음
    }

    private void miCopyMint_Click(object? sender, EventArgs e)
    {
        if (_ctxMint.Length > 0) CopyText(_ctxMint, "Copied token address: " + _ctxMint);
    }

    private async void miVerifyMint_Click(object? sender, EventArgs e)
    {
        if (_ctxMint.Length == 0) return;
        txtCa.Text = _ctxMint;
        tabs.SelectedTab = tabCa;
        await RunCaVerifyAsync();
    }

    private void CopyText(string text, string logMessage)
    {
        try { Clipboard.SetText(text); AddLog(logMessage); }
        catch (Exception ex) { AddLog("Copy failed: " + ex.Message); }
    }

    private void OpenUrl(string url)
    {
        try { Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true }); }
        catch (Exception ex) { AddLog("Could not open: " + ex.Message); }
    }

    // ═════════════════════════════════════════════════════
    //  CA 검증 탭 (검증 로직은 CaVerifier.cs)
    // ═════════════════════════════════════════════════════
    private void ResetCaView()
    {
        lvCa.Items.Clear();
        lblCaVerdict.Text = "Enter an address and press [Verify CA]";
        lblCaVerdict.ForeColor = SystemColors.ControlText;
        lblCaDetail.Text = "";
        SetCaButtons();
    }

    private void SetCaButtons()
    {
        bool has = _caMint.Length > 0;
        btnCaSolscan.Enabled = btnCaPump.Enabled = btnCaCopy.Enabled = has;
        btnCaVerify.Enabled = !_caBusy;
        btnCaPaste.Enabled = !_caBusy;
    }

    private void btnCaPaste_Click(object? sender, EventArgs e)
    {
        try
        {
            string t = Clipboard.GetText();
            if (string.IsNullOrWhiteSpace(t)) { AddLog("The clipboard is empty."); return; }
            txtCa.Text = t.Trim();
        }
        catch (Exception ex) { AddLog("Paste failed: " + ex.Message); return; }
        btnCaVerify.PerformClick();
    }

    private void txtCa_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnCaVerify.PerformClick();
    }

    private async void btnCaVerify_Click(object? sender, EventArgs e) => await RunCaVerifyAsync();

    private async Task RunCaVerifyAsync()
    {
        if (_caBusy) return;
        if (!CaVerifier.TryParseAddress(txtCa.Text, out var mint))
        {
            _caMint = "";
            lvCa.Items.Clear();
            lblCaVerdict.Text = "✖ Not a valid token address";
            lblCaVerdict.ForeColor = Down;
            lblCaDetail.Text = "Paste an address (32–44 characters) or a pump.fun / solscan link.";
            SetCaButtons();
            return;
        }

        txtCa.Text = mint;
        _caMint = mint;
        _caBusy = true;
        lblCaVerdict.Text = "Verifying…";
        lblCaVerdict.ForeColor = SystemColors.ControlText;
        lblCaDetail.Text = "Reading on-chain data (takes a few seconds).";
        lvCa.Items.Clear();
        SetCaButtons();

        try
        {
            using var verifier = CaVerifier.Create(txtRpc.Text);
            var report = await verifier.VerifyAsync(mint, _caCts.Token);
            if (IsDisposed) return;
            ShowCaReport(report);
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            if (IsDisposed) return;
            lblCaVerdict.Text = "✖ Could not verify";
            lblCaVerdict.ForeColor = Down;
            lblCaDetail.Text = ex.Message;
        }
        finally
        {
            _caBusy = false;
            if (!IsDisposed) SetCaButtons();
        }
    }

    private void ShowCaReport(CaReport rep)
    {
        var rows = rep.Checks.Select(c => (new[]
        {
            c.Name, c.Value, LevelText(c.Level), c.Note
        }, LevelColor(c.Level), "")).ToList();
        Fill(lvCa, rows);

        lblCaVerdict.Text = rep.Verdict;
        lblCaVerdict.ForeColor = LevelColor(rep.Overall) ?? SystemColors.ControlText;
        lblCaDetail.Text = $"As of {rep.CheckedAt:HH:mm:ss} · {rep.Mint}\n" +
                           "'No risk signs' is not a safety guarantee. Only on-chain items are checked; split wallets and off-chain scams are not visible.";
        AddLog($"[Verify CA] {Bot.Short(rep.Mint)}  →  {rep.Verdict}");
    }

    private static string LevelText(CaLevel l) => l switch
    {
        CaLevel.Ok => "✔ OK",
        CaLevel.Warn => "⚠ Caution",
        CaLevel.Bad => "✖ Danger",
        _ => "ⓘ Info"
    };

    private static Color? LevelColor(CaLevel l) => l switch
    {
        CaLevel.Ok => Up,
        CaLevel.Warn => Caution,
        CaLevel.Bad => Down,
        _ => null
    };

    private void btnCaSolscan_Click(object? sender, EventArgs e)
    {
        if (_caMint.Length > 0) OpenUrl("https://solscan.io/token/" + _caMint);
    }

    private void btnCaPump_Click(object? sender, EventArgs e)
    {
        if (_caMint.Length > 0) OpenUrl("https://pump.fun/coin/" + _caMint);
    }

    private void btnCaCopy_Click(object? sender, EventArgs e)
    {
        if (_caMint.Length > 0) CopyText(_caMint, "Copied token address: " + _caMint);
    }

    private void pictureBox1_Click(object sender, EventArgs e)
    {
        OpenUrl("https://autoloop.co.kr");
    }
}
