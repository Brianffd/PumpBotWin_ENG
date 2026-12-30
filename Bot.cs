using System.Globalization;
using System.Text.Json;

namespace PumpBot;

/// <summary>화면 표시용 스냅샷</summary>
public sealed record TokenRow(string Mint, string Symbol, double AgeSec, double Mcap, int Buys, int Sells, int Buyers, string Status, int Holders, double TopPct);
public sealed record PosRow(string Mint, string Symbol, double HeldSec, double EntryMcap, double Mcap, double PnlPct, double SolIn, bool Closing);
public sealed record TokenInfo(string Symbol, double Mcap, bool Pinned, bool HasPosition, bool HasDip);
public sealed record BotStats(int Tracked, int Open, int Pending, int Closed, int Wins, double PnlSol, double HeldSol, double BoughtSol);

/// <summary>
/// 전략 엔진: 새 토큰 감시 → 관찰 → 조건 맞으면 진입 → 익절/손절/시간/개발자 매도 때 청산.
/// live == null 이면 모의매매(실제 주문 없음)
/// </summary>
public sealed partial class Bot
{
    private readonly BotConfig _cfg;
    private readonly PumpFeed _feed;
    private readonly LiveTrader? _live;
    private readonly object _lock = new();
    private readonly Dictionary<string, TokenState> _tokens = new();
    private readonly Dictionary<string, Position> _pos = new();
    private readonly HashSet<string> _pending = new();          // 실거래: 매수 주문 진행 중인 토큰
    private readonly List<ClosedTrade> _closed = new();
    private double _spentSol;                                   // 실거래: 이번 실행에서 쓴 총액
    private readonly Dictionary<string, int> _rejects = new();  // 탈락 사유별 횟수 (한 토큰이 여러 사유면 각각 집계)
    private int _seen, _entered;                                // 새로 본 토큰 수 / 진입 시도 수
    private DateTime _lastStatLog = DateTime.UtcNow;
    private readonly Dictionary<string, DateTime> _scanSeen = new();   // 스캔으로 한 번 본 토큰: 이 시각까지는 다시 추가하지 않음 (탈락 후 계속 재추가되는 것 방지)
    private int _scanAdded;
    private readonly HashSet<string> _copyWallets = new();               // 따라할 지갑
    private readonly HashSet<string> _copied = new();                    // 이번 실행에서 이미 따라 산 토큰 (청산 후 재진입 방지)
    private readonly HashSet<string> _sigSet = new();                    // 최근 처리한 거래 서명 (같은 거래가 두 구독으로 오면 한 번만 처리)
    private readonly Queue<string> _sigQueue = new();
    private DateTime _dayKey = DateTime.Now.Date;
    private double _dayPnl;                                              // 오늘(이번 실행) 실현 손익
    private int _consecLoss;
    private DateTime _pauseUntil = DateTime.MinValue;                    // 연속 손실로 신규 매수를 쉬는 시각
    /// <summary>지정 감시 목록이 바뀌었을 때 (설정 파일 저장용)</summary>
    public event Action? OnPinsChanged;

    public static string CsvPath { get; } = Path.Combine(AppContext.BaseDirectory, "trades.csv");
    private static readonly string StopFile = Path.Combine(AppContext.BaseDirectory, "STOP");   // 이 파일이 있으면 신규 매수 중지

    public event Action<string>? OnLog;
    public event Action<ClosedTrade>? OnClosed;
    /// <summary>매수가 체결(모의) 또는 확정(실거래)됐을 때</summary>
    public event Action<string, string>? OnBought;     // 토큰 주소, 종목
    /// <summary>true 이면 신규 매수만 멈추고, 보유 중인 포지션 관리는 계속함</summary>
    public bool PauseEntries { get; set; }
    public bool IsLive => _live != null;

    public Bot(BotConfig cfg, PumpFeed feed, LiveTrader? live)
    {
        _cfg = cfg; _feed = feed; _live = live;
        _feed.SkipTrades = Breakout;                  // 체결 구독은 유료라서 상승 돌파 방식에서는 보내지 않음
        if (cfg.CopyEnabled) foreach (var w in ParseWallets(cfg.CopyWallets)) _copyWallets.Add(w);
        _feed.OnMessage += HandleMessage;
        _feed.OnConnected += async () =>
        {
            if (_cfg.WatchNewTokens) await _feed.SubscribeNewTokenAsync();
            if (_copyWallets.Count > 0) await _feed.SubscribeAccountsAsync(_copyWallets.ToArray());
            string[] mints;
            lock (_lock) mints = _tokens.Keys.ToArray();
            if (mints.Length > 0) await _feed.SubscribeTradesAsync(mints);   // 재연결 후 보던 토큰 다시 구독
        };
    }

    private void Log(string s) => OnLog?.Invoke(s);

    public async Task RunAsync(CancellationToken ct)
    {
        foreach (var m in _cfg.PinnedMints.ToList()) Pin(m, "", false);          // 지난번에 고정해 둔 토큰 복원
        if (_copyWallets.Count > 0) Log($"[Copy] following {_copyWallets.Count} wallet(s): " + string.Join(", ", _copyWallets.Select(Short)));
        LoadBanned();
        LoadNameBlacklist();
        LogUsdRange();
        if (_live != null) _ = LogWalletAsync(_live);
        if (_live != null && !Breakout)
            Log("[Info] The old LIVE entry method needs trade data and will not auto-buy. Turn on 'Use breakout entry in LIVE too' in Settings.");
        var feedTask = _feed.RunAsync(ct);
        var tickTask = TickLoopAsync(ct);
        var scanTask = _cfg.WatchExistingTokens ? ScanLoopAsync(ct) : Task.CompletedTask;
        LoadPlans();
        var priceTask = PriceLoopAsync(ct);     // 지정가를 실행 중에 시작할 수 있도록 항상 돌림
        var holderTask = Breakout && _cfg.UseRideSell ? HolderLoopAsync(ct) : Task.CompletedTask;
        var devTask = Breakout && _cfg.UseDevSellExit ? DevLoopAsync(ct) : Task.CompletedTask;
        try { await Task.WhenAll(feedTask, tickTask, scanTask, priceTask, holderTask, devTask); } catch (OperationCanceledException) { }
    }

    // ═══════════════════════ 화면용 조회 ═══════════════════════
    public int OpenCount { get { lock (_lock) return _pos.Count + _pending.Count; } }

