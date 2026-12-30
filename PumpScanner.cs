using System.Globalization;
using System.Text.Json;

namespace PumpBot;

/// <summary>스캔으로 받은 기존 토큰 한 건 (시총은 SOL)</summary>
public sealed record ScanCoin(string Mint, string Name, string Symbol, string Creator, double McapSol, bool Complete, DateTime? CreatedUtc);

/// <summary>
/// pump.fun 의 공개 코인 목록(frontend-api-v3.pump.fun/coins)을 조회해서 '이미 존재하는 토큰'을 찾아옵니다.
/// 비공식 API 라서 주소·응답 형식이 바뀌거나(또는 접속이 차단되어) 실패할 수 있습니다. 실패해도 봇의 다른 기능에는 영향이 없습니다.
/// </summary>
public sealed class PumpScanner : IDisposable
{
    private const string Base = "https://frontend-api-v3.pump.fun/coins";
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(15) };

    public PumpScanner()
    {
        _http.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent",
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0 Safari/537.36");
        _http.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");
        _http.DefaultRequestHeaders.TryAddWithoutValidation("Origin", "https://pump.fun");
        _http.DefaultRequestHeaders.TryAddWithoutValidation("Referer", "https://pump.fun/");
    }

    /// <summary>sort: market_cap | last_trade_timestamp | created_timestamp. pages 페이지(페이지당 50개)를 가져옴</summary>
    public async Task<List<ScanCoin>> FetchAsync(string sort, int pages, CancellationToken ct)
    {
        var all = new List<ScanCoin>();
        for (int p = 0; p < Math.Max(1, pages); p++)
        {
            string url = $"{Base}?offset={p * 50}&limit=50&sort={Uri.EscapeDataString(sort)}&order=DESC&includeNsfw=false";
            using var resp = await _http.GetAsync(url, ct);
            if (!resp.IsSuccessStatusCode)
                throw new InvalidOperationException($"HTTP {(int)resp.StatusCode} (address changed, blocked or rate limited)");
            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));

            var root = doc.RootElement;
            if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("data", out var d)) root = d;
            if (root.ValueKind != JsonValueKind.Array) throw new InvalidOperationException("Unexpected response format.");

            int n = 0;
            foreach (var c in root.EnumerateArray())
            {
                n++;
                if (c.ValueKind != JsonValueKind.Object) continue;
                string mint = Str(c, "mint");
                if (mint.Length == 0) continue;
                double mc = Num(c, "market_cap");
                DateTime? created = null;
                double ts = Num(c, "created_timestamp");
                if (ts > 0) created = ts > 1e11 ? DateTimeOffset.FromUnixTimeMilliseconds((long)ts).UtcDateTime
                                                : DateTimeOffset.FromUnixTimeSeconds((long)ts).UtcDateTime;
                bool complete = c.TryGetProperty("complete", out var cp) && cp.ValueKind == JsonValueKind.True;
                all.Add(new ScanCoin(mint, Str(c, "name"), Str(c, "symbol"), Str(c, "creator"), mc, complete, created));
            }
            if (n < 50) break;                                  // 마지막 페이지
            if (p + 1 < pages) await Task.Delay(300, ct);       // 서버에 부담을 주지 않도록 간격
        }
        return all;
    }

    private static string Str(JsonElement m, string key) =>
        m.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    private static double Num(JsonElement m, string key)
    {
        if (!m.TryGetProperty(key, out var v)) return 0;
        if (v.ValueKind == JsonValueKind.Number) return v.GetDouble();
        if (v.ValueKind == JsonValueKind.String && double.TryParse(v.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var d)) return d;
        return 0;
    }

    public void Dispose() => _http.Dispose();
}
