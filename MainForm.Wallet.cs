namespace PumpBot;

/// <summary>[실거래] 를 선택하면 지갑 주소와 SOL 잔액을 조회해서 상단 안내줄에 표시</summary>
public partial class MainForm
{
    private string _walletText = "";
    private int _walletRequest;          // 가장 마지막 조회 결과만 표시

    private void InitWalletCheck()
    {
        rbLive.CheckedChanged += (_, _) => _ = RefreshWalletAsync();
        txtKey.Leave += (_, _) => _ = RefreshWalletAsync();      // 키나 RPC 주소를 바꾸면 다시 확인
        txtRpc.Leave += (_, _) => _ = RefreshWalletAsync();
        lblMode.Click += (_, _) => _ = RefreshWalletAsync();     // 안내줄을 클릭하면 새로고침
    }

    private async Task RefreshWalletAsync()
    {
        int request = ++_walletRequest;
        if (!rbLive.Checked) { _walletText = ""; UpdateModeText(); return; }

        string key = txtKey.Text.Trim();
        if (key.Length == 0) key = Environment.GetEnvironmentVariable("PUMPBOT_PRIVATE_KEY") ?? "";
        if (key.Length == 0) { _walletText = "✖ No wallet: enter the private key on the Settings tab"; UpdateModeText(); return; }

        _walletText = "Checking wallet balance...";
        UpdateModeText();
        string result;
        try
        {
            using var trader = LiveTrader.Create(key, txtRpc.Text, _cfg);
            string who = trader.PublicKey[..4] + "…" + trader.PublicKey[^4..];
            double? sol = await trader.SolBalanceAsync();
            result = sol == null
                ? $"✖ {who} balance check failed: check RPC URL and internet"
                : $"✔ Connected {who} · balance {sol:0.####} SOL ({DateTime.Now:HH:mm:ss})"
                  + (sol < _cfg.BuySol + 0.01 ? " ⚠ Low balance" : "");
        }
        catch (Exception ex) { result = "✖ Wallet connection failed: " + ex.Message; }

        if (request != _walletRequest || IsDisposed) return;
        _walletText = result;
        UpdateModeText();
        AddLog("[Wallet] " + result);
    }
}
