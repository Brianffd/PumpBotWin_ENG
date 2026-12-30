using System.Numerics;
using System.Text;
using System.Text.Json;

namespace PumpBot;

/// <summary>졸업한 pump.fun 코인의 PumpSwap 풀 잔고를 RPC 로 읽어 시총(SOL)을 계산</summary>
public sealed partial class CurvePriceReader
{
    private const string PumpSwapProgram = "pAMMBay6oceH9fJKBRHGP5D4bD4sWpmSwMn52FMfXEA";
    private const string Wsol = "So11111111111111111111111111111111111111112";

    /// <summary>pump.fun 졸업 때 만들어지는 대표 풀 주소</summary>
    internal static string PoolOf(string mint)
    {
        byte[] baseMint = Base58.Decode(mint);
        var authority = SolanaPda.FindProgramAddress(new[] { Encoding.ASCII.GetBytes("pool-authority"), baseMint },
                                                     Base58.Decode(CaVerifier.PumpProgram), out _);
        var pool = SolanaPda.FindProgramAddress(new[] { Encoding.ASCII.GetBytes("pool"), new byte[2], authority, baseMint, Base58.Decode(Wsol) },
                                                Base58.Decode(PumpSwapProgram), out _);
        return Base58.Encode(pool);
    }

    private async Task<List<byte[]?>> AccountsAsync(string[] addresses, CancellationToken ct)
    {
        var list = await RpcAsync("getMultipleAccounts", new object[] { addresses, new { encoding = "base64", commitment = "confirmed" } }, ct);
        return list.EnumerateArray().Select(a => a.ValueKind == JsonValueKind.Object
            ? Convert.FromBase64String(a.GetProperty("data")[0].GetString() ?? "") : null).ToList();
    }

    public async Task<Dictionary<string, double>> FetchPoolAsync(IReadOnlyList<string> mints, CancellationToken ct)
    {
        var result = new Dictionary<string, double>();
        foreach (var chunk in mints.Chunk(50))
        {
            var pools = await AccountsAsync(chunk.Select(PoolOf).ToArray(), ct);
            var found = new List<(string Mint, byte[] Pool)>();
            for (int i = 0; i < chunk.Length; i++)
                if (pools[i] is { Length: >= 203 } d && Base58.Encode(d[43..75]) == chunk[i]) found.Add((chunk[i], d));
            if (found.Count == 0) continue;

            // 풀마다 토큰 금고(139)와 SOL 금고(171)를 한 번에 조회
            var vaults = await AccountsAsync(found.SelectMany(f => new[] { Base58.Encode(f.Pool[139..171]), Base58.Encode(f.Pool[171..203]) }).ToArray(), ct);
            for (int i = 0; i < found.Count; i++)
                if (vaults[i * 2] is { Length: >= 72 } b && vaults[i * 2 + 1] is { Length: >= 72 } q
                    && PoolMcap(found[i].Pool, BitConverter.ToUInt64(b, 64), BitConverter.ToUInt64(q, 64)) is { } mc)
                    result[found[i].Mint] = mc;
        }
        return result;
    }

    /// <summary>가격 = (SOL 금고 + 가상 준비금) / 토큰 금고. 발행량 10억 개, 소수 6자리 기준</summary>
    internal static double? PoolMcap(byte[] pool, ulong baseRaw, ulong quoteRaw)
    {
        // virtual_quote_reserves (i128, 245~260). 짧은 옛 풀은 0, 음수일 수 있음
        var extra = pool.Length >= 261 ? new BigInteger(pool.AsSpan(245, 16), isUnsigned: false, isBigEndian: false) : BigInteger.Zero;
        double quote = (double)(quoteRaw + extra);
        return baseRaw > 0 && quote > 0 ? quote * 1e6 / baseRaw : null;
    }
}
