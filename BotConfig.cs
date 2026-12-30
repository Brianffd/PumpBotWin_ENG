using System.Text.Json;

namespace PumpBot;

/// <summary>봇 설정. 처음 실행하면 botconfig.json 이 만들어지니, 거기서 값을 고치면 됩니다.</summary>
public sealed class BotConfig
{
    // ── 감시 대상 (둘 다 켜도 됨) ──
    public bool WatchNewTokens { get; set; } = true;       // 새로 생성되는 토큰 감시 (아래 '진입 조건'의 시총 범위 사용)
    public bool WatchExistingTokens { get; set; } = false; // 이미 존재하는 토큰 감시 (pump.fun 목록을 주기적으로 조회, 아래 시총 범위 사용)
    public double ExistMinMcapSol { get; set; } = 50;      // [기존 토큰] 감시·진입할 최소 시총(SOL)
    public double ExistMaxMcapSol { get; set; } = 300;     // [기존 토큰] 감시·진입할 최대 시총(SOL)
    public int ScanIntervalSec { get; set; } = 15;         // [기존 토큰] 목록 조회 간격(초)
    public int ScanPages { get; set; } = 2;                // [기존 토큰] 한 번에 가져올 페이지 수 (페이지당 50개)
    public string ScanSort { get; set; } = "market_cap";   // [기존 토큰] 정렬: market_cap | last_trade_timestamp | created_timestamp

    // ── 진입 조건 (토큰 생성 직후 관찰 → 조건 맞으면 매수) ──
    public double MinDevBuySol { get; set; } = 0.5;        // 개발자 최초 매수 최소(SOL)
    public double MaxDevBuySol { get; set; } = 5.0;        // 개발자 최초 매수 최대(SOL) — 너무 크면 물량 독점 위험
    public int ObserveSeconds { get; set; } = 8;           // 생성 후 이 시간 동안 거래를 지켜봄
    public int MinBuysInObserve { get; set; } = 5;         // 관찰 시간 중 최소 매수 횟수
    public int MinUniqueBuyers { get; set; } = 4;          // 관찰 시간 중 최소 서로 다른 매수 지갑 수
    public double MaxEntryMarketCapSol { get; set; } = 60; // 이보다 시총(SOL)이 크면 진입 안 함 (상한)
    public double MinEntryMarketCapSol { get; set; } = 0;  // 이보다 시총(SOL)이 작으면 진입 안 함 (하한, 0 = 사용 안 함)
    public bool UseDevFilter { get; set; } = true;         // false = 개발자 매수/매도는 보지 않고 거래량 흐름만으로 판단
    public bool SkipIfDevSold { get; set; } = true;        // 개발자가 이미 팔았으면 진입 안 함

    // ── 진입 조건: 거래량·흐름  (0 = 그 조건을 쓰지 않음). 평가 구간 = 최근 ObserveSeconds 초 ──
    public int WatchSeconds { get; set; } = 0;             // 관찰 후에도 생성 후 이 시간(초)까지 계속 재평가 (0 = 관찰 끝에 1회만)
    public double MinBuyVolSol { get; set; } = 0;          // 구간 내 매수 거래량 최소(SOL)
    public double MinVolAccel { get; set; } = 0;           // 거래량 증가: (구간 뒤 절반 매수금액) / (앞 절반 매수금액) 최소 배수
    public double MinBuySellRatio { get; set; } = 1.0;     // 매수금액 / 매도금액 최소 비율 (1.0 = 매도가 더 많으면 제외)
    public double MinMcapGrowthPct { get; set; } = 0;      // 구간 내 시총 상승률 최소(%)

    // ── 청산 조건: 거래량 (0 = 사용 안 함). 진입 후 '관찰 시간' 초가 지난 뒤부터, 최근 '관찰 시간' 초 거래로 판단 ──
    public double ExitMinBuySellRatio { get; set; } = 0;   // 매수금액/매도금액이 이 값 미만이면 청산 (매수세 약화)
    public double ExitVolDropPct { get; set; } = 0;        // 매수 거래량이 앞 절반 대비 이 % 이상 줄면 청산 (거래량 급감)

