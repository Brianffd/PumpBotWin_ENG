namespace PumpBot;

/// <summary>실거래 확인 창 (모양은 LiveConfirmForm.Designer.cs). [예] 를 눌러야 실거래를 시작합니다.</summary>
public partial class LiveConfirmForm : Form
{
    public LiveConfirmForm()
    {
        InitializeComponent();
        ActiveControl = btnCancel;     // Enter 를 잘못 눌러도 시작되지 않도록 기본 선택은 [아니오]
    }

    /// <summary>안내 문구에 들어갈 값을 채웁니다. (문구를 바꾸고 싶으면 여기를 고치세요)</summary>
    public void Configure(string wallet, double buySol, double maxTotalSpendSol, int maxOpenPositions)
    {
        lblMessage.Text =
            "LIVE mode. Real money is used.\n\n" +
            $"Bot wallet: {wallet}\n" +
            $"Per buy {buySol} SOL · run spend limit {maxTotalSpendSol} SOL · max positions {maxOpenPositions}\n\n" +
            "Most new tokens end in a loss. Use only money you can afford to lose.\n" +
            "Start live trading?";
    }
}