    public BotStats GetStats()
    {
        lock (_lock)
            return new BotStats(_tokens.Count, _pos.Count, _pending.Count, _closed.Count,
                                _closed.Count(c => c.PnlSol > 0), _closed.Sum(c => c.PnlSol),
                                _pos.Values.Sum(p => p.SolIn),
                                _pos.Values.Sum(p => p.SolIn) + _closed.Sum(c => c.SolIn));
    }

    public List<TokenRow> SnapshotTokens()
    {
        lock (_lock)
        {
            var now = DateTime.UtcNow;
            return _tokens.Values.OrderByDescending(t => t.Pinned).ThenByDescending(t => t.CreatedAt).Take(300).Select(t =>
            {
                double age = (now - t.CreatedAt).TotalSeconds;           // 화면에 보이는 경과 시간 (실제 생성 후)
                double watched = (now - t.WatchStart).TotalSeconds;      // 관찰·재평가 기준 (봇이 감시를 시작한 뒤)
                string st = _pos.ContainsKey(t.Mint) ? "Held"
                          : _pending.Contains(t.Mint) ? "Ordering"
                          : t.Pinned && !t.AutoWatch ? "Pinned"
                          : t.Evaluated ? "Clearing"
                          : Breakout ? BreakoutStatus(t)
                          : watched < _cfg.ObserveSeconds ? $"Observing ({Math.Max(0, _cfg.ObserveSeconds - watched):0}s)"
                          : $"Rechecking: {t.LastFail}";
                if (t.Scanned) st = "[Existing] " + st;
                if (t.Dip is { } d)
                    st += $" · dip buy -{d.DropPct:0.#}% (ref {d.RefMcap:0.0}, {d.Sol:0.###} SOL)";
                var hs = HolderStats(t);
                return new TokenRow(t.Mint, (t.Pinned ? "★ " : "") + t.Symbol, age, t.LastMcap, t.Buys, t.Sells, t.Buyers.Count, st,
                                    t.HasBalanceData ? hs.Holders : -1, hs.TopPct);
            }).ToList();
        }
    }

    public List<PosRow> SnapshotPositions()
    {
        lock (_lock)
        {
            var now = DateTime.UtcNow;
            return _pos.Values.OrderBy(p => p.EntryTime).Select(p =>
            {
                double mc = _tokens.TryGetValue(p.Mint, out var t) && t.LastMcap > 0 ? t.LastMcap : p.EntryMcap;
                return new PosRow(p.Mint, p.Symbol, (now - p.EntryTime).TotalSeconds, p.EntryMcap, mc, (mc / p.EntryMcap - 1) * 100, p.SolIn, p.Closing);
            }).ToList();
        }
    }

    public List<ClosedTrade> SnapshotClosed()
    {
        lock (_lock) return _closed.AsEnumerable().Reverse().Take(300).ToList();
    }

    public string GetSummaryText()
    {
        lock (_lock)
        {
            if (_closed.Count == 0) return "No closed trades.";
            int win = _closed.Count(c => c.PnlSol > 0);
            double total = _closed.Sum(c => c.PnlSol);
            var lines = new List<string>
            {
                $"{_closed.Count} trades · win rate {win * 100.0 / _closed.Count:0}% · avg {_closed.Average(c => c.PnlPct):+0.0;-0.0}% · total {total:+0.0000;-0.0000} SOL",
                $"   Bought in closed trades: {_closed.Sum(c => c.SolIn):0.###} SOL"
            };
            foreach (var g in _closed.GroupBy(c => c.Reason))
                lines.Add($"   {g.Key}: {g.Count()}, total {g.Sum(c => c.PnlSol):+0.0000;-0.0000} SOL");
            return string.Join(Environment.NewLine, lines);
        }
    }

    /// <summary>보유 중인 포지션을 전부 청산 (실거래에서는 매도 주문을 냄)</summary>
    public void CloseAll(string reason = "Closed by hand")
    {
        lock (_lock)
        {
            _closeAllAt = DateTime.UtcNow;
            var now = DateTime.UtcNow;
            foreach (var p in _pos.Values.ToList())
            {
                if (p.Closing) continue;
                double mc = _tokens.TryGetValue(p.Mint, out var t) && t.LastMcap > 0 ? t.LastMcap : p.EntryMcap;
                BeginExit(p, mc, reason, now);
            }
        }
    }

    // ═══════════════════════ 메시지 처리 ═══════════════════════
    private void HandleMessage(JsonElement m)
    {
        if (m.ValueKind != JsonValueKind.Object) return;
        string? tx = Str(m, "txType"), mint = Str(m, "mint");
        if (tx == null || mint == null) { LogServerNotice(m); return; }   // 구독 확인·거절 안내 같은 메시지
        double mc = Num(m, "marketCapSol");

        lock (_lock)
        {
            if (tx == "create") { OnCreate(m, mint, mc); return; }
            if (tx == "buy" || tx == "sell")
            {
                // 같은 거래가 토큰 구독과 지갑 구독으로 두 번 올 수 있으므로 서명으로 중복 제거
                string? sig = Str(m, "signature");
                if (sig != null)
                {
                    if (!_sigSet.Add(sig)) return;
                    _sigQueue.Enqueue(sig);
                    if (_sigQueue.Count > 6000) _sigSet.Remove(_sigQueue.Dequeue());
                }
                if (_copyWallets.Count > 0 && Str(m, "traderPublicKey") is { } who && _copyWallets.Contains(who))
                    HandleCopy(m, mint, who, tx, mc);
            }
            if (!_tokens.TryGetValue(mint, out var t)) return;

            string trader = Str(m, "traderPublicKey") ?? "";
            double sol = Num(m, "solAmount");
            if (mc > 0) t.LastMcap = mc;
            var nowUtc = DateTime.UtcNow;
            if (tx == "buy" || tx == "sell")
            {
                t.Trades.Add(new TradeTick(nowUtc, sol, tx == "buy", trader, t.LastMcap));
                double keep = Math.Max(_cfg.ObserveSeconds, 1) + 2;      // 평가 구간보다 오래된 기록은 지움
                int old = 0;
                while (old < t.Trades.Count && (nowUtc - t.Trades[old].T).TotalSeconds > keep) old++;
                if (old > 0) t.Trades.RemoveRange(0, old);
            }
            if (tx == "buy" || tx == "sell") UpdateBalance(t, m, trader, tx == "buy");
            if (tx == "buy") { t.Buys++; t.BuyVolSol += sol; if (trader.Length > 0) t.Buyers.Add(trader); }
            else if (tx == "sell")
            {
                t.Sells++; t.SellVolSol += sol;
                if (trader.Length > 0 && trader == t.Dev) t.DevSold = true;
            }
            if (t.Dip != null) CheckDip(t);
            if (_pos.TryGetValue(mint, out var p)) CheckExit(p, t, DateTime.UtcNow);
        }
    }