    // ── 상승 돌파 진입 (모의매매 전용). 켜면 위의 '관찰·거래량' 조건 대신 가격만 보고 매수 ──
    public bool BreakoutEntry { get; set; } = true;        // false = 기존 방식
    public double BreakoutPct { get; set; } = 5;           // 기준가보다 이 % 이상 오르면 매수
    public double BreakoutMaxChasePct { get; set; } = 30;  // 이 % 넘게 이미 올랐으면 추격 매수 안 함 (0 = 제한 없음)
    public int BreakoutWindowSeconds { get; set; } = 180;  // 이 시간 동안 안 오르면 감시 해제
    public int BreakoutMaxHoldSeconds { get; set; } = 600; // 이 방식의 최대 보유 시간(초)
    public int BreakoutMaxEntries { get; set; } = 3;       // 같은 토큰 최대 매수 횟수 (재진입 포함)
    public int BreakoutSlots { get; set; } = 80;           // 동시에 가격을 볼 토큰 수 (최대 100)
    public string RpcUrl { get; set; } = "https://api.mainnet-beta.solana.com";   // 설정 탭의 RPC 주소를 사용

    // ── 목표 수익 자동정지 · 손실 코인 재매수 금지 ──
    public double TargetReturnPct { get; set; } = 20;      // 실현 수익률이 이 % 이상이면 청산 후 정지 + 알림음 (0 = 끔)
    public double BaseCapitalSol { get; set; } = 0;        // 수익률 계산 기준 자금 (0 = 1회 매수금액 × 동시 보유 한도)
    public bool BlockLossRebuy { get; set; } = false;        // 손실로 끝난 코인은 다시 자동 매수하지 않음

    // ── RSI (상승 돌파 방식에서 사용, 모의매매 전용) ──
    public bool UseRsiBuy { get; set; } = true;            // 상승 돌파 + RSI 범위 확인
    public bool UseRsiRebound { get; set; } = false;       // 과매도 반등 매수 (켜면 상승 돌파 대신 사용)
    public bool UseRsiSell { get; set; } = true;           // RSI 매도 사용
    public int RsiPeriod { get; set; } = 14;               // RSI 기간 (봉 개수)
    public int RsiCandleSeconds { get; set; } = 5;         // 봉 1개의 길이(초). 가격을 약 2초마다 읽으므로 4 이상 권장
    public double RsiBuyMin { get; set; } = 50;            // 모드1: RSI 가 이 범위일 때만 매수
    public double RsiBuyMax { get; set; } = 80;
    public double RsiOversold { get; set; } = 30;          // 모드2: RSI 가 이 값 아래에서 위로 올라오면 매수
    public double RsiSellLevel { get; set; } = 70;         // RSI 가 이 값 위에서 아래로 꺾이면 매도

    // ── 수익 코인 재매수 ──
    public bool BlockWinRebuy { get; set; } = false;         // 수익으로 끝난 코인은 다시 자동 매수하지 않음
    public bool RebuyWinBelow { get; set; } = true;        // 예외: 직전 진입가보다 아래로 내려오면 재매수 (모의·상승 돌파 방식)
    public double RebuyWinBelowPct { get; set; } = 10;     // 진입가보다 이 % 이상 낮으면 재매수
    public int RebuyWaitSeconds { get; set; } = 600;       // 재매수 가격을 기다리는 시간(초)

    // ── 추가 조건 ──
    public bool UseStaleSell { get; set; } = true;         // 보유 중 가격 변동이 없으면 매도
    public int StaleSellSeconds { get; set; } = 60;
    public bool UseStaleRemove { get; set; } = true;       // 감시 중 가격 변동이 없으면 감시에서 제외
    public int StaleRemoveSeconds { get; set; } = 60;
    public double StaleChangePct { get; set; } = 0.5;      // 이 % 이하의 움직임은 '변동 없음'
    public bool UseMinEntryMcap { get; set; } = false;     // 진입 시총이 아래 값 이상일 때만 자동 매수
    public double EntryMcapAtLeast { get; set; } = 40;     // SOL
    public bool UseTargetReturn { get; set; } = true;      // 목표 수익률 자동정지 사용
    public bool AutoWatchWinners { get; set; } = false;    // 수익 난 코인을 지정 감시에 자동 등록

    // ── 알림음 ──
    public bool SoundOnBuy { get; set; } = true;
    public bool SoundOnSell { get; set; } = true;

    public bool OpenChartOnBuy { get; set; } = false;      // 매수하면 pump.fun 차트창 자동으로 열기

    // ── 시총 구간별 매수 금액 (자동 매수) ──
    public bool UseTierBuy { get; set; } = false;
    public double Tier1Mcap { get; set; } = 40;            // 시총(SOL)이 이 값 이상이면
    public double Tier1BuySol { get; set; } = 0.015;       // 이 금액으로 매수
    public double Tier2Mcap { get; set; } = 50;
    public double Tier2BuySol { get; set; } = 0.01;

