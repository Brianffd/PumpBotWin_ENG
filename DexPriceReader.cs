using System.Globalization;
using System.Text.Json;

namespace PumpBot;

/// <summary>졸업한 코인(본딩커브가 끝난 코인)의 시세를 DexScreener 공개 API 에서 읽습니다.</summary>
public sealed class DexPriceReader : IDisposable
{
    private const string WrappedSol = "So11111111111111111111111111111111111111112";
    private const double MinLiquidityUsd = 1000;          // 거래가 거의 없는 풀의 이상한 가격은 무시
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(10) };
    private readonly string _base;

    public DexPriceReader(string baseUrl = "https://api.dexscreener.com") => _base = baseUrl.TrimEnd('/');

    /// <summary>토큰별 시총(SOL). SOL 거래쌍을 우선하고, 없으면 다른 거래쌍의 달러 가격을 SOL 로 환산</summary>
    public async Task<Dictionary<string, double>> FetchAsync(IReadOnlyList<string> mints, double solUsd, CancellationToken ct)
    {
        var best = new Dictionary<string, (bool Sol, double Liquidity, double Mcap)>();
        foreach (var chunk in mints.Chunk(30))             // 한 번에 30개까지
        {
            using var resp = await _http.GetAsync($"{_base}/tokens/v1/solana/{string.Join(",", chunk)}", ct);
            if (!resp.IsSuccessStatusCode) throw new InvalidOperationException($"DexScreener response {(int)resp.StatusCode}");
            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
            if (doc.RootElement.ValueKind != JsonValueKind.Array) continue;
            foreach (var pair in doc.RootElement.EnumerateArray())
            {
                string mint = Text(pair, "baseToken", "address");
                if (!chunk.Contains(mint)) continue;
                bool solPair = Text(pair, "quoteToken", "address") == WrappedSol;
                double price = Number(pair, "priceNative"), liquidity = Number(pair, "liquidity", "usd");
                if (price <= 0 || liquidity < MinLiquidityUsd) continue;
                double usd = Number(pair, "priceUsd"), capUsd = Number(pair, "marketCap");
                double supply = usd > 0 && capUsd > 0 ? capUsd / usd : 1_000_000_000;    // pump.fun 발행량 10억
                double mc;
                if (solPair) mc = price * supply;
                else if (usd > 0 && solUsd > 0) mc = usd * supply / solUsd;              // 다른 코인·USDC 거래쌍
                else continue;
                if (!best.TryGetValue(mint, out var b) || (solPair && !b.Sol) || (solPair == b.Sol && liquidity > b.Liquidity))
                    best[mint] = (solPair, liquidity, mc);
            }
        }
        return best.ToDictionary(x => x.Key, x => x.Value.Mcap);
    }

    private static JsonElement? Find(JsonElement e, string[] path)
    {
        foreach (var name in path)
            if (e.ValueKind != JsonValueKind.Object || !e.TryGetProperty(name, out e)) return null;
        return e;
    }

    private static string Text(JsonElement e, params string[] path) =>
        Find(e, path) is { ValueKind: JsonValueKind.String } v ? v.GetString() ?? "" : "";

    private static double Number(JsonElement e, params string[] path) => Find(e, path) switch
    {
        { ValueKind: JsonValueKind.Number } n => n.GetDouble(),
        { ValueKind: JsonValueKind.String } s when double.TryParse(s.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var d) => d,
        _ => 0
    };

    public void Dispose() => _http.Dispose();
}
