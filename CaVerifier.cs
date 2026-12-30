using System.Globalization;
using System.Net.Http.Json;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace PumpBot;

// ════════════════════════════════════════════════════════════════════
//  CA(Contract Address = 토큰 민트 주소) 검증
//
//  ● 하는 일: 주소 하나를 받아서 솔라나 RPC 로 온체인 데이터를 읽고,
//            흔한 위험 신호(추가 발행 / 동결 / 특이 확장 / 보유 집중 등)를 점검해 표로 돌려줍니다.
//  ● 안 하는 일: 개인키가 필요 없고, 어떤 거래도 보내지 않습니다 (읽기 전용 조회만 함).
//  ● 한계: "통과" 는 안전 보장이 아닙니다. 온체인에 드러나는 항목만 봅니다.
//          (예: 개발자가 여러 지갑으로 물량을 쪼개 둔 경우, 팀의 의도, 외부 사기 등은 못 잡음)
// ════════════════════════════════════════════════════════════════════

public enum CaLevel { Ok = 0, Info = 1, Warn = 2, Bad = 3 }

/// <summary>검증 항목 한 줄</summary>
public sealed record CaCheck(string Name, string Value, CaLevel Level, string Note);

/// <summary>검증 결과 전체</summary>
public sealed class CaReport
{
    public string Mint { get; }
    public DateTime CheckedAt { get; } = DateTime.Now;
    public List<CaCheck> Checks { get; } = new();

    public CaReport(string mint) => Mint = mint;

    public void Add(string name, string value, CaLevel level, string note = "") =>
        Checks.Add(new CaCheck(name, value, level, note));

    /// <summary>가장 나쁜 항목 기준 (Info 는 판정에 영향 없음)</summary>
    public CaLevel Overall
    {
        get
        {
            bool warn = false;
            foreach (var c in Checks)
            {
                if (c.Level == CaLevel.Bad) return CaLevel.Bad;
                if (c.Level == CaLevel.Warn) warn = true;
            }
            return warn ? CaLevel.Warn : CaLevel.Ok;
        }
    }

    public string Verdict => Overall switch
    {
        CaLevel.Bad => "✖ Risk factors found",
        CaLevel.Warn => "⚠ Some items need caution",
        _ => "✔ No risk signs in the items checked (safety is not guaranteed)"
    };
}

public sealed class CaVerifier : IDisposable
{
    public const string PumpProgram = "6EF8rrecthR5Dkzon8Nwu78hRvfCKubJ14M5uBEwF6P";
    public const string TokenProgram = "TokenkegQfeZyiNwAJbNbGKPFXCWuBvf9Ss623VQ5DA";
    public const string Token2022Program = "TokenzQdBNbLqP5VEhdkAS6EPFLC1PHnBqCXEpPxuEb";

    // ── 판정 기준 (여기 숫자를 고치면 기준이 바뀝니다) ──
    private const double TopHolderWarnPct = 20, TopHolderBadPct = 35;   // 최대 보유 지갑 1개
    private const double Top10WarnPct = 50, Top10BadPct = 70;           // 상위 10개 지갑 합계
    private const double DevWarnPct = 10, DevBadPct = 30;               // 개발자 보유
    private const double InitialRealTokens = 793_100_000;               // 본딩커브 초기 판매 물량(추정값, 진행률 계산용)

    /// <summary>RPC 호출 함수. (메서드, 인자들) → result 요소. 테스트 때 가짜로 바꿔 끼울 수 있음</summary>
    public delegate Task<JsonElement> RpcCall(string method, object[] args, CancellationToken ct);

    private readonly RpcCall _rpc;
    private readonly HttpClient? _http;
    private readonly string _rpcUrl = "";

    public CaVerifier(RpcCall rpc) => _rpc = rpc;

    private CaVerifier(string rpcUrl)
    {
        _rpcUrl = rpcUrl;
        _http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        _rpc = HttpRpcAsync;
    }