    public bool LiveBreakout { get; set; } = false;        // 실거래에도 상승 돌파 방식 사용 (직접 켜야 함)

    public bool ExcludeMayhem { get; set; } = false;       // 메이햄 코인은 자동 매수하지 않음

    public bool UseUsdRange { get; set; } = false;         // 진입 시총 범위를 달러 K·M 로 지정
    public string UsdMinMcap { get; set; } = "5K";
    public string UsdMaxMcap { get; set; } = "20K";

    // ── 상승 지켜보기 매도 ──
    public bool UseRideSell { get; set; } = false;
    public double RideStartPct { get; set; } = 5;          // 매수가보다 이 % 오르면 지켜보기 시작
    public double RidePriceDropPct { get; set; } = 7;      // 고점 대비 가격 하락 %
    public int RideHolderDrop { get; set; } = 2;           // 최대치 대비 보유자 감소 수
    public double RideMaxDropPct { get; set; } = 20;       // 이만큼 급락하면 보유자와 무관하게 매도
    public bool RideSellEither { get; set; } = false;      // true = 가격·보유자 중 하나만 줄어도 매도

    // ── 수익 지키기 ──
    public bool UseProfitFloor { get; set; } = false;
    public double ProfitArmPct { get; set; } = 15;         // 수익률이 이 % 에 닿은 뒤부터 감시
    public double ProfitFloorPct { get; set; } = 8;        // 수익률이 이 % 보다 작아지면 매도

    public bool UseDupNameBlock { get; set; } = false;     // 같은 이름·티커가 2개 이상이면 블랙리스트

    public bool OpenChartInEdge { get; set; } = false;     // pump.fun 을 내장 창 대신 MS Edge 로 열기

    // ── 밈코인 위험 필터 ──
    public bool UseTopHolderFilter { get; set; } = false;
    public double MaxTop10Pct { get; set; } = 30;          // 상위 10개 지갑 비중이 이 % 를 넘으면 안 삼
    public bool UseDevSellFilter { get; set; } = false;    // 개발자가 판 코인은 안 삼
    public bool UseDevSellExit { get; set; } = false;      // 보유 중 개발자가 팔면 매도
    public double DevSoldPctLimit { get; set; } = 20;      // 개발자 물량이 이 % 이상 줄면 '매도'로 봄

    public bool UseRealtime { get; set; } = true;          // RPC WebSocket 으로 가격을 실시간 구독

    // ── 추가 진입 조건 ──
    public bool DropBelowMin { get; set; } = false;        // 최소 진입 시총 미만은 감시에서 제외
    public int DropBelowMinSeconds { get; set; } = 60;     // 감시 시작 후 이 시간은 기다림 (0 = 즉시 제외)
    public bool UseDevZeroOnly { get; set; } = false;      // 개발자 보유 0% 인 코인만 매수
    public bool UseAgeHold { get; set; } = false;          // 생성 후 시간 + 가격 유지 매수 (상승 돌파 대신)
    public int MinAgeSeconds { get; set; } = 300;
    public int HoldSeconds { get; set; } = 60;
    public double HoldRangePct { get; set; } = 10;         // 유지 구간의 (최고/최저 - 1) 이 이 % 이하

    public bool PlanOnly { get; set; } = false;            // 지정가 전용: 다른 코인 감시·자동 매수 정지

    // ── 지정가 새 줄 기본값 ──
    public double PlanDefTargetPct { get; set; } = 50;
    public double PlanDefStopPct { get; set; } = 20;
    public double PlanDefTrailPct { get; set; } = 15;
    public double PlanDefSol { get; set; } = 0.02;
    public double PlanDefBuyBelowPct { get; set; } = 10;   // 매수가 = 현재가보다 이 % 아래

    // ── 주문 ──
    public double BuySol { get; set; } = 0.02;             // 1회 매수 금액(SOL)  ※ 실거래는 아주 작게 시작
    public double SlippagePct { get; set; } = 10;          // 실거래 주문 슬리피지(%)
    public double PriorityFeeSol { get; set; } = 0.0005;   // 실거래 우선순위 수수료(SOL)

