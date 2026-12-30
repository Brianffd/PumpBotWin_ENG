using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace PumpBot;

/// <summary>
/// pump.fun 본딩커브 계정을 솔라나 RPC 로 읽어 시총(SOL)을 계산합니다.
/// 요청 한 번(getMultipleAccounts)에 토큰 100개까지 조회합니다.
/// </summary>
public sealed partial class CurvePriceReader : IDisposable
{
    private const string WrappedSol = "So11111111111111111111111111111111111111112";
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(10) };
    private readonly string _url;
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, string> _curves = new();   // 토큰 주소 → 본딩커브 주소

    public CurvePriceReader(string? url) =>
        _url = string.IsNullOrWhiteSpace(url) ? "https://api.mainnet-beta.solana.com" : url.Trim();

    internal string CurveOf(string mint)
    {
        if (_curves.TryGetValue(mint, out var c)) return c;
        var key = SolanaPda.FindProgramAddress(new[] { Encoding.ASCII.GetBytes("bonding-curve"), Base58.Decode(mint) },
                                               Base58.Decode(CaVerifier.PumpProgram), out _);
        return _curves[mint] = Base58.Encode(key);
    }

    public async Task<Dictionary<string, (double McapSol, bool Complete, bool Mayhem, long Slot)>> FetchAsync(IReadOnlyList<string> mints, CancellationToken ct)
    {
        var result = new Dictionary<string, (double, bool, bool, long)>();
        foreach (var chunk in mints.Chunk(100))
        {
            var req = new
            {
                jsonrpc = "2.0", id = 1, method = "getMultipleAccounts",
                @params = new object[] { chunk.Select(CurveOf).ToArray(), new { encoding = "base64", commitment = "confirmed" } }
            };
            using var resp = await _http.PostAsJsonAsync(_url, req, ct);
            if (!resp.IsSuccessStatusCode) throw new InvalidOperationException($"RPC response {(int)resp.StatusCode}");
            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
            if (!doc.RootElement.TryGetProperty("result", out var r)) throw new InvalidOperationException("RPC error: " + doc.RootElement);
            long slot = r.TryGetProperty("context", out var cx) && cx.TryGetProperty("slot", out var sl) ? sl.GetInt64() : 0;
            int i = 0;
            foreach (var acc in r.GetProperty("value").EnumerateArray())
            {
                string mint = chunk[i++];
                if (acc.ValueKind != JsonValueKind.Object) continue;              // 아직 계정이 안 보임
                if (Decode(Convert.FromBase64String(acc.GetProperty("data")[0].GetString() ?? "")) is { } q) result[mint] = (q.McapSol, q.Complete, q.Mayhem, slot);
            }
        }
        return result;
    }

    /// <summary>토큰을 1개 이상 가진 지갑 수 (본딩커브 계정은 제외)</summary>
    public async Task<int> CountHoldersAsync(string mint, CancellationToken ct)
    {
        byte[] curve = Base58.Decode(CurveOf(mint));
        // 새 토큰은 Token-2022, 예전 토큰은 기존 토큰 프로그램
        foreach (var program in new[] { "TokenzQdBNbLqP5VEhdkAS6EPFLC1PHnBqCXEpPxuEb", "TokenkegQfeZyiNwAJbNbGKPFXCWuBvf9Ss623VQ5DA" })
        {
            var req = new
            {
                jsonrpc = "2.0", id = 1, method = "getProgramAccounts",
                @params = new object[] { program, new {
                    encoding = "base64", commitment = "confirmed",
                    filters = new[] { new { memcmp = new { offset = 0, bytes = mint } } },
                    dataSlice = new { offset = 32, length = 40 } } }     // 소유자(32) + 수량(8)
            };
            using var resp = await _http.PostAsJsonAsync(_url, req, ct);
            if (!resp.IsSuccessStatusCode) throw new InvalidOperationException($"RPC response {(int)resp.StatusCode}");
            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
            if (!doc.RootElement.TryGetProperty("result", out var r)) throw new InvalidOperationException("RPC error: " + doc.RootElement);
            if (r.GetArrayLength() == 0) continue;

            var owners = new HashSet<string>();
            foreach (var item in r.EnumerateArray())
            {
                var d = Convert.FromBase64String(item.GetProperty("account").GetProperty("data")[0].GetString() ?? "");
                if (d.Length >= 40 && BitConverter.ToUInt64(d, 32) > 0 && !d.AsSpan(0, 32).SequenceEqual(curve))
                    owners.Add(Convert.ToBase64String(d, 0, 32));
            }
            return owners.Count;
        }
        throw new InvalidOperationException("Token account not found");
    }

    private async Task<JsonElement> RpcAsync(string method, object[] args, CancellationToken ct)
    {
        using var resp = await _http.PostAsJsonAsync(_url, new { jsonrpc = "2.0", id = 1, method, @params = args }, ct);
        if (!resp.IsSuccessStatusCode) throw new InvalidOperationException($"RPC response {(int)resp.StatusCode}");
        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
        if (!doc.RootElement.TryGetProperty("result", out var r)) throw new InvalidOperationException("RPC error: " + doc.RootElement);
        return r.GetProperty("value").Clone();
    }

    /// <summary>본딩커브를 뺀 상위 10개 토큰 계정이 총공급(10억 개)에서 차지하는 비율(%)</summary>
    public async Task<double> TopHolderPctAsync(string mint, CancellationToken ct)
    {
        var top = (await RpcAsync("getTokenLargestAccounts", new object[] { mint, new { commitment = "confirmed" } }, ct)).EnumerateArray()
            .Select(a => (Address: a.GetProperty("address").GetString()!, Raw: ulong.Parse(a.GetProperty("amount").GetString()!))).ToList();
        if (top.Count == 0) throw new InvalidOperationException("No holder accounts found");
        var infos = (await RpcAsync("getMultipleAccounts", new object[] { top.Select(x => x.Address).ToArray(), new { encoding = "base64", commitment = "confirmed" } }, ct)).EnumerateArray().ToList();
        byte[] curve = Base58.Decode(CurveOf(mint));
        var others = new List<ulong>();
        for (int i = 0; i < top.Count; i++)
        {
            if (infos[i].ValueKind != JsonValueKind.Object) continue;
            var d = Convert.FromBase64String(infos[i].GetProperty("data")[0].GetString() ?? "");
            if (d.Length >= 64 && !d.AsSpan(32, 32).SequenceEqual(curve)) others.Add(top[i].Raw);
        }
        return others.OrderByDescending(x => x).Take(10).Sum(x => (double)x) / 1e15 * 100;   // 10억 개 × 소수 6자리
    }

    public async Task<double> OwnerBalanceAsync(string owner, string mint, CancellationToken ct)
    {
        var list = await RpcAsync("getTokenAccountsByOwner", new object[] { owner, new { mint }, new { encoding = "jsonParsed", commitment = "confirmed" } }, ct);
        return list.EnumerateArray().Sum(a => double.Parse(a.GetProperty("account").GetProperty("data").GetProperty("parsed").GetProperty("info")
            .GetProperty("tokenAmount").GetProperty("uiAmountString").GetString()!, System.Globalization.CultureInfo.InvariantCulture));
    }

    /// <summary>레이아웃: 8 식별자, 가상토큰(8), 가상SOL(16), ..., 총공급(40), 졸업(48), ..., 기준통화(83~114)</summary>
    internal static (double McapSol, bool Complete, bool Mayhem)? Decode(byte[] raw)
    {
        if (raw.Length < 49) return null;
        // SOL 이 아닌 통화(USDC 등)로 거래되는 커브는 단위가 달라서 제외
        if (raw.Length >= 115 && raw.AsSpan(83, 32).IndexOfAnyExcept((byte)0) >= 0 && Base58.Encode(raw[83..115]) != WrappedSol) return null;
        bool mayhem = raw.Length > 81 && raw[81] != 0;        // 생성자(49~80) 다음 바이트가 메이햄 표시
        if (raw[48] != 0) return (0, true, mayhem);
        ulong vTok = BitConverter.ToUInt64(raw, 8), vSol = BitConverter.ToUInt64(raw, 16), total = BitConverter.ToUInt64(raw, 40);
        if (vTok == 0) return null;
        return (vSol / 1e9 * total / vTok, false, mayhem);
    }

    public void Dispose() => _http.Dispose();
}