    /// <summary>화면에서 쓰는 생성 함수. RPC 주소가 비어 있으면 공용 RPC 를 씁니다.</summary>
    public static CaVerifier Create(string? rpcUrl)
    {
        if (string.IsNullOrWhiteSpace(rpcUrl)) rpcUrl = "https://api.mainnet-beta.solana.com";
        rpcUrl = rpcUrl.Trim();
        if (!Uri.TryCreate(rpcUrl, UriKind.Absolute, out var u) || (u.Scheme != Uri.UriSchemeHttp && u.Scheme != Uri.UriSchemeHttps))
            throw new ArgumentException("Invalid RPC URL (must start with http:// or https://).");
        return new CaVerifier(rpcUrl);
    }

    public void Dispose() => _http?.Dispose();

    // ═════════════════════ 주소 입력 처리 ═════════════════════
    private static readonly Regex AddrRx = new(@"[1-9A-HJ-NP-Za-km-z]{32,44}", RegexOptions.Compiled);

    /// <summary>주소 그대로, 또는 pump.fun / solscan 같은 링크가 들어와도 그 안의 주소를 뽑아냅니다.</summary>
    public static bool TryParseAddress(string? input, out string mint)
    {
        mint = "";
        if (string.IsNullOrWhiteSpace(input)) return false;
        foreach (Match m in AddrRx.Matches(input.Trim()))
        {
            try
            {
                if (Base58.Decode(m.Value).Length == 32) { mint = m.Value; return true; }
            }
            catch (FormatException) { }
        }
        return false;
    }

