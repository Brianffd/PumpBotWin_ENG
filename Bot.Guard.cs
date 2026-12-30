namespace PumpBot;

/// <summary>목표 수익률 자동정지와 손실·수익 코인 재매수 제한</summary>
public sealed partial class Bot
{
    private readonly HashSet<string> _banned = new();   // 손실로 끝난 토큰 주소
    private readonly HashSet<string> _won = new();      // 수익으로 끝난 토큰 주소
    private bool _targetHit;

    /// <summary>목표 수익률에 처음 도달했을 때 한 번 발생 (인자: 수익률 %)</summary>
    public event Action<double>? OnTargetReached;

    private string DataFile(string name) => Path.Combine(Path.GetDirectoryName(CsvPath) ?? "", name);

    private void LoadBanned()
    {
        lock (_lock)
        {
            if (_cfg.BlockLossRebuy) Load("loss_banned.txt", _banned);
            if (_cfg.BlockWinRebuy) Load("win_banned.txt", _won);
            if (_banned.Count + _won.Count > 0) Log($"[No rebuy] loaded {_banned.Count} losing and {_won.Count} winning coins.");
        }

        void Load(string name, HashSet<string> set)
        {
            try
            {
                if (File.Exists(DataFile(name)))
                    foreach (var line in File.ReadAllLines(DataFile(name)))
                        if (line.Trim().Length > 0) set.Add(line.Trim());
            }
            catch (Exception ex) { Log("[No-rebuy list read failed] " + ex.Message); }
        }
    }

    private bool IsLossBanned(string mint) => _cfg.BlockLossRebuy && _banned.Contains(mint);
    private bool IsBanned(string mint) => IsLossBanned(mint) || (_cfg.BlockWinRebuy && _won.Contains(mint));

    /// <summary>수익 청산한 코인이 재매수 가격까지 내려왔는지</summary>
    private bool RebuyAllowed(TokenState t) =>
        t.RebuyBelow > 0 && t.LastMcap <= t.RebuyBelow && !IsLossBanned(t.Mint);

    private void Ban(HashSet<string> set, string file, string mint, string message)
    {
        if (!set.Add(mint)) return;
        Log(message);
        try { File.AppendAllText(DataFile(file), mint + Environment.NewLine); }
        catch (Exception ex) { Log("[No-rebuy list save failed] " + ex.Message); }
    }

    /// <summary>청산 직후 호출 (호출자가 _lock 을 잡고 있어야 함)</summary>
    private void CheckGuards(string mint, string symbol, double pnl)
    {
        if (_cfg.BlockLossRebuy && pnl < 0)
            Ban(_banned, "loss_banned.txt", mint, $"[No rebuy] {symbol} — lost, will not be auto-bought again.");
        if (_cfg.BlockWinRebuy && pnl > 0)
            Ban(_won, "win_banned.txt", mint, $"[No rebuy] {symbol} — winning coin."
                + (_cfg.RebuyWinBelow && Breakout ? $" (rebuy if {_cfg.RebuyWinBelowPct:0.#}% below entry)" : ""));

        double capital = _cfg.BaseCapitalSol > 0 ? _cfg.BaseCapitalSol : _cfg.BuySol * _cfg.MaxOpenPositions;
        if (_targetHit || !_cfg.UseTargetReturn || _cfg.TargetReturnPct <= 0 || capital <= 0) return;
        double pct = _closed.Sum(c => c.PnlSol) / capital * 100;
        Log($"[Return] now {pct:+0.0;-0.0;0.0}% / target {_cfg.TargetReturnPct:0.#}%");
        if (pct < _cfg.TargetReturnPct - 1e-9) return;
        _targetHit = true;
        Log($"[Target reached] return {pct:+0.0}% (base {capital:0.###} SOL) — no more buys, stopping.");
        OnTargetReached?.Invoke(pct);
    }
}