    // ── 청산 ──
    public double TakeProfitPct { get; set; } = 30;        // 익절(%)
    public double StopLossPct { get; set; } = 15;          // 손절(%)
    public int MaxHoldSeconds { get; set; } = 60;          // 최대 보유 시간(초)
    public bool ExitIfDevSells { get; set; } = true;       // 개발자가 팔면 즉시 청산

    // ── 한도 ──
    public int MaxOpenPositions { get; set; } = 3;         // 동시에 보유할 수 있는 종목 수
    public int MaxTrackedTokens { get; set; } = 150;       // 동시에 지켜보는 토큰 수 상한
    public double MaxTotalSpendSol { get; set; } = 0.2;    // [실거래] 이번 실행 동안 쓸 수 있는 총 금액 상한(SOL)

    // ── 모의매매 비용 모델 ──
    public double FeePctPerSide { get; set; } = 1.5;       // 편도 수수료(%) — 본딩커브 1% + 서드파티 0.5% 가정
    public double SlipModelPct { get; set; } = 1.0;        // 편도 슬리피지(%) 가정

    // ── 보유자 조건 (0 = 사용 안 함). 자동 매수 / 수동 매수 / 하락 매수 모두 이 조건을 통과한 토큰만 거래 ──
    public int MinHolders { get; set; } = 0;               // 보유자(지갑) 수 최소
    public double MaxTopHolderPct { get; set; } = 0;       // 최대 보유 지갑 1개의 비중(%) 상한 (공급량 10억 개 기준)

    // ── 지갑 따라하기 ──
    public bool CopyEnabled { get; set; } = false;         // 아래 지갑들이 pump.fun 토큰을 사고팔면 같이 사고판다
    public string CopyWallets { get; set; } = "";          // 따라할 지갑 주소 (줄바꿈·쉼표로 구분)
    public double CopyBuySol { get; set; } = 0.02;         // 따라 살 때 1회 금액(SOL)
    public double CopyMinTargetSol { get; set; } = 0.5;    // 상대의 매수 금액이 이보다 작으면 무시
    public double CopyMaxMcapSol { get; set; } = 0;        // 상대가 살 때 시총이 이보다 크면 무시 (0 = 사용 안 함)
    public bool CopyUseTpSl { get; set; } = true;          // 따라 산 포지션에 익절/손절도 적용
    public bool CopyMirrorSell { get; set; } = true;       // 상대가 팔면 같이 팔기
    public double CopyExitSoldPct { get; set; } = 50;      // 상대가 보유분의 이 비율(%) 이상 팔면 같이 매도

    // ── 위험 관리 (0 = 사용 안 함) ──
    public double TrailingStopPct { get; set; } = 0;       // 트레일링 스톱: 최고점 대비 이만큼(%) 떨어지면 매도
    public double TrailingActivatePct { get; set; } = 20;  // 수익률이 이 값(%) 이상 올라간 적이 있어야 트레일링 시작
    public double DailyLossLimitSol { get; set; } = 0;     // 오늘(이번 실행) 누적 손실이 이 값(SOL)에 닿으면 신규 매수 중지
    public int MaxConsecutiveLosses { get; set; } = 0;     // 연속 손실이 이 횟수에 닿으면 잠시 신규 매수 중지
    public int LossPauseMinutes { get; set; } = 30;        // 연속 손실로 쉬는 시간(분)

    // ── 지정 감시 목록 (재시작해도 유지) ──
    public List<string> PinnedMints { get; set; } = new();

    // ── 지정 토큰 / 화면 ──
    public double ManualBuySol { get; set; } = 0.02;       // 대시보드 [매수] 버튼의 금액(SOL)
    public double DipBuyPct { get; set; } = 15;            // 하락 매수 예약 창의 기본 하락률(%)
    public bool OpenOnClick { get; set; } = true;          // 목록에서 토큰을 클릭하면 pump.fun 창을 엽니다 (botconfig.json 에서 false 로 끌 수 있음)

    [System.Text.Json.Serialization.JsonIgnore]
    public bool Live { get; set; }

    public void Save(string path)
    {
        var opt = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(path, JsonSerializer.Serialize(this, opt));
    }

    public static BotConfig Load(string path)
    {
        var opt = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, WriteIndented = true };
        if (File.Exists(path))
        {
            try { return JsonSerializer.Deserialize<BotConfig>(File.ReadAllText(path), opt) ?? new BotConfig(); }
            catch { /* 읽기 실패 시 기본값 */ }
        }
        var def = new BotConfig();
        try { File.WriteAllText(path, JsonSerializer.Serialize(def, opt)); } catch { }
        return def;
    }
}