    // ═════════════════════ 검증 본체 ═════════════════════
    public async Task<CaReport> VerifyAsync(string input, CancellationToken ct = default)
    {
        if (!TryParseAddress(input, out var mint))
        {
            var bad = new CaReport(input?.Trim() ?? "");
            bad.Add("Address format", "Invalid", CaLevel.Bad, "Not a Solana address (base58, 32 bytes). One wrong character means a different address.");
            return bad;
        }

        var rep = new CaReport(mint);
        rep.Add("Address format", "Valid", CaLevel.Ok, "Valid Solana address format (32 bytes).");

        bool pumpSuffix = mint.EndsWith("pump", StringComparison.Ordinal);
        rep.Add("pump.fun address format", pumpSuffix ? "Ends with …pump" : "No", CaLevel.Info,
            pumpSuffix ? "Typical address format of tokens created on pump.fun."
                       : "May not be a pump.fun token, or an old one.");

        // 본딩커브 PDA 주소 계산 (RPC 없이 계산만 함)
        byte[] mintBytes = Base58.Decode(mint);
        byte[] curveBytes = SolanaPda.FindProgramAddress(
            new[] { Encoding.ASCII.GetBytes("bonding-curve"), mintBytes }, Base58.Decode(PumpProgram), out _);
        string curve = Base58.Encode(curveBytes);

        // 1) 민트 계정 + 본딩커브 계정을 동시에 조회
        JsonElement mintAcc, curveAcc = default;
        bool curveFetched = true;
        var curveTask = GetAccountAsync(curve, "base64", ct);
        try { mintAcc = await GetAccountAsync(mint, "jsonParsed", ct); }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            rep.Add("On-chain lookup", "Failed", CaLevel.Warn, "No response from RPC: " + ex.Message + " — check the RPC URL on the Settings tab.");
            return rep;
        }
        try { curveAcc = await curveTask; }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            curveFetched = false;
            rep.Add("Bonding curve lookup", "Failed", CaLevel.Info, ex.Message);
        }

        // 2) 민트 계정 검사
        if (!CheckMint(rep, mintAcc, pumpSuffix, out ulong supplyRaw, out int decimals)) return rep;

        // 3) pump.fun 본딩커브 검사
        bool curveExists = false, graduated = false;
        string creator = "";
        if (curveFetched) CheckCurve(rep, curveAcc, pumpSuffix, supplyRaw, decimals, out curveExists, out graduated, out creator);

        // 4) 상위 보유자 집중도
        try { await CheckHoldersAsync(rep, mint, curve, creator, supplyRaw, capAtWarn: !curveExists || graduated, ct); }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            rep.Add("Holder distribution", "Lookup failed", CaLevel.Info, "Public RPCs often block this lookup. (" + ex.Message + ")");
        }

        return rep;
    }

    // ───────── 계정 조회 ─────────
    private async Task<JsonElement> GetAccountAsync(string address, string encoding, CancellationToken ct)
    {
        var res = await _rpc("getAccountInfo", new object[] { address, new { encoding, commitment = "confirmed" } }, ct);
        return res.TryGetProperty("value", out var v) ? v : default;
    }

    // ───────── 민트 계정 ─────────
    private static bool CheckMint(CaReport rep, JsonElement acc, bool pumpSuffix, out ulong supplyRaw, out int decimals)
    {
        supplyRaw = 0; decimals = 0;
        if (acc.ValueKind != JsonValueKind.Object)
        {
            rep.Add("Token account", "Does not exist", CaLevel.Bad, "No on-chain account at this address. It is wrong or not created yet.");
            return false;
        }

        string owner = Str(acc, "owner") ?? "";
        bool is2022 = owner == Token2022Program;
        if (owner == TokenProgram) rep.Add("Token program", "SPL Token", CaLevel.Ok, "Owned by the standard token program.");
        else if (is2022) rep.Add("Token program", "Token-2022", CaLevel.Warn, "Newer program that allows extensions. Check the extension items below.");
        else
        {
            rep.Add("Token program", Bot.Short(owner), CaLevel.Bad, "Not a token mint account (owner is not a token program).");
            return false;
        }

        if (!acc.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object ||
            !data.TryGetProperty("parsed", out var parsed) || Str(parsed, "type") != "mint" ||
            !parsed.TryGetProperty("info", out var info))
        {
            rep.Add("Mint info", "Unreadable", CaLevel.Bad, "Data is not a token mint.");
            return false;
        }

        // 추가 발행 권한
        string? mintAuth = Str(info, "mintAuthority");
        if (mintAuth == null) rep.Add("Mint authority", "Revoked", CaLevel.Ok, "No mint authority, so no more supply can be created.");
        else rep.Add("Mint authority", mintAuth, CaLevel.Bad, "This wallet can mint more tokens at will.");

        // 동결 권한
        string? freezeAuth = Str(info, "freezeAuthority");
        if (freezeAuth == null) rep.Add("Freeze authority", "Revoked", CaLevel.Ok, "Holder accounts cannot be frozen.");
        else rep.Add("Freeze authority", freezeAuth, CaLevel.Bad, "This wallet can freeze holder accounts so they cannot sell.");

        // 공급량 / 소수점
        decimals = info.TryGetProperty("decimals", out var d) && d.ValueKind == JsonValueKind.Number ? d.GetInt32() : 0;
        ulong.TryParse(Str(info, "supply"), NumberStyles.None, CultureInfo.InvariantCulture, out supplyRaw);
        double supplyUi = supplyRaw / Math.Pow(10, decimals);
        bool pumpShape = decimals == 6 && Math.Abs(supplyUi - 1_000_000_000) < 1;
        if (pumpSuffix && !pumpShape)
            rep.Add("Supply", $"{supplyUi:N0}  (decimals {decimals})", CaLevel.Warn, "pump.fun tokens usually have 1 billion supply and 6 decimals. This differs.");
        else
            rep.Add("Supply", $"{supplyUi:N0}  (decimals {decimals})", CaLevel.Info, pumpShape ? "Standard pump.fun values (1 billion · 6 decimals)." : "");

        if (is2022 && info.TryGetProperty("extensions", out var exts) && exts.ValueKind == JsonValueKind.Array)
            foreach (var e in exts.EnumerateArray()) CheckExtension(rep, e);

        return true;
    }

    private static void CheckExtension(CaReport rep, JsonElement e)
    {
        string name = Str(e, "extension") ?? "?";
        e.TryGetProperty("state", out var st);
        switch (name)
        {
            case "transferFeeConfig":
            {
                int bps = ReadFeeBps(st);
                rep.Add("Extension: transfer fee", bps >= 0 ? $"{bps / 100.0:0.##}%" : "Present",
                    bps >= 500 ? CaLevel.Bad : CaLevel.Warn, "A fee is taken on every transfer. Selling may cost more.");
                break;
            }
            case "permanentDelegate":
                rep.Add("Extension: permanent delegate", Str(st, "delegate") ?? "Present", CaLevel.Bad, "A set wallet can move or burn any holder's tokens.");
                break;
            case "nonTransferable":
                rep.Add("Extension: non-transferable", "Present", CaLevel.Bad, "Tokens cannot be moved to another wallet (effectively unsellable).");
                break;
            case "transferHook":
                rep.Add("Extension: transfer hook", Str(st, "programId") ?? "Present", CaLevel.Warn, "A separate program runs on each transfer and may block selling.");
                break;
            case "defaultAccountState":
            {
                bool frozen = Str(st, "accountState") == "frozen";
                rep.Add("Extension: default account state", Str(st, "accountState") ?? "?", frozen ? CaLevel.Bad : CaLevel.Info,
                    frozen ? "New holder accounts are created frozen." : "");
                break;
            }
            case "mintCloseAuthority":
                rep.Add("Extension: mint close authority", Str(st, "closeAuthority") ?? "Present", CaLevel.Warn, "A set wallet can close the mint (when supply is 0).");
                break;
            case "pausableConfig":
                rep.Add("Extension: pausable", Str(st, "authority") ?? "Present", CaLevel.Warn, "A set wallet can pause token transfers.");
                break;
            default:
                rep.Add("Extension: " + name, "Present", CaLevel.Info, "");
                break;
        }
    }

    private static int ReadFeeBps(JsonElement st)
    {
        foreach (var key in new[] { "newerTransferFee", "olderTransferFee" })
            if (st.ValueKind == JsonValueKind.Object && st.TryGetProperty(key, out var f) &&
                f.ValueKind == JsonValueKind.Object && f.TryGetProperty("transferFeeBasisPoints", out var b) &&
                b.ValueKind == JsonValueKind.Number)
                return b.GetInt32();
        return -1;
    }

    // ───────── pump.fun 본딩커브 ─────────
    private static void CheckCurve(CaReport rep, JsonElement acc, bool pumpSuffix, ulong supplyRaw, int decimals,
                                   out bool exists, out bool graduated, out string creator)
    {
        exists = false; graduated = false; creator = "";
        if (acc.ValueKind != JsonValueKind.Object)
        {
            if (pumpSuffix) rep.Add("pump.fun bonding curve", "None", CaLevel.Warn, "pump.fun-style address but no bonding curve account. It may be fake.");
            else rep.Add("pump.fun bonding curve", "No", CaLevel.Info, "Not a token issued on pump.fun.");
            return;
        }

        if (Str(acc, "owner") != PumpProgram)
        {
            rep.Add("pump.fun bonding curve", "Owner mismatch", CaLevel.Bad, "The curve account is not owned by the official pump.fun program.");
            return;
        }

        byte[]? raw = null;
        if (acc.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Array && data.GetArrayLength() > 0)
            try { raw = Convert.FromBase64String(data[0].GetString() ?? ""); } catch (FormatException) { }
        if (raw == null || raw.Length < 49)
        {
            rep.Add("pump.fun bonding curve", "Unreadable", CaLevel.Info, "Unexpected account data format (the program may have been updated).");
            return;
        }

        // 레이아웃: [8 식별자][u64 가상토큰][u64 가상SOL][u64 실토큰][u64 실SOL][u64 총공급][u8 졸업여부][32 생성자(신형)]
        exists = true;
        ulong vTok = BitConverter.ToUInt64(raw, 8), vSol = BitConverter.ToUInt64(raw, 16);
        ulong rTok = BitConverter.ToUInt64(raw, 24), rSol = BitConverter.ToUInt64(raw, 32);
        ulong total = BitConverter.ToUInt64(raw, 40);
        graduated = raw[48] != 0;
        if (raw.Length >= 81) creator = Base58.Encode(raw[49..81]);

        rep.Add("pump.fun bonding curve", "Official program owner", CaLevel.Ok, "The account is owned by the official pump.fun program.");

        if (graduated)
            rep.Add("Curve state", "Graduated", CaLevel.Info, "Graduated to an external liquidity pool. Price follows the pool.");
        else
        {
            double progress = Math.Clamp((1 - rTok / 1e6 / InitialRealTokens) * 100, 0, 100);
            rep.Add("Curve state", $"In progress (about {progress:0.#}%)", CaLevel.Info, $"SOL in curve: {rSol / 1e9:0.###} SOL  (progress is an estimate)");
            if (vTok > 0 && total > 0)
            {
                double mcap = vSol / 1e9 * total / vTok;     // SOL 단위 시가총액(추정)
                rep.Add("Mcap now (estimate)", $"{mcap:0.0} SOL", CaLevel.Info, "Calculated from curve reserves.");
            }
        }

        if (creator.Length > 0)
            rep.Add("Developer (creator) wallet", creator, CaLevel.Info, "Used for 'Developer holding' below.");
    }

    // ───────── 상위 보유자 ─────────
    private async Task CheckHoldersAsync(CaReport rep, string mint, string curve, string creator, ulong supplyRaw, bool capAtWarn, CancellationToken ct)
    {
        if (supplyRaw == 0) return;

        var largest = await _rpc("getTokenLargestAccounts", new object[] { mint, new { commitment = "confirmed" } }, ct);
        if (!largest.TryGetProperty("value", out var arr) || arr.ValueKind != JsonValueKind.Array || arr.GetArrayLength() == 0)
        {
            rep.Add("Holder distribution", "No data", CaLevel.Info, "No holder accounts yet, or lookup unavailable.");
            return;
        }

        var addrs = new List<string>();
        var amounts = new List<ulong>();
        foreach (var it in arr.EnumerateArray())
        {
            string? a = Str(it, "address");
            if (a == null || !ulong.TryParse(Str(it, "amount"), NumberStyles.None, CultureInfo.InvariantCulture, out var amt)) continue;
            addrs.Add(a); amounts.Add(amt);
        }
        if (addrs.Count == 0) return;

        // 토큰 계정 → 실제 주인(지갑) 으로 변환
        var res = await _rpc("getMultipleAccounts", new object[] { addrs, new { encoding = "jsonParsed", commitment = "confirmed" } }, ct);
        var byOwner = new Dictionary<string, ulong>();
        ulong curveHeld = 0;
        if (res.TryGetProperty("value", out var vals) && vals.ValueKind == JsonValueKind.Array)
        {
            int i = 0;
            foreach (var v in vals.EnumerateArray())
            {
                if (i >= addrs.Count) break;
                string owner = addrs[i];                                  // 주인을 못 읽으면 토큰 계정 주소로 대신 표시
                if (v.ValueKind == JsonValueKind.Object && v.TryGetProperty("data", out var d) && d.ValueKind == JsonValueKind.Object &&
                    d.TryGetProperty("parsed", out var p) && p.TryGetProperty("info", out var inf) && Str(inf, "owner") is { } o)
                    owner = o;
                if (owner == curve) curveHeld += amounts[i];
                else byOwner[owner] = byOwner.GetValueOrDefault(owner) + amounts[i];
                i++;
            }
        }

        var sorted = byOwner.OrderByDescending(kv => kv.Value).ToList();
        if (sorted.Count == 0) return;

        double Pct(ulong x) => x * 100.0 / supplyRaw;
        CaLevel Rate(double pct, double warn, double bad) =>
            pct >= bad ? (capAtWarn ? CaLevel.Warn : CaLevel.Bad) : pct >= warn ? CaLevel.Warn : CaLevel.Ok;

        string capNote = capAtWarn ? " (graduated/pool tokens may include pool accounts, so only up to 'caution' is shown)" : "";
        if (curveHeld > 0)
            rep.Add("Held by bonding curve", $"{Pct(curveHeld):0.0}%", CaLevel.Info, "Unsold supply still in the curve (excluded below).");

        var top = sorted[0];
        double top1 = Pct(top.Value);
        rep.Add("Largest holder", $"{top1:0.0}%  ({Bot.Short(top.Key)})", Rate(top1, TopHolderWarnPct, TopHolderBadPct),
            "If one wallet holds a lot, its selling can crash the price." + capNote);

        ulong top10Amt = 0;
        foreach (var kv in sorted.Take(10)) top10Amt += kv.Value;
        double top10 = Pct(top10Amt);
        rep.Add("Top 10 wallets total", $"{top10:0.0}%", Rate(top10, Top10WarnPct, Top10BadPct), "How concentrated supply is in top wallets." + capNote);

        if (creator.Length > 0)
        {
            byOwner.TryGetValue(creator, out var devAmt);
            double dev = Pct(devAmt);
            rep.Add("Developer holding", devAmt == 0 ? "Outside top 20 / none" : $"{dev:0.0}%",
                devAmt == 0 ? CaLevel.Ok : Rate(dev, DevWarnPct, DevBadPct),
                "A developer with a large holding can dump at any time. (Split wallets cannot be detected.)" + (devAmt == 0 ? "" : capNote));
        }
    }

    // ═════════════════════ 유틸 ═════════════════════
    /// <summary>문자열 속성 읽기. 없거나 null 이면 null</summary>
    private static string? Str(JsonElement e, string key) =>
        e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    private async Task<JsonElement> HttpRpcAsync(string method, object[] args, CancellationToken ct)
    {
        var req = new { jsonrpc = "2.0", id = 1, method, @params = args };
        using var resp = await _http!.PostAsJsonAsync(_rpcUrl, req, ct);
        string body = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode) throw new InvalidOperationException($"RPC response {(int)resp.StatusCode}");
        using var doc = JsonDocument.Parse(body);
        if (doc.RootElement.TryGetProperty("error", out var err))
            throw new InvalidOperationException(err.TryGetProperty("message", out var m) ? m.GetString() ?? "RPC error" : "RPC error");
        return doc.RootElement.GetProperty("result").Clone();   // doc 가 닫혀도 쓸 수 있게 복사
    }
}

