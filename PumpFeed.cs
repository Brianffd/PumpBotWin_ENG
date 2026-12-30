using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace PumpBot;

/// <summary>PumpPortal 데이터 웹소켓(wss://pumpportal.fun/api/data) 클라이언트. 끊기면 자동 재연결.</summary>
public sealed class PumpFeed
{
    private const string Url = "wss://pumpportal.fun/api/data";
    private readonly bool _dump;
    /// <summary>true 이면 토큰 체결 구독을 보내지 않음</summary>
    public bool SkipTrades { get; set; }
    private int _dumped;
    private ClientWebSocket? _ws;
    private readonly SemaphoreSlim _sendLock = new(1, 1);

    /// <summary>수신한 JSON 메시지. 핸들러 안에서만 JsonElement 를 사용할 것(밖으로 들고 나가면 안 됨)</summary>
    public event Action<JsonElement>? OnMessage;
    /// <summary>(재)연결될 때마다 호출 — 여기서 구독을 다시 보냄</summary>
    public event Func<Task>? OnConnected;

    /// <summary>화면 로그로 보내는 콜백</summary>
    public Action<string>? Log { get; set; }
    public bool Connected { get; private set; }
    public DateTime LastMessageUtc { get; private set; } = DateTime.MinValue;

    public PumpFeed(bool dump) => _dump = dump;

    public async Task RunAsync(CancellationToken ct)
    {
        int backoff = 1;
        while (!ct.IsCancellationRequested)
        {
            try
            {
                _ws = new ClientWebSocket();
                await _ws.ConnectAsync(new Uri(Url), ct);
                Connected = true; Log?.Invoke("[ws] connected");
                backoff = 1;
                if (OnConnected != null) await OnConnected.Invoke();
                await ReceiveLoopAsync(_ws, ct);
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex) { Log?.Invoke($"[ws] disconnected: {ex.Message}"); }
            finally { Connected = false; _ws?.Dispose(); _ws = null; }

            if (ct.IsCancellationRequested) break;
            Log?.Invoke($"[ws] reconnecting in {backoff}s");
            try { await Task.Delay(TimeSpan.FromSeconds(backoff), ct); } catch (OperationCanceledException) { break; }
            backoff = Math.Min(backoff * 2, 30);
        }
    }

    private async Task ReceiveLoopAsync(ClientWebSocket ws, CancellationToken ct)
    {
        var buf = new byte[64 * 1024];
        using var ms = new MemoryStream();
        while (ws.State == WebSocketState.Open && !ct.IsCancellationRequested)
        {
            ms.SetLength(0);
            WebSocketReceiveResult r;
            do
            {
                r = await ws.ReceiveAsync(buf, ct);
                if (r.MessageType == WebSocketMessageType.Close)
                {
                    try { await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None); } catch { }
                    return;
                }
                ms.Write(buf, 0, r.Count);
            } while (!r.EndOfMessage);

            string text = Encoding.UTF8.GetString(ms.GetBuffer(), 0, (int)ms.Length);
            LastMessageUtc = DateTime.UtcNow;
            if (_dump && _dumped < 30) { _dumped++; Log?.Invoke("[raw] " + text); }
            try
            {
                using var doc = JsonDocument.Parse(text);
                OnMessage?.Invoke(doc.RootElement);
            }
            catch (JsonException) { /* JSON 이 아닌 메시지는 무시 */ }
            catch (Exception ex) { Log?.Invoke("[processing error] " + ex.Message); }
        }
    }

    public async Task SendAsync(object payload)
    {
        var ws = _ws;
        if (ws == null || ws.State != WebSocketState.Open) return;
        byte[] data = JsonSerializer.SerializeToUtf8Bytes(payload);
        await _sendLock.WaitAsync();
        try { await ws.SendAsync(data, WebSocketMessageType.Text, true, CancellationToken.None); }
        catch (Exception ex) { Log?.Invoke("[ws] send failed: " + ex.Message); }
        finally { _sendLock.Release(); }
    }

    public Task SubscribeNewTokenAsync() => SendAsync(new { method = "subscribeNewToken" });
    public Task SubscribeTradesAsync(IEnumerable<string> mints) => SkipTrades ? Task.CompletedTask : SendAsync(new { method = "subscribeTokenTrade", keys = mints.ToArray() });
    /// <summary>지정한 지갑들의 pump.fun 거래를 구독 (지갑 따라하기용)</summary>
    public Task SubscribeAccountsAsync(IEnumerable<string> wallets) => SendAsync(new { method = "subscribeAccountTrade", keys = wallets.ToArray() });
    public Task UnsubscribeTradesAsync(IEnumerable<string> mints) => SkipTrades ? Task.CompletedTask : SendAsync(new { method = "unsubscribeTokenTrade", keys = mints.ToArray() });
}
