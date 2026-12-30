using System.Text.Json;

namespace PumpBot;

/// <summary>이름을 붙여 저장한 설정값 목록 (presets.json). 매매 설정만 담고 개인 키·지정 감시 목록은 담지 않습니다.</summary>
public sealed class PresetStore
{
    private readonly string _path;
    private readonly bool _readOnly;       // 파일을 못 읽었으면 덮어쓰지 않음
    public SortedDictionary<string, Dictionary<string, JsonElement>> Items { get; } = new();
    public string? LoadError { get; }

    public PresetStore(string path)
    {
        _path = path;
        try
        {
            if (!File.Exists(path)) return;
            var data = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, JsonElement>>>(File.ReadAllText(path));
            foreach (var (k, v) in data ?? new()) Items[k] = v;
        }
        catch (Exception ex) { _readOnly = true; LoadError = ex.Message; }
    }

    public void Put(string name, BotConfig cfg, IEnumerable<string> props)
    {
        Items[name] = props.Distinct().ToDictionary(p => p,
            p => JsonSerializer.SerializeToElement(typeof(BotConfig).GetProperty(p)!.GetValue(cfg), typeof(BotConfig).GetProperty(p)!.PropertyType));
        Write();
    }

    public void Remove(string name) { if (Items.Remove(name)) Write(); }

    public void Apply(string name, BotConfig cfg)
    {
        foreach (var (p, value) in Items[name])
            if (typeof(BotConfig).GetProperty(p) is { } prop)
                prop.SetValue(cfg, value.Deserialize(prop.PropertyType));
    }

    private void Write()
    {
        if (_readOnly) throw new InvalidOperationException("Cannot read presets.json, so it will not be overwritten. Check the file.");
        File.WriteAllText(_path, JsonSerializer.Serialize(Items, new JsonSerializerOptions { WriteIndented = true }));
    }
}