    private void OnCreate(JsonElement m, string mint, double mc)
    {
        if (_cfg.PlanOnly || _tokens.ContainsKey(mint)) return;
        _seen++;
        string symbol = Str(m, "symbol") ?? "", name = Str(m, "name") ?? "";
        RegisterName(mint, symbol, name);              // 슬롯이 차 있어도 이름은 기록
        if (IsDupName(symbol, name)) { CountReject("Duplicate name"); return; }
        if (_tokens.Count >= Capacity) { CountReject("Watch slots full"); return; }
        double devBuy = Num(m, "solAmount");
        if (_cfg.UseDevFilter && (devBuy < _cfg.MinDevBuySol || devBuy > _cfg.MaxDevBuySol)) { CountReject("Developer first buy out of range"); return; }   // 1차 필터

        var t = new TokenState
        {
            Mint = mint, Name = Str(m, "name") ?? "", Symbol = Str(m, "symbol") ?? "",
            Dev = Str(m, "traderPublicKey") ?? "", DevBuySol = devBuy, LastMcap = mc
        };
        double ib = NormTokens(Num(m, "initialBuy"));
        if (ib >= 1 && t.Dev.Length > 0) { t.Balances[t.Dev] = ib; t.HasBalanceData = true; }
        _tokens[mint] = t;
        _ = _feed.SubscribeTradesAsync(new[] { mint });
    }

