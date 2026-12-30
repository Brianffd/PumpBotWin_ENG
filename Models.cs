namespace PumpBot;

/// <summary>지켜보고 있는 토큰의 상태</summary>
public sealed class TokenState
{
    public string Mint = "";
    public string Name = "";
    public string Symbol = "";
    public string Dev = "";
    public DateTime CreatedAt = DateTime.UtcNow;
    public double DevBuySol;
    public double LastMcap;            // 마지막으로 본 시가총액(SOL) — 가격 대용 (공급량이 고정이라 비례함)
    public int Buys, Sells;
    public double BuyVolSol, SellVolSol;
    public HashSet<string> Buyers = new();
    public bool DevSold;
    public bool Evaluated;             // 진입 조건 검사를 이미 했는지
    public List<TradeTick> Trades = new();   // 최근 거래 기록 (거래량 증가 판단용, 오래된 건 자동 삭제)
    public string LastFail = "";             // 가장 최근 평가에서 탈락한 이유 (화면 표시용)
    public bool Pinned;                      // 사용자가 지정한 토큰: 자동으로 정리되지 않고, 자동 진입 검사도 하지 않음
    public DipOrder? Dip;                    // 하락 시 매수 예약 (없으면 null)
    public Dictionary<string, double> Balances = new();   // 지갑별 보유 수량(토큰). 거래 메시지로 추적 → 보유자 수·최대 보유 비중 계산
    public bool DevZeroAtBuy;                // 개발자 보유 0% 조건으로 산 코인 (개발자 매도 감지 제외)
    public double? DevHeld;                  // 개발자 현재 보유 수량
    public readonly Queue<(DateTime At, double Mcap)> HoldSamples = new();   // 가격 유지 확인용
    public bool Scanned;                     // 새로 생성된 토큰이 아니라, 스캔으로 찾은 '기존 토큰'인지
    public DateTime WatchStart = DateTime.UtcNow;   // 이 봇이 감시를 시작한 시각 (관찰·재평가 시간의 기준. 기존 토큰은 CreatedAt 과 다름)
    public bool HasBalanceData;              // 거래 메시지에서 수량 정보를 한 번이라도 받았는지
    public double RefMcap;                   // 상승 돌파 기준가 (처음 조회한 값, 재진입 때는 직전 매수가)
    public int Entries;                      // 상승 돌파로 매수한 횟수
    public DateTime SafetyAt;
    public bool SafetyChecking;
    public double? Top10Pct, DevSoldPct;
    public string EntryInfo = "";            // 진입 당시 데이터 (entries.csv)
    public bool Mayhem;                      // 메이햄 모드 코인
    public bool AutoWatch;                   // 수익이 나서 자동 등록한 지정 감시 토큰
    public double StaleMcap;                 // 마지막으로 의미 있게 움직였을 때의 시총
    public DateTime StaleAt;
    public double RebuyBelow;                // 0 보다 크면: 시총이 이 값 이하일 때 재매수 (수익 청산 뒤)
    public readonly List<double> Closes = new();   // RSI 계산용 봉 종가
    public long Candle;                      // 마지막 봉 번호
    public double? Rsi, PrevRsi;             // 현재 / 직전 조회의 RSI
}

/// <summary>하락 시 매수 예약 (한 번 체결되면 사라지는 1회성 주문)</summary>
/// <remarks>RefMcap: FromPeak 이면 예약 이후 본 최고 시총(계속 갱신), 아니면 예약 시점 시총(고정)</remarks>
public sealed class DipOrder
{
    public double DropPct;
    public double Sol;
    public bool FromPeak = true;
    public double RefMcap;
    public bool TpSl;                  // 체결 후 익절/손절 자동 적용 여부
    public bool BlockedLogged;         // 보유자 조건 미달 안내를 이미 로그에 남겼는지 (중복 로그 방지)
}

/// <summary>거래 한 건 (최근 N초 거래량·매수 지갑 계산용)</summary>
public readonly record struct TradeTick(DateTime T, double Sol, bool Buy, string Trader, double Mcap);

/// <summary>보유 중인 포지션</summary>
public sealed class Position
{
    public string Mint = "";
    public string Symbol = "";
    public DateTime EntryTime = DateTime.UtcNow;
    public double EntryMcap;           // 진입 시 시총(슬리피지 반영)
    public double SolIn;
    public bool Closing;               // 청산 주문 진행 중
    public bool Plan;                  // 지정가 분할매매 포지션 (자동 청산 조건을 적용하지 않음)
    public bool Manual;                // 사용자가 지정해서 연 포지션 (수동 매수 / 하락 매수)
    public double PeakMcap;            // 진입 후 최고 시총 (트레일링 스톱용)
    public double StaleMcap;           // 가격 정체 판단 기준
    public bool FloorArmed;            // 수익 지키기 감시 시작
    public double PeakSinceBuy;        // 지정가: 첫 매수 이후 최고 시총
    public bool BrokeOut;              // 지정가: 목표를 돌파해 매도 보류 중
    public double TrailPeak;           // 지정가: 마지막 매수 이후 최고 시총 (고점 대비 하락 계산)
    public double PeakRet;             // 지정가: 매수 후 최고 수익률(%)
    public bool Riding;                // 상승 지켜보기 중
    public double RidePeak;            // 지켜보기 고점
    public DateTime RideQuoteAt;
    public int Holders, HoldersPeak;   // 현재 / 매수 후 최대 보유자 수
    public DateTime HoldersAt;
    public DateTime StaleAt;
    public string CopyOf = "";          // 따라하기로 연 포지션이면 따라간 지갑 주소
    public bool TpSl;                  // Manual 일 때: 익절/손절을 자동 적용할지 (false 면 직접 매도할 때까지 보유)
}

/// <summary>끝난 거래 기록</summary>
public sealed record ClosedTrade(string Mint, string Symbol, string Mode, double EntryMcap, double ExitMcap,
                                 double HoldSeconds, string Reason, double SolIn, double PnlSol)
{
    public double PnlPct => SolIn > 0 ? PnlSol / SolIn * 100 : 0;
}
