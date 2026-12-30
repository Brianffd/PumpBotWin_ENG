using System.Security.Cryptography;

namespace PumpBot;

/// <summary>[설정] 탭의 개인키 암호화 저장·불러오기</summary>
public partial class MainForm
{
    private static string KeyFile => Path.Combine(AppContext.BaseDirectory, "wallet.key");

    private void InitKeyPanel()
    {
        var row = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, Padding = new Padding(8), WrapContents = false };
        var save = new Button { Text = "Save key encrypted", AutoSize = true };
        var load = new Button { Text = "Load saved key", AutoSize = true };
        var delete = new Button { Text = "Delete saved key", AutoSize = true };
        save.Click += (_, _) => SaveKey();
        load.Click += (_, _) => LoadKey();
        delete.Click += (_, _) => DeleteKey();
        row.Controls.AddRange(new Control[] { save, load, delete });

        var group = new GroupBox { Text = "Private key storage (password encrypted)", AutoSize = true, MinimumSize = new Size(600, 0) };
        group.Controls.Add(row);
        flowSettings.Controls.Add(group);
        flowSettings.Controls.SetChildIndex(group, 1);
    }

    private void SaveKey()
    {
        if (_running) return;
        string key = txtKey.Text.Trim();
        if (key.Length == 0) { MessageBox.Show(this, "Enter the private key first.", "Save key"); return; }
        try
        {
            using (LiveTrader.Create(key, txtRpc.Text, _cfg)) { }          // 키 형식 확인
            if (File.Exists(KeyFile) && MessageBox.Show(this, "Overwrite the saved key?", "Save key", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (AskPassword("New password (8+ characters)") is not { } first) return;
            if (first.Length < 8) { MessageBox.Show(this, "Password must be at least 8 characters.", "Save key"); return; }
            if (AskPassword("Enter the password again") is not { } second) return;
            if (first != second) { MessageBox.Show(this, "Passwords do not match.", "Save key"); return; }
            KeyVault.Save(KeyFile, key, first);
            AddLog("Private key saved encrypted (wallet.key).");
        }
        catch (Exception ex) { MessageBox.Show(this, "Could not save: " + ex.Message, "Save key"); }
    }

    private void LoadKey()
    {
        if (_running) return;
        if (!File.Exists(KeyFile)) { MessageBox.Show(this, "There is no saved key.", "Load key"); return; }
        if (AskPassword("Password") is not { } password) return;
        try
        {
            txtKey.Text = KeyVault.Load(KeyFile, password);
            AddLog("Saved private key loaded.");
            _ = RefreshWalletAsync();
        }
        catch (CryptographicException) { MessageBox.Show(this, "Wrong password or damaged file.", "Load key"); }
        catch (Exception ex) { MessageBox.Show(this, "Could not load: " + ex.Message, "Load key"); }
    }

    private void DeleteKey()
    {
        if (_running || !File.Exists(KeyFile)) return;
        if (MessageBox.Show(this, "Delete the saved key file?", "Delete key", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try { File.Delete(KeyFile); AddLog("Saved key file deleted."); }
        catch (Exception ex) { AddLog("Failed to delete key file: " + ex.Message); }
    }

    private string? AskPassword(string title)
    {
        using var form = new Form
        {
            Text = title, FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent,
            MaximizeBox = false, MinimizeBox = false, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink
        };
        var box = new TextBox { UseSystemPasswordChar = true, Width = 280 };
        var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, AutoSize = true };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, Padding = new Padding(12) };
        var buttons = new FlowLayoutPanel { AutoSize = true };
        buttons.Controls.AddRange(new Control[] { ok, cancel });
        panel.Controls.AddRange(new Control[] { box, buttons });
        form.Controls.Add(panel);
        form.AcceptButton = ok;
        form.CancelButton = cancel;
        return form.ShowDialog(this) == DialogResult.OK && box.Text.Length > 0 ? box.Text : null;
    }
}