    // ═══════════════════════ 기존 토큰 스캔 ═══════════════════════
    /// <summary>
    /// 이미 존재하는 토큰 중 '기존 토큰 시총 범위' 에 드는 것을 주기적으로 찾아 감시 목록에 추가.
    /// 추가된 뒤에는 새 토큰과 똑같이 거래 구독 → 관찰 → 진입 조건 검사 순서로 처리됩니다.
    /// </summary>
    private async Task ScanLoopAsync(CancellationToken ct)
    {
        using var scanner = new PumpScanner();
        bool failedBefore = false, first = true;
        Log($"[Scan] existing tokens on — mcap {_cfg.ExistMinMcapSol:0.#}~{_cfg.ExistMaxMcapSol:0.#} SOL, every {Math.Max(5, _cfg.ScanIntervalSec)}s");
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var coins = await scanner.FetchAsync(_cfg.ScanSort, _cfg.ScanPages, ct);
                if (failedBefore) { failedBefore = false; Log("[Scan] working again."); }

                var added = new List<string>();
                int inRange = 0;
                lock (_lock)
                {
                    var now = DateTime.UtcNow;
                    foreach (var c in coins)
                    {
                        if (c.Complete || c.McapSol < _cfg.ExistMinMcapSol || c.McapSol > _cfg.ExistMaxMcapSol) continue;   // 졸업했거나 범위 밖
                        inRange++;
                        if (_tokens.ContainsKey(c.Mint) || _pos.ContainsKey(c.Mint)) continue;
                        if (_scanSeen.TryGetValue(c.Mint, out var until) && until > now) continue;
                        if (_tokens.Count >= Capacity) { CountReject("Watch slots full"); break; }
                        _scanSeen[c.Mint] = now.AddSeconds(120);
                        _tokens[c.Mint] = new TokenState
                        {
                            Mint = c.Mint, Name = c.Name, Symbol = c.Symbol.Length > 0 ? c.Symbol : Short(c.Mint),
                            Dev = c.Creator, LastMcap = c.McapSol, Scanned = true,
                            CreatedAt = c.CreatedUtc ?? now, WatchStart = now
                        };
                        added.Add(c.Mint);
                    }
                    _scanAdded += added.Count;
                    if (_scanSeen.Count > 3000)                           // 오래된 기록 정리
                        foreach (var k in _scanSeen.Where(kv => kv.Value < now).Select(kv => kv.Key).ToList()) _scanSeen.Remove(k);
                }
                if (added.Count > 0) await _feed.SubscribeTradesAsync(added);
                if (first || added.Count > 0)
                    Log($"[Scan] {coins.Count} read, {inRange} in mcap range · {added.Count} newly watched (total {_scanAdded})");
                first = false;
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex)
            {
                if (!failedBefore) { failedBefore = true; Log("[Scan failed] " + ex.Message + " — retrying. (New token watching is not affected)"); }
            }
            try { await Task.Delay(TimeSpan.FromSeconds(Math.Max(5, _cfg.ScanIntervalSec)), ct); } catch (OperationCanceledException) { break; }
        }
    }

    // ═══════════════════════ 주기 점검 ═══════════════════════
    private async Task TickLoopAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try { await Task.Delay(500, ct); } catch (OperationCanceledException) { break; }
            var now = DateTime.UtcNow;
            lock (_lock)
            {
                foreach (var t in _tokens.Values.ToList())
                {
                    if (_pos.TryGetValue(t.Mint, out var p)) { CheckExit(p, t, now); continue; }
                    if (_pending.Contains(t.Mint)) continue;
                    if (_cfg.PlanOnly) { if (!t.Pinned) Drop(t); continue; }   // 지정가 전용: 다른 감시는 정리
                    if (t.Pinned) { if (t.Dip != null) CheckDip(t); continue; }     // 지정 토큰은 자동 진입 검사·정리 대상이 아님
                    if (Breakout && !t.Evaluated)                         // 상승 돌파 방식: 진입은 가격 조회 때 판단, 여기서는 기간 만료만 정리
                    {
                        if ((now - t.WatchStart).TotalSeconds >= (t.RebuyBelow > 0 ? _cfg.RebuyWaitSeconds : WatchWindow)) { CountReject("No rise in time"); Drop(t); }
                        continue;
                    }
                    double age = (now - t.WatchStart).TotalSeconds;       // 감시 시작 후 경과 (새 토큰은 생성 직후와 같음)
                    if (!t.Evaluated && age >= _cfg.ObserveSeconds)
                    {
                        var fails = CheckEntry(t, now);
                        if (fails.Count == 0) { t.Evaluated = true; t.LastFail = ""; _entered++; TryEnter(t); }
                        else
                        {
                            t.LastFail = string.Join(" · ", fails.Select(f => f.Detail));
                            if (age >= Math.Max(_cfg.ObserveSeconds, _cfg.WatchSeconds))      // 재평가 기간이 끝났으면 탈락
                            {
                                t.Evaluated = true;
                                foreach (var f in fails) CountReject(f.Key);
                                Drop(t);
                            }
                        }
                    }
                    else if (t.Evaluated) Drop(t);               // 진입 안 한 토큰은 정리
                }
                if ((now - _lastStatLog).TotalSeconds >= 30) { _lastStatLog = now; Log(StatsText()); }
            }
        }
    }

    private void CountReject(string key) => _rejects[key] = _rejects.GetValueOrDefault(key) + 1;

    /// <summary>탈락 사유 통계 (30초마다 로그에 찍힘). 어떤 조건이 진입을 막는지 보고 설정을 조절하세요.</summary>
    private string StatsText()
    {
        string why = _rejects.Count == 0 ? "None"
            : string.Join(" · ", _rejects.OrderByDescending(kv => kv.Value).Select(kv => $"{kv.Key} {kv.Value}"));
        return $"[Skip stats] {_entered} entries tried of {_seen} new tokens · reasons (overlapping): {why}";
    }

    public string GetStatsText() { lock (_lock) return StatsText(); }

    /// <summary>최근 N초(평가 구간)의 거래를 요약한 값</summary>
    private readonly record struct WinStats(int Buys, int Sells, double BuyVol, double SellVol, double Early, double Late, double FirstMcap, int Buyers);

    /// <summary>최근 ObserveSeconds 초의 거래 요약. 구간의 앞 절반/뒤 절반 매수금액도 함께 계산 (거래량 증가·감소 판단용)</summary>
    private WinStats Window(TokenState t, DateTime now)
    {
        double win = Math.Max(_cfg.ObserveSeconds, 1);
        var from = now.AddSeconds(-win);
        var mid = now.AddSeconds(-win / 2);
        int buys = 0, sells = 0; double buyVol = 0, sellVol = 0, early = 0, late = 0, firstMc = 0;
        var buyers = new HashSet<string>();
        foreach (var x in t.Trades)
        {
            if (x.T < from) continue;
            if (firstMc <= 0 && x.Mcap > 0) firstMc = x.Mcap;
            if (x.Buy)
            {
                buys++; buyVol += x.Sol;
                if (x.Trader.Length > 0) buyers.Add(x.Trader);
                if (x.T < mid) early += x.Sol; else late += x.Sol;
            }
            else { sells++; sellVol += x.Sol; }
        }
        return new WinStats(buys, sells, buyVol, sellVol, early, late, firstMc, buyers.Count);
    }

    /// <summary>
    /// 진입 조건 검사. 평가 구간 = 최근 ObserveSeconds 초의 거래. 통과하면 빈 목록, 탈락이면 막힌 조건 전부를 돌려줌.
    /// (한 개만 알려주면 첫 조건만 계속 탓하게 되어서, 막힌 조건을 모두 모아서 보여줍니다)
    /// </summary>
    internal List<(string Key, string Detail)> CheckEntry(TokenState t, DateTime now)
    {
        var f = new List<(string Key, string Detail)>();
        var w = Window(t, now);

        if (w.Buys < _cfg.MinBuysInObserve) f.Add(("Too few buys", $"Buys {w.Buys}/{_cfg.MinBuysInObserve}"));
        if (w.Buyers < _cfg.MinUniqueBuyers) f.Add(("Too few buyer wallets", $"Wallets {w.Buyers}/{_cfg.MinUniqueBuyers}"));
        if (_cfg.UseDevFilter && _cfg.SkipIfDevSold && t.DevSold) f.Add(("Developer sold", "Developer has sold"));
        // 시총 범위: 새 토큰과 기존 토큰(스캔)은 각자 따로 설정한 범위를 사용
        var (capMin, capMax) = EntryRange(t);
        if (t.LastMcap <= 0) f.Add(("No mcap data", "No mcap"));
        else if (t.LastMcap > capMax) f.Add(("Mcap too high", $"Mcap {t.LastMcap:0.#}>{capMax:0.#}"));
        if (capMin > 0 && t.LastMcap > 0 && t.LastMcap < capMin)
            f.Add(("Mcap too low", $"Mcap {t.LastMcap:0.#}<{capMin:0.#}"));
        if (_cfg.MinBuySellRatio > 0 && w.BuyVol < w.SellVol * _cfg.MinBuySellRatio)
            f.Add(("Low buy/sell ratio", $"Buy {w.BuyVol:0.##}/sell {w.SellVol:0.##} SOL"));
        if (_cfg.MinBuyVolSol > 0 && w.BuyVol < _cfg.MinBuyVolSol)
            f.Add(("Low buy volume", $"Buy vol {w.BuyVol:0.##}/{_cfg.MinBuyVolSol:0.##} SOL"));
        if (_cfg.MinVolAccel > 0 && !(w.Late > 0 && w.Late >= w.Early * _cfg.MinVolAccel))
            f.Add(("Volume not growing", $"Late {w.Late:0.##}/early {w.Early:0.##} SOL (needs x{_cfg.MinVolAccel:0.#})"));
        if (_cfg.MinMcapGrowthPct > 0)
        {
            double g = w.FirstMcap > 0 && t.LastMcap > 0 ? (t.LastMcap / w.FirstMcap - 1) * 100 : 0;
            if (g < _cfg.MinMcapGrowthPct) f.Add(("Mcap rise too small", $"Rise {g:0.#}%/{_cfg.MinMcapGrowthPct:0.#}%"));
        }
        f.AddRange(HolderFails(t));
        return f;
    }

    // ═══════════════════════ 보유자 조건 ═══════════════════════
    private const double PumpSupply = 1_000_000_000;       // pump.fun 토큰 총 공급량(개)

    /// <summary>원시 단위(소수 6자리)로 온 값이면 토큰 개수로 환산 (공급량보다 큰 값은 원시 단위로 판단)</summary>
    private static double NormTokens(double v) => v > PumpSupply * 1.5 ? v / 1e6 : v;

    /// <summary>거래 메시지로 지갑별 보유 수량을 갱신. newTokenBalance 가 있으면 그 값을, 없으면 거래 수량을 더하고 뺌</summary>
    private void UpdateBalance(TokenState t, JsonElement m, string trader, bool buy)
    {
        if (trader.Length == 0) return;
        double bal;
        if (m.TryGetProperty("newTokenBalance", out _)) bal = NormTokens(Num(m, "newTokenBalance"));
        else
        {
            double amt = NormTokens(Num(m, "tokenAmount"));
            if (amt <= 0) return;
            bal = t.Balances.GetValueOrDefault(trader) + (buy ? amt : -amt);
        }
        t.HasBalanceData = true;
        if (bal >= 1) t.Balances[trader] = bal; else t.Balances.Remove(trader);     // 1개 미만은 보유자로 세지 않음
    }

    private static (int Holders, double TopPct) HolderStats(TokenState t)
    {
        if (t.Balances.Count == 0) return (0, 0);
        return (t.Balances.Count, t.Balances.Values.Max() / PumpSupply * 100);
    }

    /// <summary>보유자 조건 검사. 통과하면 빈 목록. 보유자 정보를 아직 못 받았으면 (조건이 켜져 있을 때) 탈락 처리</summary>
    internal List<(string Key, string Detail)> HolderFails(TokenState t)
    {
        var f = new List<(string Key, string Detail)>();
        if (_cfg.MinHolders <= 0 && _cfg.MaxTopHolderPct <= 0) return f;
        if (!t.HasBalanceData) { f.Add(("No holder data", "No holder data")); return f; }
        var (n, top) = HolderStats(t);
        if (_cfg.MinHolders > 0 && n < _cfg.MinHolders) f.Add(("Too few holders", $"Holders {n}/{_cfg.MinHolders}"));
        if (_cfg.MaxTopHolderPct > 0 && top > _cfg.MaxTopHolderPct) f.Add(("Top wallet too large", $"Top {top:0.#}%>{_cfg.MaxTopHolderPct:0.#}%"));
        return f;
    }

    /// <summary>거래량 기준 청산 사유. 없으면 null. 진입 직후에는 구간이 진입 전 거래로 채워져 있으므로 관찰 시간이 지난 뒤부터 판단</summary>
    internal string? VolumeExitReason(Position p, TokenState t, DateTime now)
    {
        if (_cfg.ExitMinBuySellRatio <= 0 && _cfg.ExitVolDropPct <= 0) return null;
        if ((now - p.EntryTime).TotalSeconds < _cfg.ObserveSeconds) return null;
        var w = Window(t, now);
        if (w.Buys + w.Sells < 3) return null;                  // 거래가 너무 적으면 판단하지 않음 (우연한 쏠림 방지)
        if (_cfg.ExitMinBuySellRatio > 0 && w.BuyVol < w.SellVol * _cfg.ExitMinBuySellRatio) return "Buying weakened";
        if (_cfg.ExitVolDropPct > 0 && w.Early > 0 && w.Late < w.Early * (1 - _cfg.ExitVolDropPct / 100)) return "Volume collapsed";
        return null;
    }

    private void Drop(TokenState t)
    {
        if (t.Pinned) return;                                   // 지정 토큰은 사용자가 해제할 때까지 유지
        _tokens.Remove(t.Mint);
        _ = _feed.UnsubscribeTradesAsync(new[] { t.Mint });
    }

    // ═══════════════════════ 진입 ═══════════════════════
    /// <summary>자동 진입. 신규 매수 중지/동시 보유 한도를 확인한 뒤 OpenPosition 으로 넘김</summary>
    private void TryEnter(TokenState t)
    {
        if (PauseEntries) { Drop(t); return; }
        if (File.Exists(StopFile)) { Log("[Stop] STOP file present, no new buys."); Drop(t); return; }
        if (RiskBlock() is { } rb) { CountReject(rb); Drop(t); return; }
        if (_pos.Count + _pending.Count >= _cfg.MaxOpenPositions) { Drop(t); return; }

        string? err = OpenPosition(t, _cfg.BuySol, false, false, "Buy");
        if (err != null) { Log(err); Drop(t); }
    }

    /// <summary>
    /// 실제 매수 실행 (자동 / 수동 / 하락매수 공통). 호출자가 _lock 을 잡고 있어야 함.
    /// 막히면 사유를 문자열로 돌려주고, 성공적으로 시작되면 null.
    /// </summary>
    private string? OpenPosition(TokenState t, double sol, bool manual, bool tpsl, string label, string copyOf = "")
    {
        if (_pos.ContainsKey(t.Mint) || _pending.Contains(t.Mint)) return "Already held or order pending.";
        if (t.LastMcap <= 0) return "No price yet. Try again after this token has traded once.";
        if (label is "Buy" or "Rebuy") sol = BuyAmountFor(t.LastMcap, sol);   // 자동 매수만 시총 구간별 금액
        if (sol <= 0) return "Invalid buy amount.";
        if (label != "Manual buy")                              // 직접 누른 수동 매수는 허용
        {
            if (_targetHit) return "[Target reached] New buys are stopped.";
            if (_cfg.PlanOnly) return "[Limit only] Other coins are not bought.";
            if (_cfg.ExcludeMayhem && t.Mayhem) return $"[Mayhem excluded] {t.Symbol}";
            if (IsDupName(t.Symbol, t.Name)) return $"[Name blacklist] {t.Symbol}";
            if (!McapAllowed(t.LastMcap)) return $"[Min mcap] {t.Symbol}: below {_cfg.EntryMcapAtLeast:0.#} SOL, not bought.";
            if (IsBanned(t.Mint) && !RebuyAllowed(t)) return $"[No rebuy] {t.Symbol}: already traded.";
        }

        var live = _live;
        if (live == null)
        {
            double entryMc = t.LastMcap * (1 + _cfg.SlipModelPct / 100);
            _pos[t.Mint] = new Position { Mint = t.Mint, Symbol = t.Symbol, EntryMcap = entryMc, SolIn = sol, Manual = manual, TpSl = tpsl, CopyOf = copyOf };
            OnBought?.Invoke(t.Mint, t.Symbol);
            Log($"[Paper {label}] {t.Symbol} ({Short(t.Mint)})  mcap {t.LastMcap:0.0} SOL  {sol:0.###} SOL");
            return null;
        }

        // 실거래
        if (LiveBuyStopped(sol)) return $"[Limit] Buying is stopped.";
        _spentSol += sol;
        _pending.Add(t.Mint);
        string mint = t.Mint, symbol = t.Symbol;
        Log($"[LIVE {label} order] {symbol} ({Short(mint)})  {sol} SOL");
        _ = Task.Run(() => BuyLiveAsync(live, mint, symbol, sol, manual, tpsl, copyOf));
        return null;
    }
    private void RemoveUnlessPinned(string mint)
    {
        if (_tokens.TryGetValue(mint, out var t) && !t.Pinned) _tokens.Remove(mint);
    }

    // ═══════════════════════ 지정 토큰: 감시 고정 / 수동 매수·매도 / 하락 매수 ═══════════════════════
    public TokenInfo? GetTokenInfo(string mint)
    {
        lock (_lock)
        {
            if (!_tokens.TryGetValue(mint, out var t)) return _pos.ContainsKey(mint) ? new TokenInfo(mint, 0, false, true, false) : null;
            return new TokenInfo(t.Symbol, t.LastMcap, t.Pinned, _pos.ContainsKey(mint), t.Dip != null);
        }
    }

    /// <summary>토큰을 지정 감시 목록에 고정 (이미 보고 있으면 그대로 고정, 처음 보는 주소면 거래 구독을 시작)</summary>
    public void Pin(string mint, string symbol = "", bool persist = true)
    {
        lock (_lock)
        {
            if (_tokens.TryGetValue(mint, out var t)) { t.Pinned = true; t.Evaluated = true; }
            else
            {
                _tokens[mint] = new TokenState { Mint = mint, Symbol = symbol.Length > 0 ? symbol : Short(mint), Pinned = true, Evaluated = true };
                _ = _feed.SubscribeTradesAsync(new[] { mint });
                Log($"[Pinned] {Short(mint)} — price appears once a trade arrives.");
            }
            if (persist && !_cfg.PinnedMints.Contains(mint)) _cfg.PinnedMints.Add(mint);
        }
        if (persist) OnPinsChanged?.Invoke();
    }

    /// <summary>고정 해제. 하락 매수 예약도 함께 취소. 보유 중이 아니면 목록에서도 정리</summary>
    public void Unpin(string mint)
    {
        lock (_lock)
        {
            _cfg.PinnedMints.Remove(mint);
            if (_tokens.TryGetValue(mint, out var t))
            {
                t.Pinned = false; t.AutoWatch = false; t.Dip = null;
                if (!_pos.ContainsKey(mint) && !_pending.Contains(mint)) Drop(t);
            }
        }
        OnPinsChanged?.Invoke();
    }

    /// <summary>지정 감시 전체 해제</summary>
    public void UnpinAll()
    {
        string[] all;
        lock (_lock) all = _tokens.Values.Where(x => x.Pinned).Select(x => x.Mint).Union(_cfg.PinnedMints).ToArray();
        foreach (var m in all) Unpin(m);
    }

    /// <summary>수동 매수 (지정한 금액). 성공적으로 시작되면 null, 막히면 사유</summary>
    public string? ManualBuy(string mint, double sol, bool tpsl)
    {
        lock (_lock)
        {
            if (!_tokens.TryGetValue(mint, out var t)) return "Not a watched token. Pin it first.";
            t.Pinned = true; t.Evaluated = true;
            var hf = HolderFails(t);
            if (hf.Count > 0) return "Not bought, holder conditions not met: " + string.Join(" · ", hf.Select(x => x.Detail));
            return OpenPosition(t, sol, true, tpsl, "Manual buy");
        }
    }

    /// <summary>수동 매도 (보유 수량 전부)</summary>
    public string? ManualSell(string mint)
    {
        lock (_lock)
        {
            if (!_pos.TryGetValue(mint, out var p)) return "Not held.";
            if (p.Closing) return "Already closing.";
            double mc = _tokens.TryGetValue(mint, out var t) && t.LastMcap > 0 ? t.LastMcap : p.EntryMcap;
            BeginExit(p, mc, "Sold by hand", DateTime.UtcNow);
            return null;
        }
    }

    /// <summary>하락 시 매수 예약. fromPeak=true: 예약 후 최고 시총 대비 / false: 지금 시총 대비 dropPct% 떨어지면 1회 매수</summary>
    public string? SetDip(string mint, double dropPct, double sol, bool fromPeak, bool tpsl)
    {
        lock (_lock)
        {
            if (!_tokens.TryGetValue(mint, out var t)) return "Not a watched token. Pin it first.";
            if (dropPct <= 0 || dropPct >= 100) return "Drop % must be above 0 and below 100.";
            t.Pinned = true; t.Evaluated = true;
            t.Dip = new DipOrder { DropPct = dropPct, Sol = sol, FromPeak = fromPeak, RefMcap = t.LastMcap, TpSl = tpsl };
            Log($"[Dip buy set] {t.Symbol} ({Short(mint)})  buy {sol:0.###} SOL at -{dropPct:0.#}% from {(fromPeak ? "peak" : "current")}" +
                (t.LastMcap > 0 ? $"  (ref mcap {t.LastMcap:0.0})" : "  (waiting for price)"));
            return null;
        }
    }

    public void CancelDip(string mint)
    {
        lock (_lock)
        {
            if (_tokens.TryGetValue(mint, out var t) && t.Dip != null) { t.Dip = null; Log($"[Dip buy cancelled] {t.Symbol} ({Short(mint)})"); }
        }
    }

    /// <summary>하락 매수 조건 검사 (호출자가 _lock 을 잡고 있어야 함). 조건이 맞으면 예약을 지우고 1회 매수</summary>
    private void CheckDip(TokenState t)
    {
        var d = t.Dip;
        if (d == null || t.LastMcap <= 0) return;
        if (_pos.ContainsKey(t.Mint) || _pending.Contains(t.Mint)) return;     // 보유 중에는 대기

        if (d.RefMcap <= 0) d.RefMcap = t.LastMcap;                            // 예약 때 시세가 없었으면 첫 시세를 기준으로
        else if (d.FromPeak && t.LastMcap > d.RefMcap) d.RefMcap = t.LastMcap; // 고점 갱신

        double drop = (1 - t.LastMcap / d.RefMcap) * 100;
        if (drop < d.DropPct) return;

        var hf = HolderFails(t);
        if (hf.Count > 0)                                                      // 하락 조건은 맞았지만 보유자 조건 미달 → 예약을 유지한 채 대기
        {
            if (!d.BlockedLogged) { d.BlockedLogged = true; Log($"[Dip buy waiting] {t.Symbol}: drop met but holder conditions not ({string.Join(" · ", hf.Select(x => x.Detail))}) — waiting."); }
            return;
        }

        t.Dip = null;                                                          // 1회성: 중복 체결 방지
        if (PauseEntries || File.Exists(StopFile)) { Log($"[Dip buy cancelled] {t.Symbol}: new buys are stopped."); return; }
        if (RiskBlock() is { } rb) { Log($"[Dip buy cancelled] {t.Symbol}: {rb}"); return; }
        if (_cfg.UseDevFilter && _cfg.SkipIfDevSold && t.DevSold) { Log($"[Dip buy cancelled] {t.Symbol}: developer sold, not buying."); return; }

        Log($"[Dip buy triggered] {t.Symbol}  ref {d.RefMcap:0.0} → now {t.LastMcap:0.0} SOL (-{drop:0.#}%)");
        string? err = OpenPosition(t, d.Sol, true, d.TpSl, "Dip buy");
        if (err != null) Log($"[Dip buy failed] {t.Symbol}: {err}");
    }

    // ═══════════════════════ 청산 ═══════════════════════
    private void CheckExit(Position p, TokenState t, DateTime now)
    {
        if (p.Plan || p.Closing || t.LastMcap <= 0) return;
        double pct = (t.LastMcap / p.EntryMcap - 1) * 100;
        double held = (now - p.EntryTime).TotalSeconds;
        string? reason = null;
        if (p.Manual)
        {
            // 사용자가 지정한 포지션: 직접 매도하거나, 켜 둔 경우 익절/손절만 자동 적용 (시간초과·거래량·개발자 매도 청산은 적용 안 함)
            if (!p.TpSl) return;
            if (pct >= _cfg.TakeProfitPct) reason = "Take profit";
            else if (pct <= -_cfg.StopLossPct) reason = "Stop loss";
            else if (TrailingHit(p, t.LastMcap)) reason = "Trailing";
            if (reason != null) BeginExit(p, t.LastMcap, reason, now);
            return;
        }
        if (_cfg.UseProfitFloor && !p.FloorArmed && pct >= Math.Max(_cfg.ProfitArmPct, _cfg.ProfitFloorPct))
        {
            p.FloorArmed = true;
            Log($"[Profit guard] {p.Symbol}  reached {pct:+0.0}% — sells below {_cfg.ProfitFloorPct:0.#}%.");
        }
        if (pct >= _cfg.TakeProfitPct && !Riding(p, now)) reason = "Take profit";
        else if (pct <= -_cfg.StopLossPct) reason = "Stop loss";
        else if (_cfg.UseProfitFloor && p.FloorArmed && pct < _cfg.ProfitFloorPct) reason = "Profit guard";
        else if (TrailingHit(p, t.LastMcap)) reason = "Trailing";
        else if (_cfg.UseDevFilter && _cfg.ExitIfDevSells && t.DevSold) reason = "Developer sale";
        else if (VolumeExitReason(p, t, now) is { } vr) reason = vr;
        else if (!Riding(p, now) && held >= (Breakout ? _cfg.BreakoutMaxHoldSeconds : _cfg.MaxHoldSeconds)) reason = "Time limit";
        if (reason != null) BeginExit(p, t.LastMcap, reason, now);
    }

    private void BeginExit(Position p, double mcap, string reason, DateTime now)
    {
        p.Closing = true;
        double held = (now - p.EntryTime).TotalSeconds;
        var live = _live;
        if (live == null) { FinishTrade(p, mcap, held, reason, "Paper"); return; }

        _ = Task.Run(() => SellLiveAsync(live, p, mcap, held, reason));
    }

    /// <summary>청산 기록 (모의: 수수료·슬리피지 모델 적용 / 실거래: 마지막 시총 기준 추정치)</summary>
    private void FinishTrade(Position p, double lastMcap, double held, string reason, string mode)
    {
        double slip = _cfg.SlipModelPct / 100, fee = _cfg.FeePctPerSide / 100;
        double exitMc = lastMcap * (1 - slip);
        double tokens = p.SolIn * (1 - fee) / p.EntryMcap;                 // 시총 단위로 환산한 보유량
        double proceeds = tokens * exitMc * (1 - fee);
        double pnl = proceeds - p.SolIn;
        var tr = new ClosedTrade(p.Mint, p.Symbol, mode, p.EntryMcap, exitMc, held, reason, p.SolIn, pnl);
        _closed.Add(tr);
        NoteResult(pnl);
        _pos.Remove(p.Mint);
        WriteEntryLog(p, reason, pnl);
        if (p.Plan) { RecordPlanTrade("Sell", p.Symbol, p.Mint, lastMcap, p.SolIn, pnl, reason); EndPlan(p.Mint); }
        AutoWatchWinner(p.Mint, p.Symbol, pnl);
        if (_tokens.TryGetValue(p.Mint, out var t)) { if (!KeepForReentry(t, p, pnl)) Drop(t); }
        Log($"[{mode} closed:{reason}] {p.Symbol}  held {held:0}s  P/L {pnl:+0.0000;-0.0000} SOL ({tr.PnlPct:+0.0;-0.0}%)");
        AppendCsv(tr);
        CheckGuards(p.Mint, p.Symbol, pnl);
        OnClosed?.Invoke(tr);
    }

    private void AppendCsv(ClosedTrade t)
    {
        try
        {
            bool header = !File.Exists(CsvPath);
            using var w = new StreamWriter(CsvPath, true);
            if (header) w.WriteLine("time_utc,mode,mint,symbol,entry_mcap,exit_mcap,hold_sec,reason,sol_in,pnl_sol,pnl_pct");
            var ci = CultureInfo.InvariantCulture;
            w.WriteLine(string.Join(",", DateTime.UtcNow.ToString("s", ci), t.Mode, t.Mint, t.Symbol.Replace(',', ' '),
                t.EntryMcap.ToString("0.###", ci), t.ExitMcap.ToString("0.###", ci), t.HoldSeconds.ToString("0", ci), t.Reason,
                t.SolIn.ToString("0.#####", ci), t.PnlSol.ToString("0.#####", ci), t.PnlPct.ToString("0.##", ci)));
        }
        catch (Exception ex) { Log("[Record failed] " + ex.Message); }
    }

    // ═══════════════════════ 위험 관리 ═══════════════════════
    /// <summary>트레일링 스톱: 수익률이 TrailingActivatePct 이상 올라간 적이 있고, 최고 시총에서 TrailingStopPct 만큼 떨어지면 true</summary>
    private bool TrailingHit(Position p, double cur)
    {
        if (p.PeakMcap < p.EntryMcap) p.PeakMcap = p.EntryMcap;
        if (cur > p.PeakMcap) p.PeakMcap = cur;
        if (_cfg.TrailingStopPct <= 0 || p.PeakMcap <= 0) return false;
        double gainAtPeak = (p.PeakMcap / p.EntryMcap - 1) * 100;
        if (gainAtPeak < _cfg.TrailingActivatePct) return false;
        return (1 - cur / p.PeakMcap) * 100 >= _cfg.TrailingStopPct;
    }

    /// <summary>청산 결과를 기록해서 일일 손실 한도 / 연속 손실 중지 판단에 사용 (호출자가 _lock 을 잡고 있어야 함)</summary>
    private void NoteResult(double pnl)
    {
        RollDay();
        _dayPnl += pnl;
        _consecLoss = pnl < 0 ? _consecLoss + 1 : 0;
        if (_cfg.MaxConsecutiveLosses > 0 && _consecLoss >= _cfg.MaxConsecutiveLosses)
        {
            _pauseUntil = DateTime.UtcNow.AddMinutes(Math.Max(1, _cfg.LossPauseMinutes));
            Log($"[Auto pause] {_consecLoss} losses in a row — no new buys for {Math.Max(1, _cfg.LossPauseMinutes)} min (held positions still managed).");
            _consecLoss = 0;
        }
        if (_cfg.DailyLossLimitSol > 0 && _dayPnl <= -_cfg.DailyLossLimitSol && _dayPnl + pnl > -_cfg.DailyLossLimitSol)
            Log($"[Auto pause] today's P/L {_dayPnl:+0.0000;-0.0000} SOL — loss limit ({_cfg.DailyLossLimitSol} SOL) reached, no new buys today.");
    }

    private void RollDay()
    {
        if (DateTime.Now.Date != _dayKey) { _dayKey = DateTime.Now.Date; _dayPnl = 0; }
    }

    /// <summary>자동 매수를 막아야 하면 그 사유(탈락 통계에 쓰는 짧은 문구), 아니면 null. 수동 매수에는 적용하지 않음</summary>
    private string? RiskBlock()
    {
        RollDay();
        if (_cfg.DailyLossLimitSol > 0 && _dayPnl <= -_cfg.DailyLossLimitSol) return "Daily loss limit reached";
        if (DateTime.UtcNow < _pauseUntil) return "Pausing after losses";
        return null;
    }

    // ═══════════════════════ 지갑 따라하기 ═══════════════════════
    /// <summary>줄바꿈·쉼표·공백으로 구분된 문자열에서 솔라나 주소(32~44자 base58)만 뽑음</summary>
    public static List<string> ParseWallets(string text)
    {
        var list = new List<string>();
        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(text ?? "", "[1-9A-HJ-NP-Za-km-z]{32,44}"))
            if (!list.Contains(m.Value)) list.Add(m.Value);
        return list;
    }

    /// <summary>따라갈 지갑의 거래를 처리 (호출자가 _lock 을 잡고 있어야 함)</summary>
    private void HandleCopy(JsonElement m, string mint, string wallet, string tx, double mc)
    {
        if (!_cfg.CopyEnabled) return;
        double sol = Num(m, "solAmount");

        if (tx == "buy")
        {
            if (sol < _cfg.CopyMinTargetSol) return;                                    // 작은 매수는 무시
            if (_pos.ContainsKey(mint) || _pending.Contains(mint) || _copied.Contains(mint)) return;
            if (mc <= 0) return;
            if (PauseEntries || File.Exists(StopFile)) return;
            if (RiskBlock() is { } rb) { CountReject(rb); return; }
            if (_cfg.CopyMaxMcapSol > 0 && mc > _cfg.CopyMaxMcapSol)
            { Log($"[Copy skipped] {Short(mint)}: mcap {mc:0.#} > limit {_cfg.CopyMaxMcapSol:0.#} SOL"); return; }
            if (_pos.Count + _pending.Count >= _cfg.MaxOpenPositions)
            { Log($"[Copy skipped] {Short(mint)}: max positions ({_cfg.MaxOpenPositions}) reached"); return; }

            bool existed = _tokens.TryGetValue(mint, out var t);
            if (t == null)
            {
                if (_tokens.Count >= _cfg.MaxTrackedTokens) { Log($"[Copy skipped] {Short(mint)}: watch slots full."); return; }
                t = new TokenState { Mint = mint, Symbol = Short(mint), LastMcap = mc, Evaluated = true };
                _tokens[mint] = t;
                _ = _feed.SubscribeTradesAsync(new[] { mint });                         // 이후 시세·거래를 받아서 익절/손절에 사용
            }
            else t.LastMcap = mc;

            _copied.Add(mint);
            Log($"[Copy] {Short(wallet)} bought {sol:0.##} SOL of {t.Symbol} → copying");
            string? err = OpenPosition(t, _cfg.CopyBuySol, true, _cfg.CopyUseTpSl, "Copy buy", wallet);
            if (err != null) { Log("[Copy failed] " + err); if (!existed) Drop(t); }
        }
        else if (tx == "sell")
        {
            if (!_cfg.CopyMirrorSell) return;
            if (!_pos.TryGetValue(mint, out var p) || p.Closing || p.CopyOf != wallet) return;

            // 상대가 판 비율: newTokenBalance 가 있으면 (판 수량 / (판 수량 + 남은 수량)), 없으면 어떤 매도든 따라감
            double amt = NormTokens(Num(m, "tokenAmount"));
            double rem = m.TryGetProperty("newTokenBalance", out _) ? NormTokens(Num(m, "newTokenBalance")) : -1;
            bool exit = rem < 0 || rem < 1 || (amt > 0 && amt / (amt + rem) * 100 >= _cfg.CopyExitSoldPct);
            if (!exit) return;

            double cur = mc > 0 ? mc : (_tokens.TryGetValue(mint, out var tk) && tk.LastMcap > 0 ? tk.LastMcap : p.EntryMcap);
            Log($"[Copy] {Short(wallet)} sold {p.Symbol} → selling too");
            BeginExit(p, cur, "Copy sell", DateTime.UtcNow);
        }
    }

    // ═══════════════════════ 유틸 ═══════════════════════
    public static string Short(string s) => s.Length > 10 ? s[..4] + "…" + s[^4..] : s;

    private static string? Str(JsonElement m, string key) =>
        m.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    private static double Num(JsonElement m, string key)
    {
        if (!m.TryGetProperty(key, out var v)) return 0;
        if (v.ValueKind == JsonValueKind.Number) return v.GetDouble();
        if (v.ValueKind == JsonValueKind.String && double.TryParse(v.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var d)) return d;
        return 0;
    }
}
