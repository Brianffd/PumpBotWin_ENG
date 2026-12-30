namespace PumpBot;

/// <summary>추가 진입 조건: 최소 시총 미만 제외, 생성 후 일정 시간 + 가격 유지</summary>
public sealed partial class Bot
{
    /// <summary>설정한 최소 진입 시총(SOL). 없거나 시세를 몰라 환산할 수 없으면 0</summary>
    private double MinimumMcap(TokenState t)
    {
        double min = EntryRange(t).Min;
        if (min == double.MaxValue) min = 0;
        return _cfg.UseMinEntryMcap ? Math.Max(min, _cfg.EntryMcapAtLeast) : min;
    }

    /// <summary>최소 시총 미만이면 (유예 시간이 지난 뒤) 감시에서 제외</summary>
    private bool DropIfBelowMin(TokenState t, double mc, DateTime now)
    {
        if (!_cfg.DropBelowMin || t.Pinned || t.Entries > 0) return false;
        if (mc >= MinimumMcap(t) || (now - t.WatchStart).TotalSeconds < _cfg.DropBelowMinSeconds) return false;
        CountReject("Below min mcap");
        Drop(t);
        return true;
    }

    private void UpdateHold(TokenState t, double mc, DateTime now)
    {
        if (!_cfg.UseAgeHold) return;
        t.HoldSamples.Enqueue((now, mc));
        // 유지 구간의 시작 시점 값 하나는 남겨 둠
        var from = now.AddSeconds(-_cfg.HoldSeconds);
        while (t.HoldSamples.Count > 1 && t.HoldSamples.ElementAt(1).At <= from) t.HoldSamples.Dequeue();
    }

    /// <summary>생성 후 일정 시간이 지났고, 최근 구간 동안 가격이 정한 폭 안에서 유지됐는지</summary>
    private bool AgeHoldOk(TokenState t, double mc, DateTime now)
    {
        if (t.Scanned || (now - t.CreatedAt).TotalSeconds < _cfg.MinAgeSeconds) return false;
        if (t.HoldSamples.Count < 2 || (now - t.HoldSamples.Peek().At).TotalSeconds < _cfg.HoldSeconds) return false;
        double high = t.HoldSamples.Max(x => x.Mcap), low = t.HoldSamples.Min(x => x.Mcap);
        return low > 0 && (high / low - 1) * 100 <= _cfg.HoldRangePct;
    }

    /// <summary>감시 유지 시간. 나이 조건을 쓰면 그 시간까지는 빼지 않음</summary>
    private int WatchWindow => _cfg.UseAgeHold
        ? Math.Max(_cfg.BreakoutWindowSeconds, _cfg.MinAgeSeconds + _cfg.HoldSeconds + 60)
        : _cfg.BreakoutWindowSeconds;
}
