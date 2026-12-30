namespace PumpBot;

/// <summary>졸업한 지정가 코인은 DexScreener 가격으로 계속 감시</summary>
public sealed partial class Bot
{
    private readonly HashSet<string> _graduated = new();
    internal string DexUrl = "https://api.dexscreener.com";
    private DateTime _dexErrorAt;

    private bool IsPlanCoin(string mint) => _plans.ContainsKey(mint) || (_pos.TryGetValue(mint, out var p) && p.Plan);

    /// <summary>호출자가 _lock 을 잡고 있어야 함</summary>
    private void MarkGraduated(string mint)
    {
        if (_graduated.Add(mint)) Log($"[Limit] {Short(mint)} graduated (or no curve) — watching the pool price.");
    }

    private async Task FetchGraduatedAsync(DexPriceReader dex, string[] asked, IReadOnlyCollection<string> onCurve, CancellationToken ct)
    {
        string[] mints;
        lock (_lock)
        {
            // 커브 계정이 아예 없는 지정가 코인도 거래소 가격으로 찾아봄
            foreach (var m in asked.Where(m => IsPlanCoin(m) && !onCurve.Contains(m))) MarkGraduated(m);
            mints = _graduated.Where(IsPlanCoin).ToArray();
        }
        if (mints.Length == 0) return;
        try
        {
            // PumpSwap 풀을 체인에서 직접 읽고, 풀이 없는 코인만 DexScreener 로
            using var reader = new CurvePriceReader(_cfg.RpcUrl);
            var prices = await reader.FetchPoolAsync(mints, ct);
            var rest = mints.Where(m => !prices.ContainsKey(m)).ToArray();
            if (rest.Length > 0)
                foreach (var (mint, mc) in await dex.FetchAsync(rest, _solUsd, ct)) prices[mint] = mc;
            lock (_lock) foreach (var (mint, mc) in prices) OnPrice(mint, mc, false);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            if ((DateTime.UtcNow - _dexErrorAt).TotalMinutes < 1) return;
            _dexErrorAt = DateTime.UtcNow;
            Log("[Graduated price fetch failed] " + ex.Message);
        }
    }
}
