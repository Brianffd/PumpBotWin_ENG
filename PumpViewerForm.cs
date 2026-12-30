using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace PumpBot;

/// <summary>
/// pump.fun 토큰 페이지를 보여주는 내장 브라우저 창 (WebView2).
/// 토큰을 클릭할 때마다 같은 창에서 주소만 바뀝니다. 창을 닫으면 숨기기만 해서 다음에 빨리 열립니다.
/// WebView2 런타임이 없으면 예외가 나므로, 호출한 쪽에서 기본 브라우저로 대체합니다.
/// </summary>
public sealed class PumpViewerForm : Form
{
    private readonly WebView2 _web = new() { Dock = DockStyle.Fill };
    private Task? _init;
    private int _request;          // 가장 마지막에 요청한 토큰만 표시
    public bool AllowClose { get; set; }

    public PumpViewerForm()
    {
        Text = "pump.fun";
        Size = new Size(1920, 1080);
        StartPosition = FormStartPosition.Manual;
        Controls.Add(_web);
    }

    public async Task NavigateAsync(string url, string title)
    {
        if (!Visible)
        {
            // 열 때마다 1920×1080 (화면이 더 작으면 화면에 맞춤), 가운데 배치
            var area = Screen.FromPoint(Cursor.Position).WorkingArea;
            WindowState = FormWindowState.Normal;
            Size = new Size(Math.Min(1920, area.Width), Math.Min(1080, area.Height));
            Location = new Point(area.X + (area.Width - Width) / 2, area.Y + (area.Height - Height) / 2);
            Show();                                 // WebView2 는 창 핸들이 있어야 초기화됨
        }
        int request = ++_request;
        await (_init ??= InitAsync());
        if (request != _request || IsDisposed) return;
        Text = "pump.fun — " + title;
        _web.CoreWebView2.Navigate(url);
        if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
        Activate();
    }

    private async Task InitAsync()
    {
        string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PumpBotWin", "WebView2");
        var env = await CoreWebView2Environment.CreateAsync(null, dir);
        await _web.EnsureCoreWebView2Async(env);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!AllowClose && e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; Hide(); return; }
        base.OnFormClosing(e);
    }
}
