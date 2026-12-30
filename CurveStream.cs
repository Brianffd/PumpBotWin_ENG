using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace PumpBot;

/// <summary>
/// 본딩커브 계정을 RPC WebSocket(accountSubscribe)으로 구독해서 가격이 바뀌는 즉시 알려줍니다.
/// 연결이 끊기면 다시 연결합니다. 구독이 안 되는 동안은 Bot 의 주기 조회가 대신합니다.
/// </summary>
public sealed class CurveStream
{
    private readonly Uri _uri;
    private readonly Func<string, string> _curveOf;
    private readonly Func<string[]> _wanted;
    private readonly Action<string, (double McapSol, bool Complete, bool Mayhem, long Slot)> _onQuote;
    private readonly Action<string> _log;
    private readonly object _gate = new();
    private readonly Dictionary<int, string> _pendingIds = new();     // 요청 번호 → 토큰
    private readonly Dictionary<long, string> _subs = new();          // 구독 번호 → 토큰
    private readonly HashSet<string> _refused = new();                // 거절된 토큰 (이 연결에서는 다시 안 보냄)
    private bool _connected, _refusalLogged, _everConnected;

    public CurveStream(string? rpcUrl, Func<string, string> curveOf, Func<string[]> wanted,
                       Action<string, (double, bool, bool, long)> onQuote, Action<string> log)
    {
        string url = string.IsNullOrWhiteSpace(rpcUrl) ? "https://api.mainnet-beta.solana.com" : rpcUrl.Trim();
        var b = new UriBuilder(url);
        b.Scheme = b.Scheme == "http" ? "ws" : "wss";
        if (b.Uri.IsDefaultPort) b.Port = -1;
        _uri = b.Uri;
        _curveOf = curveOf; _wanted = wanted; _onQuote = onQuote; _log = log;
    }

    /// <summary>지정한 토큰이 모두 구독 중인지 (그러면 주기 조회를 느리게 해도 됨)</summary>
    public bool Covers(IEnumerable<string> mints)
    {
        lock (_gate) { if (!_connected) return false; var live = _subs.Values.ToHashSet(); return mints.All(live.Contains); }
    }

    public async Task RunAsync(CancellationToken ct)
    {
        int fails = 0;
        while (!ct.IsCancellationRequested)
        {
            using var ws = new ClientWebSocket();
            ws.Options.KeepAliveInterval = TimeSpan.FromSeconds(20);
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(ct);
            try
            {
                await ws.ConnectAsync(_uri, linked.Token);
                lock (_gate) { _pendingIds.Clear(); _subs.Clear(); _refused.Clear(); _connected = true; }
                if (!_everConnected) _log("[Live price] RPC subscription connected");
                _everConnected = true; fails = 0;
                var receive = ReceiveAsync(ws, linked.Token);
                var sync = SyncAsync(ws, linked.Token);
                await Task.WhenAny(receive, sync);
                linked.Cancel();
                try { await Task.WhenAll(receive, sync); } catch (OperationCanceledException) { }
                if (!ct.IsCancellationRequested) throw new WebSocketException("Connection closed");
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                if (++fails == 1 || fails % 20 == 0) _log($"[Live price] disconnected/failed: {ex.Message} — polling meanwhile, reconnecting.");
            }
            catch { /* 정지 중의 소켓 오류 */ }
            finally { lock (_gate) _connected = false; }
            try { await Task.Delay(Math.Min(1000 * Math.Max(1, fails), 30000), ct); } catch (OperationCanceledException) { return; }
        }
    }

    /// <summary>감시 목록에 맞춰 구독·해지</summary>
    private async Task SyncAsync(ClientWebSocket ws, CancellationToken ct)
    {
        int nextId = 1;
        while (ws.State == WebSocketState.Open)
        {
            var wanted = _wanted().ToHashSet();
            List<(int Id, string Mint)> add = new();
            List<long> remove;
            lock (_gate)
            {
                remove = _subs.Where(s => !wanted.Contains(s.Value)).Select(s => s.Key).ToList();
                foreach (var id in remove) _subs.Remove(id);
                var have = _subs.Values.Concat(_pendingIds.Values).ToHashSet();
                foreach (var mint in wanted.Where(m => !have.Contains(m) && !_refused.Contains(m)).Take(20))   // 한 번에 조금씩
                {
                    _pendingIds[nextId] = mint;
                    add.Add((nextId++, mint));
                }
            }
            foreach (var sub in remove)
                await SendAsync(ws, new { jsonrpc = "2.0", id = nextId++, method = "accountUnsubscribe", @params = new object[] { sub } }, ct);
            foreach (var (id, mint) in add)
                await SendAsync(ws, new { jsonrpc = "2.0", id, method = "accountSubscribe",
                    @params = new object[] { _curveOf(mint), new { encoding = "base64", commitment = "processed" } } }, ct);
            await Task.Delay(300, ct);
        }
    }

    private static Task SendAsync(ClientWebSocket ws, object message, CancellationToken ct) =>
        ws.SendAsync(JsonSerializer.SerializeToUtf8Bytes(message), WebSocketMessageType.Text, true, ct);

    private async Task ReceiveAsync(ClientWebSocket ws, CancellationToken ct)
    {
        var buffer = new byte[16 * 1024];
        var text = new MemoryStream();
        while (ws.State == WebSocketState.Open)
        {
            var r = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), ct);
            if (r.MessageType == WebSocketMessageType.Close) return;
            text.Write(buffer, 0, r.Count);
            if (!r.EndOfMessage) continue;
            string json = Encoding.UTF8.GetString(text.GetBuffer(), 0, (int)text.Length);
            text.SetLength(0);
            try { Handle(json); }
            catch (Exception ex) { _log("[Live price] message error: " + ex.Message); }
        }
    }

    private void Handle(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var m = doc.RootElement;
        if (m.TryGetProperty("id", out var idEl) && idEl.TryGetInt32(out int id))     // 구독 요청의 응답
        {
            lock (_gate)
            {
                if (!_pendingIds.Remove(id, out var mint)) return;
                if (m.TryGetProperty("result", out var sub) && sub.ValueKind == JsonValueKind.Number) _subs[sub.GetInt64()] = mint;
                else
                {
                    _refused.Add(mint);
                    if (!_refusalLogged) { _refusalLogged = true; _log("[Live price] some subscriptions refused (RPC limit) — polling those: " + json); }
                }
            }
            return;
        }
        if (!m.TryGetProperty("params", out var p)) return;
        string? token;
        lock (_gate) if (!_subs.TryGetValue(p.GetProperty("subscription").GetInt64(), out token)) return;
        var result = p.GetProperty("result");
        var raw = Convert.FromBase64String(result.GetProperty("value").GetProperty("data")[0].GetString() ?? "");
        if (CurvePriceReader.Decode(raw) is { } q)
            _onQuote(token!, (q.McapSol, q.Complete, q.Mayhem, result.GetProperty("context").GetProperty("slot").GetInt64()));
    }
}
