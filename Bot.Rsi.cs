namespace PumpBot;

/// <summary>조회한 가격으로 짧은 봉을 만들어 RSI(Wilder 방식)를 계산합니다.</summary>
public sealed partial class Bot
{
    private bool RsiInUse => _cfg.UseRsiBuy || _cfg.UseRsiRebound || _cfg.UseRsiSell;

    private void UpdateRsi(TokenState t, double mc, DateTime now)
    {
        if (!RsiInUse) return;
        long candle = now.Ticks / (TimeSpan.TicksPerSecond * Math.Max(1, _cfg.RsiCandleSeconds));
        if (t.Closes.Count == 0) t.Closes.Add(mc);
        else
        {
            // 조회가 끊긴 구간은 직전 가격으로 채움
            for (long i = Math.Min(candle - t.Candle, 100); i > 1; i--) t.Closes.Add(t.Closes[^1]);
            if (candle > t.Candle) t.Closes.Add(mc); else t.Closes[^1] = mc;
        }
        t.Candle = candle;
        if (t.Closes.Count > 200) t.Closes.RemoveRange(0, t.Closes.Count - 200);
        t.PrevRsi = t.Rsi;
        t.Rsi = CalcRsi(t.Closes, Math.Max(2, _cfg.RsiPeriod));
    }

    /// <summary>종가가 period+1 개보다 적으면 null</summary>
    internal static double? CalcRsi(IReadOnlyList<double> closes, int period)
    {
        if (closes.Count <= period) return null;
        double gain = 0, loss = 0;
        for (int i = 1; i < closes.Count; i++)
        {
            double d = closes[i] - closes[i - 1];
            double up = Math.Max(d, 0), down = Math.Max(-d, 0);
            if (i <= period) { gain += up / period; loss += down / period; }
            else { gain = (gain * (period - 1) + up) / period; loss = (loss * (period - 1) + down) / period; }
        }
        if (gain + loss <= 0) return 50;      // 가격 변화 없음
        return 100 * gain / (gain + loss);
    }

    /// <summary>RSI 가 매도 기준선 위에서 아래로 꺾였는지</summary>
    private bool RsiSellSignal(TokenState t) =>
        _cfg.UseRsiSell && t.PrevRsi >= _cfg.RsiSellLevel && t.Rsi < _cfg.RsiSellLevel;
}
