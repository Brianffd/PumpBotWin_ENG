namespace PumpBot;

/// <summary>[설정] 탭 맨 위의 설정 목록: 저장해 두고 클릭하면 적용</summary>
public partial class MainForm
{
    private GroupBox? _presetGroup;
    private PresetStore? _presets;
    private readonly ListBox _presetList = new() { Width = 320, Height = 130, IntegralHeight = false };
    private readonly TextBox _presetName = new() { Width = 220, PlaceholderText = "Preset name" };

    // 화면에 칸이 없는 상승 돌파 설정도 함께 저장
    private static readonly string[] HiddenPresetProps =
    {
        "BreakoutEntry", "BreakoutPct", "BreakoutMaxChasePct", "BreakoutWindowSeconds", "BreakoutMaxHoldSeconds", "BreakoutSlots"
    };

    private void InitPresetPanel()
    {
        _presets = new PresetStore(Path.Combine(Path.GetDirectoryName(_cfgPath) ?? "", "presets.json"));
        if (_presets.LoadError != null) AddLog("[Failed to read presets] " + _presets.LoadError);

        var save = new Button { Text = "Save current settings", AutoSize = true };
        var delete = new Button { Text = "Delete selected", AutoSize = true };
        save.Click += (_, _) => SavePreset();
        delete.Click += (_, _) => DeletePreset();
        _presetList.MouseClick += (_, e) =>
        {
            int i = _presetList.IndexFromPoint(e.Location);
            if (e.Button == MouseButtons.Left && i >= 0) ApplyPreset((string)_presetList.Items[i]);
        };

        var right = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        right.Controls.AddRange(new Control[]
        {
            _presetName, save, delete,
            new Label { Text = "Click a preset to apply it.", AutoSize = true }
        });
        var row = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, Padding = new Padding(8), WrapContents = false };
        row.Controls.Add(_presetList);
        row.Controls.Add(right);

        _presetGroup = new GroupBox { Text = "Saved presets", AutoSize = true, MinimumSize = new Size(600, 0) };
        _presetGroup.Controls.Add(row);
        flowSettings.Controls.Add(_presetGroup);
        flowSettings.Controls.SetChildIndex(_presetGroup, 0);
        RefreshPresetList(null);
    }

    private void RefreshPresetList(string? select)
    {
        _presetList.Items.Clear();
        foreach (var name in _presets!.Items.Keys) _presetList.Items.Add(name);
        if (select != null) _presetList.SelectedItem = select;
    }

    private void SavePreset()
    {
        string name = _presetName.Text.Trim();
        if (name.Length == 0) { MessageBox.Show(this, "Enter a preset name.", "Save preset"); return; }
        if (_presets!.Items.ContainsKey(name) &&
            MessageBox.Show(this, $"Overwrite preset '{name}'?", "Save preset", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try
        {
            ApplyUiToConfig();
            _presets.Put(name, _cfg, _nuds.Keys.Concat(_flags.Keys).Concat(_texts.Keys).Concat(HiddenPresetProps).Where(p => p != "LiveBreakout"));   // 실거래 켜짐은 저장 안 함
            SaveConfig(false);
            RefreshPresetList(name);
            AddLog($"Saved preset '{name}'.");
        }
        catch (Exception ex) { AddLog("Failed to save preset: " + ex.Message); }
    }

    private void ApplyPreset(string name)
    {
        if (_running) return;
        try
        {
            ApplyUiToConfig();             // 프리셋에 없는 항목은 지금 값을 유지
            _presets!.Apply(name, _cfg);
            LoadConfigToUi();
            ApplyUiToConfig();
            SaveConfig(false);
            ApplyDevFilterEnabled();
            ApplyRsiEnabled();
            _presetName.Text = name;
            AddLog($"Applied preset '{name}'.");
        }
        catch (Exception ex) { AddLog("Failed to apply preset: " + ex.Message); }
    }

    private void DeletePreset()
    {
        if (_presetList.SelectedItem is not string name) return;
        if (MessageBox.Show(this, $"Delete preset '{name}'?", "Delete preset", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try { _presets!.Remove(name); RefreshPresetList(null); _presetName.Clear(); }
        catch (Exception ex) { AddLog("Failed to delete preset: " + ex.Message); }
    }
}
