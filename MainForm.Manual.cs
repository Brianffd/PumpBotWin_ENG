namespace PumpBot;

/// <summary>
/// 대시보드 하단의 수동 [매수]/[매도] 버튼 줄의 동작. (모양은 MainForm.Designer.cs 의 pnlManual 등 — 디자이너에서 편집 가능)
/// </summary>
public sealed partial class MainForm
{
    private string _selMint = "", _selSymbol = "";

    private void InitManualPanel()
    {
        nudManualSol.Value = Math.Clamp((decimal)_cfg.ManualBuySol, nudManualSol.Minimum, nudManualSol.Maximum);
        UpdateManualPanel();
    }

    private void nudManualSol_ValueChanged(object? sender, EventArgs e)
    {
        if (_ready) _cfg.ManualBuySol = (double)nudManualSol.Value;
    }

    private void tmrManual_Tick(object? sender, EventArgs e) => UpdateManualPanel();

    /// <summary>목록을 누르면(좌/우 클릭 모두) 그 토큰을 '선택'으로 기억. 목록이 1초마다 다시 채워지므로 선택 상태 대신 주소를 따로 보관</summary>
    private void lv_SelectToken(object? sender, MouseEventArgs e)
    {
        if (sender is not ListView lv) return;
        var item = lv.HitTest(e.Location).Item;
        if (item?.Tag is not string mint || mint.Length == 0) return;
        _selMint = mint;
        _selSymbol = item.Text.TrimStart('★', ' ');
        UpdateManualPanel();
    }

    private void UpdateManualPanel()
    {
        var bot = _bot;
        var info = _running && bot != null && _selMint.Length > 0 ? bot.GetTokenInfo(_selMint) : null;

        lblSel.Text = _selMint.Length == 0 ? "Selected: (click a token in a list)"
            : $"Selected: {_selSymbol} ({Bot.Short(_selMint)})" + (_running && info == null ? "  · not watched" : "");
        btnManualBuy.Enabled = info != null && !info.HasPosition;
        btnManualSell.Enabled = info?.HasPosition == true;
    }

    private void btnManualBuy_Click(object? sender, EventArgs e)
    {
        var bot = _bot;
        if (bot == null || _selMint.Length == 0) return;
        double sol = (double)nudManualSol.Value;
        if (bot.IsLive && MessageBox.Show(this, $"Buy {sol} SOL of {_selSymbol} with real money. Continue?",
                "Manual buy", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        if (bot.ManualBuy(_selMint, sol, chkManualTpSl.Checked) is { } err) AddLog("[Manual buy not possible] " + err);
    }

    private void btnManualSell_Click(object? sender, EventArgs e)
    {
        var bot = _bot;
        if (bot == null || _selMint.Length == 0) return;
        if (bot.IsLive && MessageBox.Show(this, $"Sell all of {_selSymbol} at market. Continue?",
                "Manual sell", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        if (bot.ManualSell(_selMint) is { } err) AddLog("[Manual sell not possible] " + err);
    }

    // ── 주소로 감시 추가 ──
    /// <summary>
    /// 텍스트(토큰 주소 또는 pump.fun 주소)에서 주소를 찾아 지정 감시에 올림. 봇이 꺼져 있으면 목록에만 저장해 두었다가 [시작] 때 감시.
    /// 입력창과 CA 검증 탭의 버튼이 함께 사용
    /// </summary>
    private bool PinMintFromUi(string text)
    {
        var mints = MintText.Extract(text);
        if (mints.Count == 0) { AddLog("No token address found. Paste an address (CA) or pump.fun URL."); return false; }
        foreach (var mint in mints)
        {
            if (_running && _bot != null) _bot.Pin(mint);       // 목록 저장은 Bot.OnPinsChanged 가 처리
            else if (!_cfg.PinnedMints.Contains(mint)) _cfg.PinnedMints.Add(mint);
            _selMint = mint; _selSymbol = Bot.Short(mint);
        }
        if (_running && _bot != null) AddLog($"Pinned {mints.Count} token(s).");
        else { SaveConfig(false); AddLog($"Saved {mints.Count} token(s) to the watch list. Press [Start] to watch."); }
        UpdateManualPanel();
        return true;
    }

    private void btnAddMint_Click(object? sender, EventArgs e)
    {
        if (PinMintFromUi(txtAddMint.Text)) txtAddMint.Clear();
    }

    private void txtAddMint_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnAddMint_Click(sender, EventArgs.Empty);
    }

    private void btnUnpinAll_Click(object? sender, EventArgs e)
    {
        if (_running && _bot != null) _bot.UnpinAll();
        else { _cfg.PinnedMints.Clear(); SaveConfig(false); }
        AddLog("All pins removed.");
    }
}
