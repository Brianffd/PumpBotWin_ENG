using System.Net.Http.Json;
using System.Text.Json;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;

namespace PumpBot;

/// <summary>
/// [실거래] PumpPortal 의 trade-local API 로 거래 트랜잭션을 받아서,
/// 내 컴퓨터에서 직접 서명하고 내 RPC 로 전송합니다. (개인키가 PC 밖으로 나가지 않음)
/// ※ 이 클래스는 실제 돈이 오가는 부분입니다. 반드시 '봇 전용 지갑'에 잃어도 되는 소액만 넣고 시험하세요.
/// </summary>
public sealed class LiveTrader : IDisposable
{
    private const string TradeUrl = "https://pumpportal.fun/api/trade-local";
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(20) };
    private readonly BotConfig _cfg;
    private readonly byte[] _seed;                 // 개인키 앞 32바이트(서명용 시드)
    private readonly string _rpc;
    public string PublicKey { get; }

    private LiveTrader(string base58Key, string rpc, BotConfig cfg)
    {
        _cfg = cfg; _rpc = rpc;
        byte[] raw = Base58.Decode(base58Key);
        if (raw.Length != 64) throw new InvalidOperationException("Invalid private key (needs a 64-byte base58 key).");
        _seed = raw[..32];
        byte[] pub = raw[32..];
        // 개인키와 공개키가 짝이 맞는지 검증
        byte[] derived = new Ed25519PrivateKeyParameters(_seed, 0).GeneratePublicKey().GetEncoded();
        if (!derived.SequenceEqual(pub)) throw new InvalidOperationException("Private and public key do not match.");
        PublicKey = Base58.Encode(pub);
    }

    /// <summary>화면에서 입력한 개인키/RPC 로 생성 (개인키는 파일에 저장하지 않음)</summary>
    public static LiveTrader Create(string base58Key, string rpc, BotConfig cfg)
    {
        if (string.IsNullOrWhiteSpace(rpc)) rpc = "https://api.mainnet-beta.solana.com";
        return new LiveTrader(base58Key.Trim(), rpc.Trim(), cfg);
    }

    /// <summary>환경변수 PUMPBOT_PRIVATE_KEY(봇 전용 지갑의 base58 개인키), SOLANA_RPC_URL(선택) 에서 읽음</summary>
    public static LiveTrader FromEnvironment(BotConfig cfg)
    {
        string? key = Environment.GetEnvironmentVariable("PUMPBOT_PRIVATE_KEY");
        if (string.IsNullOrWhiteSpace(key))
            throw new InvalidOperationException("Environment variable PUMPBOT_PRIVATE_KEY is required (bot wallet key, base58).");
        string rpc = Environment.GetEnvironmentVariable("SOLANA_RPC_URL") ?? "https://api.mainnet-beta.solana.com";
        return new LiveTrader(key.Trim(), rpc, cfg);
    }

    /// <summary>
    /// 매수/매도 주문. action = "buy" | "sell",
    /// 매수: amount = SOL 금액, inSol = true / 매도: amount = "100%" 같은 문자열, inSol = false
    /// 반환값 = 트랜잭션 서명(txid)
    /// </summary>
    public async Task<string> TradeAsync(string action, string mint, object amount, bool inSol, CancellationToken ct = default)
    {
        var body = new Dictionary<string, object>
        {
            ["publicKey"] = PublicKey,
            ["action"] = action,
            ["mint"] = mint,
            ["amount"] = amount,
            ["denominatedInSol"] = inSol ? "true" : "false",
            ["slippage"] = _cfg.SlippagePct,
            ["priorityFee"] = _cfg.PriorityFeeSol,
            ["pool"] = "auto"                                  // 졸업한 토큰도 사고팔 수 있게 거래 풀은 자동 선택
        };
        using var resp = await _http.PostAsJsonAsync(TradeUrl, body, ct);
        if (!resp.IsSuccessStatusCode)
            throw new InvalidOperationException($"trade-local {(int)resp.StatusCode}: {await resp.Content.ReadAsStringAsync(ct)}");
        byte[] tx = await resp.Content.ReadAsByteArrayAsync(ct);
        await VerifyAsync(tx, action, inSol && amount is double d ? d : 0, ct);     // 서명 전에 내용 확인
        return await SendRawAsync(Sign(tx), ct);
    }

    /// <summary>받아온 거래가 내 지갑 단독 서명인지, 모의 실행에서 예상보다 많은 SOL 이 나가지 않는지 확인</summary>
    private async Task VerifyAsync(byte[] tx, string action, double buySol, CancellationToken ct)
    {
        if (tx.Length < 140 || tx[0] != 1) throw new InvalidOperationException("[Rejected] Not a single-signer transaction of my wallet.");
        int i = 65;                                            // 메시지 시작
        if ((tx[i] & 0x80) != 0) i++;                          // 버전 표시
        i += 3;                                                // 헤더
        while ((tx[i++] & 0x80) != 0) { }                      // 계정 수
        if (Base58.Encode(tx[i..(i + 32)]) != PublicKey) throw new InvalidOperationException("[Rejected] The fee payer is not my wallet.");

        double? before = await SolBalanceAsync();
        JsonElement value;
        try
        {
            var req = new { jsonrpc = "2.0", id = 1, method = "simulateTransaction", @params = new object[] { Convert.ToBase64String(tx),
                new { encoding = "base64", sigVerify = false, replaceRecentBlockhash = true, commitment = "processed",
                      accounts = new { encoding = "base64", addresses = new[] { PublicKey } } } } };
            using var r = await _http.PostAsJsonAsync(_rpc, req, ct);
            using var doc = JsonDocument.Parse(await r.Content.ReadAsStringAsync(ct));
            value = doc.RootElement.GetProperty("result").GetProperty("value").Clone();
            if (before == null) throw new InvalidOperationException("Balance check failed");
        }
        catch (Exception ex)
        {
            if (action == "sell") return;                      // 검사를 못 해도 손절 매도는 막지 않음
            throw new InvalidOperationException("[Rejected] Could not verify by simulation: " + ex.Message);
        }
        if (value.TryGetProperty("err", out var err) && err.ValueKind != JsonValueKind.Null)
            throw new InvalidOperationException("[Rejected] Simulation failed: " + err.GetRawText());

        double spent = before!.Value - value.GetProperty("accounts")[0].GetProperty("lamports").GetInt64() / 1e9;
        double limit = (action == "buy" ? buySol * (1 + (double)_cfg.SlippagePct / 100) : 0) + (double)_cfg.PriorityFeeSol + 0.015;
        if (spent > limit) throw new InvalidOperationException($"[Rejected] Outgoing {spent:0.####} SOL exceeds the allowed {limit:0.####} SOL.");
    }

    /// <summary>직렬화된 트랜잭션: [서명 개수(1바이트)] [서명 × 64바이트] [메시지]. 첫 서명(수수료 지불자=내 지갑)을 채워 넣음</summary>
    private byte[] Sign(byte[] tx)
    {
        if (tx.Length < 66 || tx[0] == 0 || tx[0] >= 0x80) throw new InvalidOperationException("Unexpected transaction format.");
        int sigCount = tx[0];
        int msgOffset = 1 + sigCount * 64;
        byte[] msg = tx[msgOffset..];

        var signer = new Ed25519Signer();
        signer.Init(true, new Ed25519PrivateKeyParameters(_seed, 0));
        signer.BlockUpdate(msg, 0, msg.Length);
        byte[] sig = signer.GenerateSignature();

        byte[] signed = (byte[])tx.Clone();
        Array.Copy(sig, 0, signed, 1, 64);
        return signed;
    }

    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, string> _sent = new();   // 서명 → 다시 보낼 거래

    private async Task<string> SendRawAsync(byte[] signedTx, CancellationToken ct)
    {
        string raw = Convert.ToBase64String(signedTx);
        // 처음 보낼 때는 사전 검사를 켜서 잔액 부족·슬리피지 같은 거절 이유를 바로 받음
        var req = new
        {
            jsonrpc = "2.0", id = 1, method = "sendTransaction",
            @params = new object[] { raw, new { encoding = "base64", skipPreflight = false, preflightCommitment = "processed", maxRetries = 3 } }
        };
        using var r = await _http.PostAsJsonAsync(_rpc, req, ct);
        if (!r.IsSuccessStatusCode) throw new InvalidOperationException($"RPC rejected the send: HTTP {(int)r.StatusCode}");
        using var doc = JsonDocument.Parse(await r.Content.ReadAsStringAsync(ct));
        if (doc.RootElement.TryGetProperty("error", out var err)) throw new InvalidOperationException("RPC error: " + Explain(err));
        string sig = doc.RootElement.GetProperty("result").GetString()!;
        _sent[sig] = raw;
        return sig;
    }

    private static string Explain(JsonElement err)
    {
        string text = err.TryGetProperty("message", out var m) ? m.GetString() ?? "" : err.GetRawText();
        if (err.TryGetProperty("data", out var d) && d.ValueKind == JsonValueKind.Object &&
            d.TryGetProperty("logs", out var logs) && logs.ValueKind == JsonValueKind.Array)
            text += " | " + string.Join(" / ", logs.EnumerateArray().Select(x => x.GetString()).TakeLast(4));
        return text;
    }

    /// <summary>아직 확정 안 된 거래를 다시 전송. 같은 서명이라 두 번 체결되지 않음</summary>
    private async Task ResendAsync(string signature)
    {
        if (!_sent.TryGetValue(signature, out var raw)) return;
        var req = new { jsonrpc = "2.0", id = 1, method = "sendTransaction",
            @params = new object[] { raw, new { encoding = "base64", skipPreflight = true, maxRetries = 0 } } };
        using var r = await _http.PostAsJsonAsync(_rpc, req);
    }

    /// <summary>지갑의 SOL 잔액. 조회에 실패하면 null</summary>
    public async Task<double?> SolBalanceAsync()
    {
        try
        {
            var req = new { jsonrpc = "2.0", id = 1, method = "getBalance", @params = new object[] { PublicKey } };
            using var r = await _http.PostAsJsonAsync(_rpc, req);
            using var doc = JsonDocument.Parse(await r.Content.ReadAsStringAsync());
            return doc.RootElement.GetProperty("result").GetProperty("value").GetInt64() / 1e9;
        }
        catch { return null; }
    }

    /// <summary>트랜잭션이 확정(confirmed/finalized)될 때까지 확인. 실패하거나 시간 초과면 false</summary>
    public async Task<bool> WaitConfirmedAsync(string signature, int timeoutSec = 30, CancellationToken ct = default)
    {
        var until = DateTime.UtcNow.AddSeconds(timeoutSec);
        while (DateTime.UtcNow < until && !ct.IsCancellationRequested)
        {
            try
            {
                var req = new { jsonrpc = "2.0", id = 1, method = "getSignatureStatuses", @params = new object[] { new[] { signature } } };
                using var r = await _http.PostAsJsonAsync(_rpc, req, ct);
                using var doc = JsonDocument.Parse(await r.Content.ReadAsStringAsync(ct));
                var v = doc.RootElement.GetProperty("result").GetProperty("value")[0];
                if (v.ValueKind == JsonValueKind.Object)
                {
                    if (v.TryGetProperty("err", out var e) && e.ValueKind != JsonValueKind.Null) return false;       // 체인에서 실패
                    string? st = v.TryGetProperty("confirmationStatus", out var cs) ? cs.GetString() : null;
                    if (st == "confirmed" || st == "finalized") return true;
                }
            }
            catch (OperationCanceledException) { throw; }
            catch { /* 일시적인 RPC 오류는 재시도 */ }
            await Task.Delay(1000, ct);
        }
        return false;
    }

    /// <summary>Ok: true = 확정, false = 체인에서 실패, null = 시간 안에 확인 못 함 (체결됐을 수도 있음)</summary>
    public async Task<(bool? Ok, string Detail)> ConfirmAsync(string signature, int timeoutSec = 90)
    {
        var until = DateTime.UtcNow.AddSeconds(timeoutSec);
        string last = "Transaction not found on the network";
        while (DateTime.UtcNow < until)
        {
            try
            {
                var req = new { jsonrpc = "2.0", id = 1, method = "getSignatureStatuses", @params = new object[] { new[] { signature } } };
                using var r = await _http.PostAsJsonAsync(_rpc, req);
                if (!r.IsSuccessStatusCode) last = $"RPC response {(int)r.StatusCode}";
                else
                {
                    using var doc = JsonDocument.Parse(await r.Content.ReadAsStringAsync());
                    var v = doc.RootElement.GetProperty("result").GetProperty("value")[0];
                    if (v.ValueKind == JsonValueKind.Object)
                    {
                        if (v.TryGetProperty("err", out var e) && e.ValueKind != JsonValueKind.Null) return (false, "Failed on chain: " + e.GetRawText());
                        string? st = v.TryGetProperty("confirmationStatus", out var cs) ? cs.GetString() : null;
                        if (st == "confirmed" || st == "finalized") return (true, "");
                    }
                    else await ResendAsync(signature);      // 네트워크에 아직 안 보이면 다시 전송
                }
            }
            catch (Exception ex) { last = ex.Message; }
            await Task.Delay(2000);
        }
        return (null, last);
    }

    /// <summary>내 지갑의 토큰 잔고. 조회에 실패하면 null (0 과 구분)</summary>
    public async Task<decimal?> TokenBalanceAsync(string mint)
    {
        for (int attempt = 0; attempt < 3; attempt++)
        {
            try
            {
                var req = new { jsonrpc = "2.0", id = 1, method = "getTokenAccountsByOwner",
                    @params = new object[] { PublicKey, new { mint }, new { encoding = "jsonParsed", commitment = "confirmed" } } };
                using var r = await _http.PostAsJsonAsync(_rpc, req);
                using var doc = JsonDocument.Parse(await r.Content.ReadAsStringAsync());
                decimal sum = 0;
                foreach (var a in doc.RootElement.GetProperty("result").GetProperty("value").EnumerateArray())
                    sum += decimal.Parse(a.GetProperty("account").GetProperty("data").GetProperty("parsed").GetProperty("info")
                        .GetProperty("tokenAmount").GetProperty("uiAmountString").GetString()!, System.Globalization.CultureInfo.InvariantCulture);
                return sum;
            }
            catch { await Task.Delay(2000); }
        }
        return null;
    }

    public void Dispose() => _http.Dispose();
}