/// <summary>솔라나 PDA(프로그램 파생 주소) 계산 — 외부 라이브러리 없이 BCL 만 사용</summary>
internal static class SolanaPda
{
    private static readonly BigInteger P = BigInteger.Pow(2, 255) - 19;
    private static readonly BigInteger D = Mod(-121665 * BigInteger.ModPow(121666, P - 2, P));

    private static BigInteger Mod(BigInteger a) { var r = a % P; return r < 0 ? r + P : r; }

    /// <summary>32바이트가 ed25519 곡선 위의 점인지 (PDA 는 곡선 위에 있으면 안 됨)</summary>
    public static bool IsOnCurve(byte[] key)
    {
        if (key.Length != 32) return false;
        var b = (byte[])key.Clone();
        bool signBit = (b[31] & 0x80) != 0;
        b[31] &= 0x7F;
        var y = Mod(new BigInteger(b, isUnsigned: true, isBigEndian: false));
        var y2 = y * y % P;
        var u = Mod(y2 - 1);
        var v = Mod(D * y2 + 1);
        var x2 = u * BigInteger.ModPow(v, P - 2, P) % P;       // x² = u / v
        if (x2.IsZero) return !signBit;
        return BigInteger.ModPow(x2, (P - 1) / 2, P).IsOne;    // 제곱근이 있으면(제곱수) 곡선 위의 점
    }

    public static byte[] FindProgramAddress(byte[][] seeds, byte[] programId, out byte bump)
    {
        for (int b = 255; b >= 0; b--)
        {
            using var ms = new MemoryStream();
            foreach (var s in seeds) ms.Write(s);
            ms.WriteByte((byte)b);
            ms.Write(programId);
            ms.Write(Encoding.ASCII.GetBytes("ProgramDerivedAddress"));
            byte[] hash = SHA256.HashData(ms.ToArray());
            if (!IsOnCurve(hash)) { bump = (byte)b; return hash; }
        }
        throw new InvalidOperationException("PDA not found.");
    }
}
