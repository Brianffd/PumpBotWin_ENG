using System.ComponentModel;

namespace PumpBot;

/// <summary>
/// 지정 토큰 기능 (MainForm 의 일부): 목록 우클릭 메뉴의 감시 고정 / 수동 매수·매도 / 하락 시 매수 예약,
/// 그리고 토큰을 클릭하면 pump.fun 페이지를 내장 창으로 보여주는 기능.
/// 메뉴·버튼·열 모양은 MainForm.Designer.cs (디자이너)에 있습니다.
/// </summary>
public sealed partial class MainForm
{
    private PumpViewerForm? _viewer;

    /// <summary>메뉴·버튼·열은 모두 MainForm.Designer.cs 에 있습니다. 여기서는 코드로만 가능한 연결만 합니다.</summary>
    private void InitTokenExtras()
    {
        FormClosed += (_, _) =>
        {
            if (_viewer is { IsDisposed: false } v) { v.AllowClose = true; v.Close(); }
        };
    }

    private void miPump_Click(object? sender, EventArgs e) => ShowPump(_ctxMint, null);

    private void miDipCancel_Click(object? sender, EventArgs e)
    {
        if (_bot != null && _ctxMint.Length > 0) _bot.CancelDip(_ctxMint);
    }

    private void UpdateTokenMenu(object? sender, CancelEventArgs e)
    {
        if (e.Cancel) return;
        bool running = _running && _bot != null;
        var info = running ? _bot!.GetTokenInfo(_ctxMint) : null;

        miPin.Text = info?.Pinned == true ? "Unpin" : "Pin to watch";
        miPin.Enabled = info != null;
        miBuy.Enabled = info != null && !info.HasPosition;
        miSell.Enabled = info?.HasPosition == true;
        miDip.Enabled = info != null;
        miDipCancel.Enabled = info?.HasDip == true;
    }

    // ── 클릭 → pump.fun ──
    private void lv_MouseClick(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || !_cfg.OpenOnClick || sender is not ListView lv) return;
        var item = lv.HitTest(e.Location).Item;
        if (item?.Tag is string mint && mint.Length > 0) ShowPump(mint, item.Text);
    }

    /// <summary>pump.fun 토큰 페이지를 내장 창(WebView2)으로 열기. 내장 창을 쓸 수 없으면 기본 브라우저로 엽니다.</summary>
    private async void ShowPump(string mint, string? title)
    {
        if (mint.Length == 0) return;
        string url = "https://pump.fun/coin/" + mint;
        if (_cfg.OpenChartInEdge)
        {
            try
            {
                // Edge 가 이미 켜져 있으면 새 탭으로 열림
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("msedge.exe", url) { UseShellExecute = true });
                return;
            }
            catch (Exception ex) { AddLog("Could not open Edge, using the built-in window: " + ex.Message); }
        }
        try
        {
            if (_viewer == null || _viewer.IsDisposed) _viewer = new PumpViewerForm();
            await _viewer.NavigateAsync(url, string.IsNullOrWhiteSpace(title) ? Bot.Short(mint) : title);
        }
        catch (Exception ex)
        {
            AddLog("Built-in window failed, using the default browser: " + ex.Message);
            try { _viewer?.Dispose(); } catch { }
            _viewer = null;
            OpenUrl(url);
        }
    }

    // ── 지정 토큰 메뉴 동작 ──
    private void miPin_Click(object? sender, EventArgs e)
    {
        var bot = _bot;
        if (bot == null || _ctxMint.Length == 0) return;
        if (bot.GetTokenInfo(_ctxMint)?.Pinned == true) { bot.Unpin(_ctxMint); AddLog("Unpinned: " + Bot.Short(_ctxMint)); }
        else { bot.Pin(_ctxMint); AddLog("Pinned (never auto-removed): " + Bot.Short(_ctxMint)); }
    }

    private void miBuy_Click(object? sender, EventArgs e)
    {
        var bot = _bot; string mint = _ctxMint;
        if (bot == null || mint.Length == 0 || bot.GetTokenInfo(mint) is not { } info) return;
        using var f = new OrderForm(OrderForm.Kind.Buy, info.Symbol, info.Mcap, _cfg.BuySol, _cfg.DipBuyPct, bot.IsLive);
        if (f.ShowDialog(this) != DialogResult.OK) return;
        if (bot.IsLive && MessageBox.Show(this, $"Buy {f.Sol} SOL of {info.Symbol} with real money. Continue?",
                "Manual buy", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        if (bot.ManualBuy(mint, f.Sol, f.TpSl) is { } err) AddLog("[Manual buy not possible] " + err);
    }

    private void miSell_Click(object? sender, EventArgs e)
    {
        var bot = _bot; string mint = _ctxMint;
        if (bot == null || mint.Length == 0) return;
        if (bot.IsLive && MessageBox.Show(this, "Sell all of this token at market. Continue?",
                "Manual sell", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        if (bot.ManualSell(mint) is { } err) AddLog("[Manual sell not possible] " + err);
    }

    private void miDip_Click(object? sender, EventArgs e)
    {
        var bot = _bot; string mint = _ctxMint;
        if (bot == null || mint.Length == 0 || bot.GetTokenInfo(mint) is not { } info) return;
        using var f = new OrderForm(OrderForm.Kind.Dip, info.Symbol, info.Mcap, _cfg.BuySol, _cfg.DipBuyPct, bot.IsLive);
        if (f.ShowDialog(this) != DialogResult.OK) return;
        if (bot.IsLive && MessageBox.Show(this,
                $"When the condition is met, {f.Sol} SOL of real money is bought automatically (-{f.DropPct:0.#}%). Set it?",
                "Dip buy order", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        _cfg.DipBuyPct = f.DropPct;
        if (bot.SetDip(mint, f.DropPct, f.Sol, f.FromPeak, f.TpSl) is { } err) AddLog("[Cannot set dip buy] " + err);
    }

    private void btnCaPin_Click(object? sender, EventArgs e)
    {
        if (_caMint.Length == 0) { AddLog("Enter an address and press [Verify CA] first."); return; }
        PinMintFromUi(_caMint);
    }
}
