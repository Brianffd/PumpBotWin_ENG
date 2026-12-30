#nullable disable
namespace PumpBot
{
    partial class MainForm
    {
        /// <summary>필수 디자이너 변수입니다.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>사용 중인 모든 리소스를 정리합니다.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// Visual Studio 의 [디자인] 보기에서 편집하세요. 이 메서드를 손으로 고쳐도 되지만,
        /// 모양이 깨질 수 있으니 가급적 디자이너에서 수정하는 것을 권장합니다.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            tmrRefresh = new System.Windows.Forms.Timer(components);
            ctxList = new ContextMenuStrip(components);
            miCopyMint = new ToolStripMenuItem();
            miVerifyMint = new ToolStripMenuItem();
            sepMenu1 = new ToolStripSeparator();
            miPump = new ToolStripMenuItem();
            miPin = new ToolStripMenuItem();
            sepMenu2 = new ToolStripSeparator();
            miBuy = new ToolStripMenuItem();
            miSell = new ToolStripMenuItem();
            miDip = new ToolStripMenuItem();
            miDipCancel = new ToolStripMenuItem();
            tabs = new TabControl();
            tabDash = new TabPage();
            tblDash = new TableLayoutPanel();
            lblCapPos = new Label();
            lvPos = new BufferedListView();
            lvPosColSymbol = new ColumnHeader();
            lvPosColMint = new ColumnHeader();
            lvPosColHeld = new ColumnHeader();
            lvPosColEntryMcap = new ColumnHeader();
            lvPosColMcap = new ColumnHeader();
            lvPosColPnlPct = new ColumnHeader();
            lvPosColSolIn = new ColumnHeader();
            lvPosColState = new ColumnHeader();
            lblCapTok = new Label();
            lvTok = new BufferedListView();
            lvTokColSymbol = new ColumnHeader();
            lvTokColMint = new ColumnHeader();
            lvTokColAge = new ColumnHeader();
            lvTokColMcap = new ColumnHeader();
            lvTokColBuys = new ColumnHeader();
            lvTokColSells = new ColumnHeader();
            lvTokColBuyers = new ColumnHeader();
            lvTokColHolders = new ColumnHeader();
            lvTokColTopPct = new ColumnHeader();
            lvTokColState = new ColumnHeader();
            lblCapClosed = new Label();
            lvClosed = new BufferedListView();
            lvClosedColSymbol = new ColumnHeader();
            lvClosedColMode = new ColumnHeader();
            lvClosedColReason = new ColumnHeader();
            lvClosedColHeld = new ColumnHeader();
            lvClosedColEntryMcap = new ColumnHeader();
            lvClosedColExitMcap = new ColumnHeader();
            lvClosedColPnlSol = new ColumnHeader();
            lvClosedColPnlPct = new ColumnHeader();
            pnlManual = new FlowLayoutPanel();
            lblSel = new Label();
            lblManualSol = new Label();
            nudManualSol = new NumericUpDown();
            chkManualTpSl = new CheckBox();
            btnManualBuy = new Button();
            btnManualSell = new Button();
            pnlAddWatch = new FlowLayoutPanel();
            lblAddMint = new Label();
            txtAddMint = new TextBox();
            btnAddMint = new Button();
            btnUnpinAll = new Button();
            tabSettings = new TabPage();
            flowSettings = new FlowLayoutPanel();
            grpSource = new GroupBox();
            tblSource = new TableLayoutPanel();
            chkWatchNewTokens = new CheckBox();
            chkWatchExistingTokens = new CheckBox();
            lblExistMinMcapSol = new Label();
            nudExistMinMcapSol = new NumericUpDown();
            lblExistMaxMcapSol = new Label();
            nudExistMaxMcapSol = new NumericUpDown();
            lblScanIntervalSec = new Label();
            nudScanIntervalSec = new NumericUpDown();
            lblSourceNote = new Label();
            grpEntry = new GroupBox();
            tblEntry = new TableLayoutPanel();
            lblMinDevBuySol = new Label();
            nudMinDevBuySol = new NumericUpDown();
            lblMaxDevBuySol = new Label();
            nudMaxDevBuySol = new NumericUpDown();
            lblObserveSeconds = new Label();
            nudObserveSeconds = new NumericUpDown();
            lblMinBuysInObserve = new Label();
            nudMinBuysInObserve = new NumericUpDown();
            lblMinUniqueBuyers = new Label();
            nudMinUniqueBuyers = new NumericUpDown();
            lblMaxEntryMarketCapSol = new Label();
            nudMaxEntryMarketCapSol = new NumericUpDown();
            lblMinEntryMarketCapSol = new Label();
            nudMinEntryMarketCapSol = new NumericUpDown();
            grpVolume = new GroupBox();
            tblVolume = new TableLayoutPanel();
            lblWatchSeconds = new Label();
            nudWatchSeconds = new NumericUpDown();
            lblMinBuyVolSol = new Label();
            nudMinBuyVolSol = new NumericUpDown();
            lblMinVolAccel = new Label();
            nudMinVolAccel = new NumericUpDown();
            lblMinBuySellRatio = new Label();
            nudMinBuySellRatio = new NumericUpDown();
            lblMinMcapGrowthPct = new Label();
            nudMinMcapGrowthPct = new NumericUpDown();
            grpOrder = new GroupBox();
            tblOrder = new TableLayoutPanel();
            lblBuySol = new Label();
            nudBuySol = new NumericUpDown();
            lblSlippagePct = new Label();
            nudSlippagePct = new NumericUpDown();
            lblPriorityFeeSol = new Label();
            nudPriorityFeeSol = new NumericUpDown();
            grpExit = new GroupBox();
            tblExit = new TableLayoutPanel();
            lblTakeProfitPct = new Label();
            nudTakeProfitPct = new NumericUpDown();
            lblStopLossPct = new Label();
            nudStopLossPct = new NumericUpDown();
            lblMaxHoldSeconds = new Label();
            nudMaxHoldSeconds = new NumericUpDown();
            lblExitMinBuySellRatio = new Label();
            nudExitMinBuySellRatio = new NumericUpDown();
            lblExitVolDropPct = new Label();
            nudExitVolDropPct = new NumericUpDown();
            grpLimit = new GroupBox();
            tblLimit = new TableLayoutPanel();
            lblMaxOpenPositions = new Label();
            nudMaxOpenPositions = new NumericUpDown();
            lblMaxTrackedTokens = new Label();
            nudMaxTrackedTokens = new NumericUpDown();
            lblMaxTotalSpendSol = new Label();
            nudMaxTotalSpendSol = new NumericUpDown();
            grpSim = new GroupBox();
            tblSim = new TableLayoutPanel();
            lblFeePctPerSide = new Label();
            nudFeePctPerSide = new NumericUpDown();
            lblSlipModelPct = new Label();
            nudSlipModelPct = new NumericUpDown();
            grpHolders = new GroupBox();
            tblHolders = new TableLayoutPanel();
            lblMinHolders = new Label();
            nudMinHolders = new NumericUpDown();
            lblMaxTopHolderPct = new Label();
            nudMaxTopHolderPct = new NumericUpDown();
            lblHolderNote = new Label();
            grpCopy = new GroupBox();
            tblCopy = new TableLayoutPanel();
            chkCopyEnabled = new CheckBox();
            lblCopyWallets = new Label();
            txtCopyWallets = new TextBox();
            lblCopyBuySol = new Label();
            nudCopyBuySol = new NumericUpDown();
            lblCopyMinTargetSol = new Label();
            nudCopyMinTargetSol = new NumericUpDown();
            lblCopyMaxMcapSol = new Label();
            nudCopyMaxMcapSol = new NumericUpDown();
            lblCopyExitSoldPct = new Label();
            nudCopyExitSoldPct = new NumericUpDown();
            chkCopyUseTpSl = new CheckBox();
            chkCopyMirrorSell = new CheckBox();
            lblCopyNote = new Label();
            grpRisk = new GroupBox();
            tblRisk = new TableLayoutPanel();
            lblTrailingStopPct = new Label();
            nudTrailingStopPct = new NumericUpDown();
            lblTrailingActivatePct = new Label();
            nudTrailingActivatePct = new NumericUpDown();
            lblDailyLossLimitSol = new Label();
            nudDailyLossLimitSol = new NumericUpDown();
            lblMaxConsecutiveLosses = new Label();
            nudMaxConsecutiveLosses = new NumericUpDown();
            lblLossPauseMinutes = new Label();
            nudLossPauseMinutes = new NumericUpDown();
            lblRiskNote = new Label();
            grpOptions = new GroupBox();
            flowOptions = new FlowLayoutPanel();
            chkUseDevFilter = new CheckBox();
            chkSkipIfDevSold = new CheckBox();
            chkExitIfDevSells = new CheckBox();
            grpLive = new GroupBox();
            tblLive = new TableLayoutPanel();
            lblKey = new Label();
            txtKey = new TextBox();
            lblRpc = new Label();
            txtRpc = new TextBox();
            lblLiveNote = new Label();
            flowSaveButtons = new FlowLayoutPanel();
            btnSave = new Button();
            btnReset = new Button();
            btnPresetVolume = new Button();
            tabCa = new TabPage();
            tblCa = new TableLayoutPanel();
            flowCaInput = new FlowLayoutPanel();
            lblCaTitle = new Label();
            txtCa = new TextBox();
            btnCaPaste = new Button();
            btnCaVerify = new Button();
            lblCaHelp = new Label();
            lblCaVerdict = new Label();
            lblCaDetail = new Label();
            lvCa = new BufferedListView();
            lvCaColName = new ColumnHeader();
            lvCaColValue = new ColumnHeader();
            lvCaColLevel = new ColumnHeader();
            lvCaColNote = new ColumnHeader();
            flowCaButtons = new FlowLayoutPanel();
            btnCaSolscan = new Button();
            btnCaPump = new Button();
            btnCaCopy = new Button();
            btnCaPin = new Button();
            lblCaWarn = new Label();
            tabLog = new TabPage();
            txtLog = new TextBox();
            flowLogButtons = new FlowLayoutPanel();
            btnClearLog = new Button();
            btnCsv = new Button();
            chkDump = new CheckBox();
            tblTop = new TableLayoutPanel();
            flowBar = new FlowLayoutPanel();
            rbPaper = new RadioButton();
            rbLive = new RadioButton();
            btnStart = new Button();
            btnStop = new Button();
            btnCloseAll = new Button();
            chkPause = new CheckBox();
            lblMode = new Label();
            picLink = new PictureBox();
            statusStrip = new StatusStrip();
            stConn = new ToolStripStatusLabel();
            stCounts = new ToolStripStatusLabel();
            stPnl = new ToolStripStatusLabel();
            ctxList.SuspendLayout();
            tabs.SuspendLayout();
            tabDash.SuspendLayout();
            tblDash.SuspendLayout();
            pnlManual.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudManualSol).BeginInit();
            pnlAddWatch.SuspendLayout();
            tabSettings.SuspendLayout();
            flowSettings.SuspendLayout();
            grpSource.SuspendLayout();
            tblSource.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudExistMinMcapSol).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudExistMaxMcapSol).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudScanIntervalSec).BeginInit();
            grpEntry.SuspendLayout();
            tblEntry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMinDevBuySol).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxDevBuySol).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudObserveSeconds).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMinBuysInObserve).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMinUniqueBuyers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxEntryMarketCapSol).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMinEntryMarketCapSol).BeginInit();
            grpVolume.SuspendLayout();
            tblVolume.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudWatchSeconds).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMinBuyVolSol).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMinVolAccel).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMinBuySellRatio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMinMcapGrowthPct).BeginInit();
            grpOrder.SuspendLayout();
            tblOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudBuySol).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSlippagePct).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPriorityFeeSol).BeginInit();
            grpExit.SuspendLayout();
            tblExit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudTakeProfitPct).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStopLossPct).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxHoldSeconds).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudExitMinBuySellRatio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudExitVolDropPct).BeginInit();
            grpLimit.SuspendLayout();
            tblLimit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMaxOpenPositions).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxTrackedTokens).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxTotalSpendSol).BeginInit();
            grpSim.SuspendLayout();
            tblSim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudFeePctPerSide).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSlipModelPct).BeginInit();
            grpHolders.SuspendLayout();
            tblHolders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMinHolders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxTopHolderPct).BeginInit();
            grpCopy.SuspendLayout();
            tblCopy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCopyBuySol).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCopyMinTargetSol).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCopyMaxMcapSol).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCopyExitSoldPct).BeginInit();
            grpRisk.SuspendLayout();
            tblRisk.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudTrailingStopPct).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTrailingActivatePct).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDailyLossLimitSol).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxConsecutiveLosses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudLossPauseMinutes).BeginInit();
            grpOptions.SuspendLayout();
            flowOptions.SuspendLayout();
            grpLive.SuspendLayout();
            tblLive.SuspendLayout();
            flowSaveButtons.SuspendLayout();
            tabCa.SuspendLayout();
            tblCa.SuspendLayout();
            flowCaInput.SuspendLayout();
            flowCaButtons.SuspendLayout();
            tabLog.SuspendLayout();
            flowLogButtons.SuspendLayout();
            tblTop.SuspendLayout();
            flowBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLink).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // tmrRefresh
            // 
            tmrRefresh.Interval = 1000;
            tmrRefresh.Tick += tmrManual_Tick;
            // 
            // ctxList
            // 
            ctxList.ImageScalingSize = new Size(24, 24);
            ctxList.Items.AddRange(new ToolStripItem[] { miCopyMint, miVerifyMint, sepMenu1, miPump, miPin, sepMenu2, miBuy, miSell, miDip, miDipCancel });
            ctxList.Name = "ctxList";
            ctxList.Size = new Size(247, 272);
            ctxList.Opening += UpdateTokenMenu;
            // 
            // miCopyMint
            // 
            miCopyMint.Name = "miCopyMint";
            miCopyMint.Size = new Size(246, 32);
            miCopyMint.Text = "Copy address";
            miCopyMint.Click += miCopyMint_Click;
            // 
            // miVerifyMint
            // 
            miVerifyMint.Name = "miVerifyMint";
            miVerifyMint.Size = new Size(246, 32);
            miVerifyMint.Text = "Verify CA";
            miVerifyMint.Click += miVerifyMint_Click;
            // 
            // sepMenu1
            // 
            sepMenu1.Name = "sepMenu1";
            sepMenu1.Size = new Size(243, 6);
            // 
            // miPump
            // 
            miPump.Name = "miPump";
            miPump.Size = new Size(246, 32);
            miPump.Text = "View on pump.fun";
            miPump.Click += miPump_Click;
            // 
            // miPin
            // 
            miPin.Name = "miPin";
            miPin.Size = new Size(246, 32);
            miPin.Text = "Pin to watch";
            miPin.Click += miPin_Click;
            // 
            // sepMenu2
            // 
            sepMenu2.Name = "sepMenu2";
            sepMenu2.Size = new Size(243, 6);
            // 
            // miBuy
            // 
            miBuy.Name = "miBuy";
            miBuy.Size = new Size(246, 32);
            miBuy.Text = "Manual buy…";
            miBuy.Click += miBuy_Click;
            // 
            // miSell
            // 
            miSell.Name = "miSell";
            miSell.Size = new Size(246, 32);
            miSell.Text = "Manual sell (all)";
            miSell.Click += miSell_Click;
            // 
            // miDip
            // 
            miDip.Name = "miDip";
            miDip.Size = new Size(246, 32);
            miDip.Text = "Set dip buy…";
            miDip.Click += miDip_Click;
            // 
            // miDipCancel
            // 
            miDipCancel.Name = "miDipCancel";
            miDipCancel.Size = new Size(246, 32);
            miDipCancel.Text = "Cancel dip buy";
            miDipCancel.Click += miDipCancel_Click;
            // 
            // tabs
            // 
            tabs.Controls.Add(tabDash);
            tabs.Controls.Add(tabSettings);
            tabs.Controls.Add(tabCa);
            tabs.Controls.Add(tabLog);
            tabs.Dock = DockStyle.Fill;
            tabs.Location = new Point(0, 151);
            tabs.Name = "tabs";
            tabs.SelectedIndex = 0;
            tabs.Size = new Size(1174, 903);
            tabs.TabIndex = 1;
            // 
            // tabDash
            // 
            tabDash.Controls.Add(tblDash);
            tabDash.Controls.Add(pnlManual);
            tabDash.Controls.Add(pnlAddWatch);
            tabDash.Location = new Point(4, 34);
            tabDash.Name = "tabDash";
            tabDash.Padding = new Padding(6);
            tabDash.Size = new Size(1166, 865);
            tabDash.TabIndex = 0;
            tabDash.Text = "Dashboard";
            tabDash.UseVisualStyleBackColor = true;
            // 
            // tblDash
            // 
            tblDash.BackColor = Color.Khaki;
            tblDash.ColumnCount = 1;
            tblDash.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblDash.Controls.Add(lblCapPos, 0, 0);
            tblDash.Controls.Add(lvPos, 0, 1);
            tblDash.Controls.Add(lblCapTok, 0, 2);
            tblDash.Controls.Add(lvTok, 0, 3);
            tblDash.Controls.Add(lblCapClosed, 0, 4);
            tblDash.Controls.Add(lvClosed, 0, 5);
            tblDash.Dock = DockStyle.Fill;
            tblDash.Location = new Point(6, 6);
            tblDash.Name = "tblDash";
            tblDash.RowCount = 6;
            tblDash.RowStyles.Add(new RowStyle());
            tblDash.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
            tblDash.RowStyles.Add(new RowStyle());
            tblDash.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tblDash.RowStyles.Add(new RowStyle());
            tblDash.RowStyles.Add(new RowStyle(SizeType.Percent, 36F));
            tblDash.Size = new Size(1154, 755);
            tblDash.TabIndex = 0;
            // 
            // lblCapPos
            // 
            lblCapPos.AutoSize = true;
            lblCapPos.Font = new Font("Malgun Gothic", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 129);
            lblCapPos.Location = new Point(2, 8);
            lblCapPos.Margin = new Padding(2, 8, 2, 4);
            lblCapPos.Name = "lblCapPos";
            lblCapPos.Size = new Size(159, 25);
            lblCapPos.TabIndex = 0;
            lblCapPos.Text = "Open positions";
            // 
            // lvPos
            // 
            lvPos.Columns.AddRange(new ColumnHeader[] { lvPosColSymbol, lvPosColMint, lvPosColHeld, lvPosColEntryMcap, lvPosColMcap, lvPosColPnlPct, lvPosColSolIn, lvPosColState });
            lvPos.ContextMenuStrip = ctxList;
            lvPos.Dock = DockStyle.Fill;
            lvPos.FullRowSelect = true;
            lvPos.GridLines = true;
            lvPos.Location = new Point(3, 40);
            lvPos.Name = "lvPos";
            lvPos.Size = new Size(1148, 148);
            lvPos.TabIndex = 1;
            lvPos.UseCompatibleStateImageBehavior = false;
            lvPos.View = View.Details;
            lvPos.ItemActivate += lv_ItemActivate;
            lvPos.MouseClick += lv_MouseClick;
            lvPos.MouseDown += lv_SelectToken;
            // 
            // lvPosColSymbol
            // 
            lvPosColSymbol.Name = "lvPosColSymbol";
            lvPosColSymbol.Text = "Token";
            lvPosColSymbol.Width = 130;
            // 
            // lvPosColMint
            // 
            lvPosColMint.Name = "lvPosColMint";
            lvPosColMint.Text = "Address";
            lvPosColMint.Width = 110;
            // 
            // lvPosColHeld
            // 
            lvPosColHeld.Name = "lvPosColHeld";
            lvPosColHeld.Text = "Held";
            lvPosColHeld.TextAlign = HorizontalAlignment.Right;
            lvPosColHeld.Width = 70;
            // 
            // lvPosColEntryMcap
            // 
            lvPosColEntryMcap.Name = "lvPosColEntryMcap";
            lvPosColEntryMcap.Text = "Entry mcap";
            lvPosColEntryMcap.TextAlign = HorizontalAlignment.Right;
            lvPosColEntryMcap.Width = 90;
            // 
            // lvPosColMcap
            // 
            lvPosColMcap.Name = "lvPosColMcap";
            lvPosColMcap.Text = "Current mcap";
            lvPosColMcap.TextAlign = HorizontalAlignment.Right;
            lvPosColMcap.Width = 90;
            // 
            // lvPosColPnlPct
            // 
            lvPosColPnlPct.Name = "lvPosColPnlPct";
            lvPosColPnlPct.Text = "P/L (%)";
            lvPosColPnlPct.TextAlign = HorizontalAlignment.Right;
            lvPosColPnlPct.Width = 80;
            // 
            // lvPosColSolIn
            // 
            lvPosColSolIn.Name = "lvPosColSolIn";
            lvPosColSolIn.Text = "Amount (SOL)";
            lvPosColSolIn.TextAlign = HorizontalAlignment.Right;
            lvPosColSolIn.Width = 80;
            // 
            // lvPosColState
            // 
            lvPosColState.Name = "lvPosColState";
            lvPosColState.Text = "Status";
            lvPosColState.Width = 90;
            // 
            // lblCapTok
            // 
            lblCapTok.AutoSize = true;
            lblCapTok.Font = new Font("Malgun Gothic", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 129);
            lblCapTok.Location = new Point(2, 199);
            lblCapTok.Margin = new Padding(2, 8, 2, 4);
            lblCapTok.Name = "lblCapTok";
            lblCapTok.Size = new Size(532, 25);
            lblCapTok.TabIndex = 2;
            lblCapTok.Text = "Watched tokens  (double-click = copy address / right-click = verify CA)";
            // 
            // lvTok
            // 
            lvTok.Columns.AddRange(new ColumnHeader[] { lvTokColSymbol, lvTokColMint, lvTokColAge, lvTokColMcap, lvTokColBuys, lvTokColSells, lvTokColBuyers, lvTokColHolders, lvTokColTopPct, lvTokColState });
            lvTok.ContextMenuStrip = ctxList;
            lvTok.Dock = DockStyle.Fill;
            lvTok.FullRowSelect = true;
            lvTok.GridLines = true;
            lvTok.Location = new Point(3, 231);
            lvTok.Name = "lvTok";
            lvTok.Size = new Size(1148, 251);
            lvTok.TabIndex = 3;
            lvTok.UseCompatibleStateImageBehavior = false;
            lvTok.View = View.Details;
            lvTok.ItemActivate += lv_ItemActivate;
            lvTok.MouseClick += lv_MouseClick;
            lvTok.MouseDown += lv_SelectToken;
            // 
            // lvTokColSymbol
            // 
            lvTokColSymbol.Name = "lvTokColSymbol";
            lvTokColSymbol.Text = "Token";
            lvTokColSymbol.Width = 130;
            // 
            // lvTokColMint
            // 
            lvTokColMint.Name = "lvTokColMint";
            lvTokColMint.Text = "Address";
            lvTokColMint.Width = 110;
            // 
            // lvTokColAge
            // 
            lvTokColAge.Name = "lvTokColAge";
            lvTokColAge.Text = "Age";
            lvTokColAge.TextAlign = HorizontalAlignment.Right;
            lvTokColAge.Width = 70;
            // 
            // lvTokColMcap
            // 
            lvTokColMcap.Name = "lvTokColMcap";
            lvTokColMcap.Text = "Mcap (SOL)";
            lvTokColMcap.TextAlign = HorizontalAlignment.Right;
            lvTokColMcap.Width = 90;
            // 
            // lvTokColBuys
            // 
            lvTokColBuys.Name = "lvTokColBuys";
            lvTokColBuys.Text = "Buy";
            lvTokColBuys.TextAlign = HorizontalAlignment.Right;
            // 
            // lvTokColSells
            // 
            lvTokColSells.Name = "lvTokColSells";
            lvTokColSells.Text = "Sell";
            lvTokColSells.TextAlign = HorizontalAlignment.Right;
            // 
            // lvTokColBuyers
            // 
            lvTokColBuyers.Name = "lvTokColBuyers";
            lvTokColBuyers.Text = "Buyers";
            lvTokColBuyers.TextAlign = HorizontalAlignment.Right;
            lvTokColBuyers.Width = 80;
            // 
            // lvTokColHolders
            // 
            lvTokColHolders.Name = "lvTokColHolders";
            lvTokColHolders.Text = "Holders";
            lvTokColHolders.TextAlign = HorizontalAlignment.Right;
            lvTokColHolders.Width = 70;
            // 
            // lvTokColTopPct
            // 
            lvTokColTopPct.Name = "lvTokColTopPct";
            lvTokColTopPct.Text = "Top holder";
            lvTokColTopPct.TextAlign = HorizontalAlignment.Right;
            lvTokColTopPct.Width = 80;
            // 
            // lvTokColState
            // 
            lvTokColState.Name = "lvTokColState";
            lvTokColState.Text = "Status";
            lvTokColState.Width = 120;
            // 
            // lblCapClosed
            // 
            lblCapClosed.AutoSize = true;
            lblCapClosed.Font = new Font("Malgun Gothic", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 129);
            lblCapClosed.Location = new Point(2, 493);
            lblCapClosed.Margin = new Padding(2, 8, 2, 4);
            lblCapClosed.Name = "lblCapClosed";
            lblCapClosed.Size = new Size(180, 25);
            lblCapClosed.TabIndex = 4;
            lblCapClosed.Text = "Closed trades  (newest first)";
            // 
            // lvClosed
            // 
            lvClosed.Columns.AddRange(new ColumnHeader[] { lvClosedColSymbol, lvClosedColMode, lvClosedColReason, lvClosedColHeld, lvClosedColEntryMcap, lvClosedColExitMcap, lvClosedColPnlSol, lvClosedColPnlPct });
            lvClosed.ContextMenuStrip = ctxList;
            lvClosed.Dock = DockStyle.Fill;
            lvClosed.FullRowSelect = true;
            lvClosed.GridLines = true;
            lvClosed.Location = new Point(3, 525);
            lvClosed.Name = "lvClosed";
            lvClosed.Size = new Size(1148, 227);
            lvClosed.TabIndex = 5;
            lvClosed.UseCompatibleStateImageBehavior = false;
            lvClosed.View = View.Details;
            lvClosed.ItemActivate += lv_ItemActivate;
            lvClosed.MouseClick += lv_MouseClick;
            // 
            // lvClosedColSymbol
            // 
            lvClosedColSymbol.Name = "lvClosedColSymbol";
            lvClosedColSymbol.Text = "Token";
            lvClosedColSymbol.Width = 130;
            // 
            // lvClosedColMode
            // 
            lvClosedColMode.Name = "lvClosedColMode";
            lvClosedColMode.Text = "Type";
            lvClosedColMode.Width = 90;
            // 
            // lvClosedColReason
            // 
            lvClosedColReason.Name = "lvClosedColReason";
            lvClosedColReason.Text = "Reason";
            lvClosedColReason.Width = 90;
            // 
            // lvClosedColHeld
            // 
            lvClosedColHeld.Name = "lvClosedColHeld";
            lvClosedColHeld.Text = "Held";
            lvClosedColHeld.TextAlign = HorizontalAlignment.Right;
            lvClosedColHeld.Width = 70;
            // 
            // lvClosedColEntryMcap
            // 
            lvClosedColEntryMcap.Name = "lvClosedColEntryMcap";
            lvClosedColEntryMcap.Text = "Entry mcap";
            lvClosedColEntryMcap.TextAlign = HorizontalAlignment.Right;
            lvClosedColEntryMcap.Width = 90;
            // 
            // lvClosedColExitMcap
            // 
            lvClosedColExitMcap.Name = "lvClosedColExitMcap";
            lvClosedColExitMcap.Text = "Exit mcap";
            lvClosedColExitMcap.TextAlign = HorizontalAlignment.Right;
            lvClosedColExitMcap.Width = 90;
            // 
            // lvClosedColPnlSol
            // 
            lvClosedColPnlSol.Name = "lvClosedColPnlSol";
            lvClosedColPnlSol.Text = "P/L (SOL)";
            lvClosedColPnlSol.TextAlign = HorizontalAlignment.Right;
            lvClosedColPnlSol.Width = 90;
            // 
            // lvClosedColPnlPct
            // 
            lvClosedColPnlPct.Name = "lvClosedColPnlPct";
            lvClosedColPnlPct.Text = "P/L (%)";
            lvClosedColPnlPct.TextAlign = HorizontalAlignment.Right;
            lvClosedColPnlPct.Width = 80;
            // 
            // pnlManual
            // 
            pnlManual.AutoSize = true;
            pnlManual.BackColor = Color.Khaki;
            pnlManual.Controls.Add(lblSel);
            pnlManual.Controls.Add(lblManualSol);
            pnlManual.Controls.Add(nudManualSol);
            pnlManual.Controls.Add(chkManualTpSl);
            pnlManual.Controls.Add(btnManualBuy);
            pnlManual.Controls.Add(btnManualSell);
            pnlManual.Dock = DockStyle.Bottom;
            pnlManual.Location = new Point(6, 761);
            pnlManual.Name = "pnlManual";
            pnlManual.Padding = new Padding(4, 6, 4, 2);
            pnlManual.Size = new Size(1154, 51);
            pnlManual.TabIndex = 1;
            pnlManual.WrapContents = false;
            // 
            // lblSel
            // 
            lblSel.Font = new Font("Malgun Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 129);
            lblSel.Location = new Point(7, 6);
            lblSel.Name = "lblSel";
            lblSel.Size = new Size(300, 28);
            lblSel.TabIndex = 0;
            lblSel.Text = "Selected: (click a token in a list)";
            lblSel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblManualSol
            // 
            lblManualSol.AutoSize = true;
            lblManualSol.Location = new Point(313, 14);
            lblManualSol.Margin = new Padding(3, 8, 3, 3);
            lblManualSol.Name = "lblManualSol";
            lblManualSol.Size = new Size(91, 25);
            lblManualSol.TabIndex = 1;
            lblManualSol.Text = "Amount (SOL)";
            // 
            // nudManualSol
            // 
            nudManualSol.DecimalPlaces = 4;
            nudManualSol.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            nudManualSol.Location = new Point(410, 9);
            nudManualSol.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudManualSol.Minimum = new decimal(new int[] { 1, 0, 0, 262144 });
            nudManualSol.Name = "nudManualSol";
            nudManualSol.Size = new Size(100, 31);
            nudManualSol.TabIndex = 2;
            nudManualSol.TextAlign = HorizontalAlignment.Right;
            nudManualSol.Value = new decimal(new int[] { 2, 0, 0, 131072 });
            nudManualSol.ValueChanged += nudManualSol_ValueChanged;
            // 
            // chkManualTpSl
            // 
            chkManualTpSl.AutoSize = true;
            chkManualTpSl.Location = new Point(523, 12);
            chkManualTpSl.Margin = new Padding(10, 6, 10, 3);
            chkManualTpSl.Name = "chkManualTpSl";
            chkManualTpSl.Size = new Size(159, 29);
            chkManualTpSl.TabIndex = 3;
            chkManualTpSl.Text = "Use TP/SL";
            chkManualTpSl.UseVisualStyleBackColor = true;
            // 
            // btnManualBuy
            // 
            btnManualBuy.AutoSize = true;
            btnManualBuy.ForeColor = Color.SeaGreen;
            btnManualBuy.Location = new Point(695, 9);
            btnManualBuy.Name = "btnManualBuy";
            btnManualBuy.Padding = new Padding(12, 1, 12, 1);
            btnManualBuy.Size = new Size(90, 37);
            btnManualBuy.TabIndex = 4;
            btnManualBuy.Text = "Buy";
            btnManualBuy.UseVisualStyleBackColor = true;
            btnManualBuy.Click += btnManualBuy_Click;
            // 
            // btnManualSell
            // 
            btnManualSell.AutoSize = true;
            btnManualSell.ForeColor = Color.Firebrick;
            btnManualSell.Location = new Point(791, 9);
            btnManualSell.Name = "btnManualSell";
            btnManualSell.Padding = new Padding(12, 1, 12, 1);
            btnManualSell.Size = new Size(140, 37);
            btnManualSell.TabIndex = 5;
            btnManualSell.Text = "Sell (all)";
            btnManualSell.UseVisualStyleBackColor = true;
            btnManualSell.Click += btnManualSell_Click;
            // 
            // pnlAddWatch
            // 
            pnlAddWatch.AutoSize = true;
            pnlAddWatch.BackColor = Color.Khaki;
            pnlAddWatch.Controls.Add(lblAddMint);
            pnlAddWatch.Controls.Add(txtAddMint);
            pnlAddWatch.Controls.Add(btnAddMint);
            pnlAddWatch.Controls.Add(btnUnpinAll);
            pnlAddWatch.Dock = DockStyle.Bottom;
            pnlAddWatch.Location = new Point(6, 812);
            pnlAddWatch.Name = "pnlAddWatch";
            pnlAddWatch.Padding = new Padding(4, 2, 4, 2);
            pnlAddWatch.Size = new Size(1154, 47);
            pnlAddWatch.TabIndex = 2;
            pnlAddWatch.WrapContents = false;
            // 
            // lblAddMint
            // 
            lblAddMint.AutoSize = true;
            lblAddMint.Location = new Point(7, 10);
            lblAddMint.Margin = new Padding(3, 8, 3, 3);
            lblAddMint.Name = "lblAddMint";
            lblAddMint.Size = new Size(150, 25);
            lblAddMint.TabIndex = 0;
            lblAddMint.Text = "Add to watch by address";
            // 
            // txtAddMint
            // 
            txtAddMint.Location = new Point(163, 7);
            txtAddMint.Margin = new Padding(3, 5, 3, 3);
            txtAddMint.Name = "txtAddMint";
            txtAddMint.PlaceholderText = "Paste a token address (CA) or pump.fun URL and press Enter";
            txtAddMint.Size = new Size(520, 31);
            txtAddMint.TabIndex = 1;
            txtAddMint.KeyDown += txtAddMint_KeyDown;
            // 
            // btnAddMint
            // 
            btnAddMint.AutoSize = true;
            btnAddMint.Location = new Point(689, 5);
            btnAddMint.Name = "btnAddMint";
            btnAddMint.Padding = new Padding(10, 1, 10, 1);
            btnAddMint.Size = new Size(120, 37);
            btnAddMint.TabIndex = 2;
            btnAddMint.Text = "Add";
            btnAddMint.UseVisualStyleBackColor = true;
            btnAddMint.Click += btnAddMint_Click;
            // 
            // btnUnpinAll
            // 
            btnUnpinAll.AutoSize = true;
            btnUnpinAll.Location = new Point(815, 5);
            btnUnpinAll.Name = "btnUnpinAll";
            btnUnpinAll.Padding = new Padding(10, 1, 10, 1);
            btnUnpinAll.Size = new Size(170, 37);
            btnUnpinAll.TabIndex = 3;
            btnUnpinAll.Text = "Unpin all";
            btnUnpinAll.UseVisualStyleBackColor = true;
            btnUnpinAll.Click += btnUnpinAll_Click;
            // 
            // tabSettings
            // 
            tabSettings.Controls.Add(flowSettings);
            tabSettings.Location = new Point(4, 34);
            tabSettings.Name = "tabSettings";
            tabSettings.Padding = new Padding(6);
            tabSettings.Size = new Size(1166, 865);
            tabSettings.TabIndex = 1;
            tabSettings.Text = "Settings";
            tabSettings.UseVisualStyleBackColor = true;
            // 
            // flowSettings
            // 
            flowSettings.AutoScroll = true;
            flowSettings.BackColor = Color.Khaki;
            flowSettings.Controls.Add(grpSource);
            flowSettings.Controls.Add(grpEntry);
            flowSettings.Controls.Add(grpVolume);
            flowSettings.Controls.Add(grpOrder);
            flowSettings.Controls.Add(grpExit);
            flowSettings.Controls.Add(grpLimit);
            flowSettings.Controls.Add(grpSim);
            flowSettings.Controls.Add(grpHolders);
            flowSettings.Controls.Add(grpCopy);
            flowSettings.Controls.Add(grpRisk);
            flowSettings.Controls.Add(grpOptions);
            flowSettings.Controls.Add(grpLive);
            flowSettings.Controls.Add(flowSaveButtons);
            flowSettings.Dock = DockStyle.Fill;
            flowSettings.FlowDirection = FlowDirection.TopDown;
            flowSettings.Location = new Point(6, 6);
            flowSettings.Name = "flowSettings";
            flowSettings.Padding = new Padding(12, 8, 12, 12);
            flowSettings.Size = new Size(1154, 853);
            flowSettings.TabIndex = 0;
            flowSettings.WrapContents = false;
            // 
            // grpSource
            // 
            grpSource.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpSource.Controls.Add(tblSource);
            grpSource.Location = new Point(15, 11);
            grpSource.MinimumSize = new Size(660, 0);
            grpSource.Name = "grpSource";
            grpSource.Padding = new Padding(8, 6, 8, 8);
            grpSource.Size = new Size(1090, 335);
            grpSource.TabIndex = 0;
            grpSource.TabStop = false;
            grpSource.Text = "What to watch";
            // 
            // tblSource
            // 
            tblSource.AutoSize = true;
            tblSource.ColumnCount = 2;
            tblSource.ColumnStyles.Add(new ColumnStyle());
            tblSource.ColumnStyles.Add(new ColumnStyle());
            tblSource.Controls.Add(chkWatchNewTokens, 0, 0);
            tblSource.Controls.Add(chkWatchExistingTokens, 0, 1);
            tblSource.Controls.Add(lblExistMinMcapSol, 0, 2);
            tblSource.Controls.Add(nudExistMinMcapSol, 1, 2);
            tblSource.Controls.Add(lblExistMaxMcapSol, 0, 3);
            tblSource.Controls.Add(nudExistMaxMcapSol, 1, 3);
            tblSource.Controls.Add(lblScanIntervalSec, 0, 4);
            tblSource.Controls.Add(nudScanIntervalSec, 1, 4);
            tblSource.Controls.Add(lblSourceNote, 0, 5);
            tblSource.Dock = DockStyle.Top;
            tblSource.Location = new Point(8, 30);
            tblSource.Name = "tblSource";
            tblSource.RowCount = 6;
            tblSource.RowStyles.Add(new RowStyle());
            tblSource.RowStyles.Add(new RowStyle());
            tblSource.RowStyles.Add(new RowStyle());
            tblSource.RowStyles.Add(new RowStyle());
            tblSource.RowStyles.Add(new RowStyle());
            tblSource.RowStyles.Add(new RowStyle());
            tblSource.Size = new Size(1074, 297);
            tblSource.TabIndex = 0;
            // 
            // chkWatchNewTokens
            // 
            chkWatchNewTokens.AutoSize = true;
            tblSource.SetColumnSpan(chkWatchNewTokens, 2);
            chkWatchNewTokens.Location = new Point(8, 6);
            chkWatchNewTokens.Margin = new Padding(8, 6, 8, 3);
            chkWatchNewTokens.Name = "chkWatchNewTokens";
            chkWatchNewTokens.Size = new Size(696, 29);
            chkWatchNewTokens.TabIndex = 0;
            chkWatchNewTokens.Tag = "WatchNewTokens";
            chkWatchNewTokens.Text = "Watch new tokens — just created (range = min/max mcap under 'Entry conditions')";
            chkWatchNewTokens.UseVisualStyleBackColor = true;
            // 
            // chkWatchExistingTokens
            // 
            chkWatchExistingTokens.AutoSize = true;
            tblSource.SetColumnSpan(chkWatchExistingTokens, 2);
            chkWatchExistingTokens.Location = new Point(8, 44);
            chkWatchExistingTokens.Margin = new Padding(8, 6, 8, 3);
            chkWatchExistingTokens.Name = "chkWatchExistingTokens";
            chkWatchExistingTokens.Size = new Size(738, 29);
            chkWatchExistingTokens.TabIndex = 1;
            chkWatchExistingTokens.Tag = "WatchExistingTokens";
            chkWatchExistingTokens.Text = "Watch existing tokens — older tokens with higher mcap (polls the pump.fun list)";
            chkWatchExistingTokens.UseVisualStyleBackColor = true;
            // 
            // lblExistMinMcapSol
            // 
            lblExistMinMcapSol.Anchor = AnchorStyles.Left;
            lblExistMinMcapSol.AutoSize = true;
            lblExistMinMcapSol.Location = new Point(28, 82);
            lblExistMinMcapSol.Margin = new Padding(28, 6, 16, 6);
            lblExistMinMcapSol.Name = "lblExistMinMcapSol";
            lblExistMinMcapSol.Size = new Size(227, 25);
            lblExistMinMcapSol.TabIndex = 0;
            lblExistMinMcapSol.Text = "Existing: min mcap (SOL)";
            // 
            // nudExistMinMcapSol
            // 
            nudExistMinMcapSol.Anchor = AnchorStyles.Left;
            nudExistMinMcapSol.DecimalPlaces = 1;
            nudExistMinMcapSol.Location = new Point(301, 79);
            nudExistMinMcapSol.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudExistMinMcapSol.Name = "nudExistMinMcapSol";
            nudExistMinMcapSol.Size = new Size(110, 31);
            nudExistMinMcapSol.TabIndex = 3;
            nudExistMinMcapSol.Tag = "ExistMinMcapSol";
            nudExistMinMcapSol.TextAlign = HorizontalAlignment.Right;
            nudExistMinMcapSol.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // lblExistMaxMcapSol
            // 
            lblExistMaxMcapSol.Anchor = AnchorStyles.Left;
            lblExistMaxMcapSol.AutoSize = true;
            lblExistMaxMcapSol.Location = new Point(28, 119);
            lblExistMaxMcapSol.Margin = new Padding(28, 6, 16, 6);
            lblExistMaxMcapSol.Name = "lblExistMaxMcapSol";
            lblExistMaxMcapSol.Size = new Size(227, 25);
            lblExistMaxMcapSol.TabIndex = 0;
            lblExistMaxMcapSol.Text = "Existing: max mcap (SOL)";
            // 
            // nudExistMaxMcapSol
            // 
            nudExistMaxMcapSol.Anchor = AnchorStyles.Left;
            nudExistMaxMcapSol.DecimalPlaces = 1;
            nudExistMaxMcapSol.Location = new Point(301, 116);
            nudExistMaxMcapSol.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudExistMaxMcapSol.Name = "nudExistMaxMcapSol";
            nudExistMaxMcapSol.Size = new Size(110, 31);
            nudExistMaxMcapSol.TabIndex = 5;
            nudExistMaxMcapSol.Tag = "ExistMaxMcapSol";
            nudExistMaxMcapSol.TextAlign = HorizontalAlignment.Right;
            nudExistMaxMcapSol.Value = new decimal(new int[] { 300, 0, 0, 0 });
            // 
            // lblScanIntervalSec
            // 
            lblScanIntervalSec.Anchor = AnchorStyles.Left;
            lblScanIntervalSec.AutoSize = true;
            lblScanIntervalSec.Location = new Point(28, 156);
            lblScanIntervalSec.Margin = new Padding(28, 6, 16, 6);
            lblScanIntervalSec.Name = "lblScanIntervalSec";
            lblScanIntervalSec.Size = new Size(254, 25);
            lblScanIntervalSec.TabIndex = 0;
            lblScanIntervalSec.Text = "Existing: scan interval (sec)";
            // 
            // nudScanIntervalSec
            // 
            nudScanIntervalSec.Anchor = AnchorStyles.Left;
            nudScanIntervalSec.Location = new Point(301, 153);
            nudScanIntervalSec.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            nudScanIntervalSec.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudScanIntervalSec.Name = "nudScanIntervalSec";
            nudScanIntervalSec.Size = new Size(110, 31);
            nudScanIntervalSec.TabIndex = 7;
            nudScanIntervalSec.Tag = "ScanIntervalSec";
            nudScanIntervalSec.TextAlign = HorizontalAlignment.Right;
            nudScanIntervalSec.Value = new decimal(new int[] { 15, 0, 0, 0 });
            // 
            // lblSourceNote
            // 
            lblSourceNote.AutoSize = true;
            tblSource.SetColumnSpan(lblSourceNote, 2);
            lblSourceNote.ForeColor = Color.DimGray;
            lblSourceNote.Location = new Point(8, 193);
            lblSourceNote.Margin = new Padding(8, 6, 8, 4);
            lblSourceNote.MaximumSize = new Size(900, 0);
            lblSourceNote.Name = "lblSourceNote";
            lblSourceNote.Size = new Size(897, 100);
            lblSourceNote.TabIndex = 8;
            lblSourceNote.Text = "Existing tokens come from pump.fun's unofficial list API, so the scan can fail if it is blocked or changes (new token watching continues).\nFound tokens are checked like new ones. The developer first-buy condition is not applied to them.";
            // 
            // grpEntry
            // 
            grpEntry.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpEntry.Controls.Add(tblEntry);
            grpEntry.Location = new Point(15, 352);
            grpEntry.MinimumSize = new Size(660, 0);
            grpEntry.Name = "grpEntry";
            grpEntry.Padding = new Padding(8, 6, 8, 8);
            grpEntry.Size = new Size(1090, 300);
            grpEntry.TabIndex = 0;
            grpEntry.TabStop = false;
            grpEntry.Text = "Entry conditions";
            // 
            // tblEntry
            // 
            tblEntry.AutoSize = true;
            tblEntry.ColumnCount = 2;
            tblEntry.ColumnStyles.Add(new ColumnStyle());
            tblEntry.ColumnStyles.Add(new ColumnStyle());
            tblEntry.Controls.Add(lblMinDevBuySol, 0, 0);
            tblEntry.Controls.Add(nudMinDevBuySol, 1, 0);
            tblEntry.Controls.Add(lblMaxDevBuySol, 0, 1);
            tblEntry.Controls.Add(nudMaxDevBuySol, 1, 1);
            tblEntry.Controls.Add(lblObserveSeconds, 0, 2);
            tblEntry.Controls.Add(nudObserveSeconds, 1, 2);
            tblEntry.Controls.Add(lblMinBuysInObserve, 0, 3);
            tblEntry.Controls.Add(nudMinBuysInObserve, 1, 3);
            tblEntry.Controls.Add(lblMinUniqueBuyers, 0, 4);
            tblEntry.Controls.Add(nudMinUniqueBuyers, 1, 4);
            tblEntry.Controls.Add(lblMaxEntryMarketCapSol, 0, 5);
            tblEntry.Controls.Add(nudMaxEntryMarketCapSol, 1, 5);
            tblEntry.Controls.Add(lblMinEntryMarketCapSol, 0, 6);
            tblEntry.Controls.Add(nudMinEntryMarketCapSol, 1, 6);
            tblEntry.Dock = DockStyle.Top;
            tblEntry.Location = new Point(8, 30);
            tblEntry.Name = "tblEntry";
            tblEntry.RowCount = 7;
            tblEntry.RowStyles.Add(new RowStyle());
            tblEntry.RowStyles.Add(new RowStyle());
            tblEntry.RowStyles.Add(new RowStyle());
            tblEntry.RowStyles.Add(new RowStyle());
            tblEntry.RowStyles.Add(new RowStyle());
            tblEntry.RowStyles.Add(new RowStyle());
            tblEntry.RowStyles.Add(new RowStyle());
            tblEntry.Size = new Size(1074, 259);
            tblEntry.TabIndex = 0;
            // 
            // lblMinDevBuySol
            // 
            lblMinDevBuySol.Anchor = AnchorStyles.Left;
            lblMinDevBuySol.AutoSize = true;
            lblMinDevBuySol.Location = new Point(8, 6);
            lblMinDevBuySol.Margin = new Padding(8, 6, 16, 6);
            lblMinDevBuySol.Name = "lblMinDevBuySol";
            lblMinDevBuySol.Size = new Size(241, 25);
            lblMinDevBuySol.TabIndex = 0;
            lblMinDevBuySol.Text = "Developer first buy min (SOL)";
            // 
            // nudMinDevBuySol
            // 
            nudMinDevBuySol.Anchor = AnchorStyles.Left;
            nudMinDevBuySol.DecimalPlaces = 2;
            nudMinDevBuySol.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            nudMinDevBuySol.Location = new Point(617, 3);
            nudMinDevBuySol.Name = "nudMinDevBuySol";
            nudMinDevBuySol.Size = new Size(110, 31);
            nudMinDevBuySol.TabIndex = 1;
            nudMinDevBuySol.Tag = "MinDevBuySol";
            nudMinDevBuySol.TextAlign = HorizontalAlignment.Right;
            // 
            // lblMaxDevBuySol
            // 
            lblMaxDevBuySol.Anchor = AnchorStyles.Left;
            lblMaxDevBuySol.AutoSize = true;
            lblMaxDevBuySol.Location = new Point(8, 43);
            lblMaxDevBuySol.Margin = new Padding(8, 6, 16, 6);
            lblMaxDevBuySol.Name = "lblMaxDevBuySol";
            lblMaxDevBuySol.Size = new Size(241, 25);
            lblMaxDevBuySol.TabIndex = 2;
            lblMaxDevBuySol.Text = "Developer first buy max (SOL)";
            // 
            // nudMaxDevBuySol
            // 
            nudMaxDevBuySol.Anchor = AnchorStyles.Left;
            nudMaxDevBuySol.DecimalPlaces = 2;
            nudMaxDevBuySol.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            nudMaxDevBuySol.Location = new Point(617, 40);
            nudMaxDevBuySol.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudMaxDevBuySol.Name = "nudMaxDevBuySol";
            nudMaxDevBuySol.Size = new Size(110, 31);
            nudMaxDevBuySol.TabIndex = 3;
            nudMaxDevBuySol.Tag = "MaxDevBuySol";
            nudMaxDevBuySol.TextAlign = HorizontalAlignment.Right;
            // 
            // lblObserveSeconds
            // 
            lblObserveSeconds.Anchor = AnchorStyles.Left;
            lblObserveSeconds.AutoSize = true;
            lblObserveSeconds.Location = new Point(8, 80);
            lblObserveSeconds.Margin = new Padding(8, 6, 16, 6);
            lblObserveSeconds.Name = "lblObserveSeconds";
            lblObserveSeconds.Size = new Size(124, 25);
            lblObserveSeconds.TabIndex = 4;
            lblObserveSeconds.Text = "Observe time (sec)";
            // 
            // nudObserveSeconds
            // 
            nudObserveSeconds.Anchor = AnchorStyles.Left;
            nudObserveSeconds.Location = new Point(617, 77);
            nudObserveSeconds.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            nudObserveSeconds.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudObserveSeconds.Name = "nudObserveSeconds";
            nudObserveSeconds.Size = new Size(110, 31);
            nudObserveSeconds.TabIndex = 5;
            nudObserveSeconds.Tag = "ObserveSeconds";
            nudObserveSeconds.TextAlign = HorizontalAlignment.Right;
            nudObserveSeconds.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblMinBuysInObserve
            // 
            lblMinBuysInObserve.Anchor = AnchorStyles.Left;
            lblMinBuysInObserve.AutoSize = true;
            lblMinBuysInObserve.Location = new Point(8, 117);
            lblMinBuysInObserve.Margin = new Padding(8, 6, 16, 6);
            lblMinBuysInObserve.Name = "lblMinBuysInObserve";
            lblMinBuysInObserve.Size = new Size(198, 25);
            lblMinBuysInObserve.TabIndex = 6;
            lblMinBuysInObserve.Text = "Min buys while observing";
            // 
            // nudMinBuysInObserve
            // 
            nudMinBuysInObserve.Anchor = AnchorStyles.Left;
            nudMinBuysInObserve.Location = new Point(617, 114);
            nudMinBuysInObserve.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudMinBuysInObserve.Name = "nudMinBuysInObserve";
            nudMinBuysInObserve.Size = new Size(110, 31);
            nudMinBuysInObserve.TabIndex = 7;
            nudMinBuysInObserve.Tag = "MinBuysInObserve";
            nudMinBuysInObserve.TextAlign = HorizontalAlignment.Right;
            // 
            // lblMinUniqueBuyers
            // 
            lblMinUniqueBuyers.Anchor = AnchorStyles.Left;
            lblMinUniqueBuyers.AutoSize = true;
            lblMinUniqueBuyers.Location = new Point(8, 154);
            lblMinUniqueBuyers.Margin = new Padding(8, 6, 16, 6);
            lblMinUniqueBuyers.Name = "lblMinUniqueBuyers";
            lblMinUniqueBuyers.Size = new Size(222, 25);
            lblMinUniqueBuyers.TabIndex = 8;
            lblMinUniqueBuyers.Text = "Min buyer wallets while observing";
            // 
            // nudMinUniqueBuyers
            // 
            nudMinUniqueBuyers.Anchor = AnchorStyles.Left;
            nudMinUniqueBuyers.Location = new Point(617, 151);
            nudMinUniqueBuyers.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            nudMinUniqueBuyers.Name = "nudMinUniqueBuyers";
            nudMinUniqueBuyers.Size = new Size(110, 31);
            nudMinUniqueBuyers.TabIndex = 9;
            nudMinUniqueBuyers.Tag = "MinUniqueBuyers";
            nudMinUniqueBuyers.TextAlign = HorizontalAlignment.Right;
            // 
            // lblMaxEntryMarketCapSol
            // 
            lblMaxEntryMarketCapSol.Anchor = AnchorStyles.Left;
            lblMaxEntryMarketCapSol.AutoSize = true;
            lblMaxEntryMarketCapSol.Location = new Point(8, 191);
            lblMaxEntryMarketCapSol.Margin = new Padding(8, 6, 16, 6);
            lblMaxEntryMarketCapSol.Name = "lblMaxEntryMarketCapSol";
            lblMaxEntryMarketCapSol.Size = new Size(461, 25);
            lblMaxEntryMarketCapSol.TabIndex = 10;
            lblMaxEntryMarketCapSol.Text = "[New] max entry mcap (SOL) — above is skipped";
            // 
            // nudMaxEntryMarketCapSol
            // 
            nudMaxEntryMarketCapSol.Anchor = AnchorStyles.Left;
            nudMaxEntryMarketCapSol.DecimalPlaces = 1;
            nudMaxEntryMarketCapSol.Location = new Point(617, 188);
            nudMaxEntryMarketCapSol.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudMaxEntryMarketCapSol.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMaxEntryMarketCapSol.Name = "nudMaxEntryMarketCapSol";
            nudMaxEntryMarketCapSol.Size = new Size(110, 31);
            nudMaxEntryMarketCapSol.TabIndex = 11;
            nudMaxEntryMarketCapSol.Tag = "MaxEntryMarketCapSol";
            nudMaxEntryMarketCapSol.TextAlign = HorizontalAlignment.Right;
            nudMaxEntryMarketCapSol.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblMinEntryMarketCapSol
            // 
            lblMinEntryMarketCapSol.Anchor = AnchorStyles.Left;
            lblMinEntryMarketCapSol.AutoSize = true;
            lblMinEntryMarketCapSol.Location = new Point(8, 228);
            lblMinEntryMarketCapSol.Margin = new Padding(8, 6, 16, 6);
            lblMinEntryMarketCapSol.Name = "lblMinEntryMarketCapSol";
            lblMinEntryMarketCapSol.Size = new Size(590, 25);
            lblMinEntryMarketCapSol.TabIndex = 0;
            lblMinEntryMarketCapSol.Text = "[New] min entry mcap (SOL, 0 = off) — below is skipped";
            // 
            // nudMinEntryMarketCapSol
            // 
            nudMinEntryMarketCapSol.Anchor = AnchorStyles.Left;
            nudMinEntryMarketCapSol.DecimalPlaces = 1;
            nudMinEntryMarketCapSol.Location = new Point(617, 225);
            nudMinEntryMarketCapSol.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudMinEntryMarketCapSol.Name = "nudMinEntryMarketCapSol";
            nudMinEntryMarketCapSol.Size = new Size(110, 31);
            nudMinEntryMarketCapSol.TabIndex = 13;
            nudMinEntryMarketCapSol.Tag = "MinEntryMarketCapSol";
            nudMinEntryMarketCapSol.TextAlign = HorizontalAlignment.Right;
            // 
            // grpVolume
            // 
            grpVolume.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpVolume.Controls.Add(tblVolume);
            grpVolume.Location = new Point(15, 658);
            grpVolume.MinimumSize = new Size(660, 0);
            grpVolume.Name = "grpVolume";
            grpVolume.Padding = new Padding(8, 6, 8, 8);
            grpVolume.Size = new Size(1090, 223);
            grpVolume.TabIndex = 1;
            grpVolume.TabStop = false;
            grpVolume.Text = "Entry conditions - volume and flow  (0 = off, window = last 'observe time')";
            // 
            // tblVolume
            // 
            tblVolume.AutoSize = true;
            tblVolume.ColumnCount = 2;
            tblVolume.ColumnStyles.Add(new ColumnStyle());
            tblVolume.ColumnStyles.Add(new ColumnStyle());
            tblVolume.Controls.Add(lblWatchSeconds, 0, 0);
            tblVolume.Controls.Add(nudWatchSeconds, 1, 0);
            tblVolume.Controls.Add(lblMinBuyVolSol, 0, 1);
            tblVolume.Controls.Add(nudMinBuyVolSol, 1, 1);
            tblVolume.Controls.Add(lblMinVolAccel, 0, 2);
            tblVolume.Controls.Add(nudMinVolAccel, 1, 2);
            tblVolume.Controls.Add(lblMinBuySellRatio, 0, 3);
            tblVolume.Controls.Add(nudMinBuySellRatio, 1, 3);
            tblVolume.Controls.Add(lblMinMcapGrowthPct, 0, 4);
            tblVolume.Controls.Add(nudMinMcapGrowthPct, 1, 4);
            tblVolume.Dock = DockStyle.Top;
            tblVolume.Location = new Point(8, 30);
            tblVolume.Name = "tblVolume";
            tblVolume.RowCount = 5;
            tblVolume.RowStyles.Add(new RowStyle());
            tblVolume.RowStyles.Add(new RowStyle());
            tblVolume.RowStyles.Add(new RowStyle());
            tblVolume.RowStyles.Add(new RowStyle());
            tblVolume.RowStyles.Add(new RowStyle());
            tblVolume.Size = new Size(1074, 185);
            tblVolume.TabIndex = 0;
            // 
            // lblWatchSeconds
            // 
            lblWatchSeconds.Anchor = AnchorStyles.Left;
            lblWatchSeconds.AutoSize = true;
            lblWatchSeconds.Location = new Point(8, 6);
            lblWatchSeconds.Margin = new Padding(8, 6, 16, 6);
            lblWatchSeconds.Name = "lblWatchSeconds";
            lblWatchSeconds.Size = new Size(383, 25);
            lblWatchSeconds.TabIndex = 0;
            lblWatchSeconds.Text = "Re-check period (sec after creation, 0 = once)";
            // 
            // nudWatchSeconds
            // 
            nudWatchSeconds.Anchor = AnchorStyles.Left;
            nudWatchSeconds.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudWatchSeconds.Location = new Point(410, 3);
            nudWatchSeconds.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            nudWatchSeconds.Name = "nudWatchSeconds";
            nudWatchSeconds.Size = new Size(110, 31);
            nudWatchSeconds.TabIndex = 1;
            nudWatchSeconds.Tag = "WatchSeconds";
            nudWatchSeconds.TextAlign = HorizontalAlignment.Right;
            // 
            // lblMinBuyVolSol
            // 
            lblMinBuyVolSol.Anchor = AnchorStyles.Left;
            lblMinBuyVolSol.AutoSize = true;
            lblMinBuyVolSol.Location = new Point(8, 43);
            lblMinBuyVolSol.Margin = new Padding(8, 6, 16, 6);
            lblMinBuyVolSol.Name = "lblMinBuyVolSol";
            lblMinBuyVolSol.Size = new Size(265, 25);
            lblMinBuyVolSol.TabIndex = 2;
            lblMinBuyVolSol.Text = "Min buy volume in window (SOL)";
            // 
            // nudMinBuyVolSol
            // 
            nudMinBuyVolSol.Anchor = AnchorStyles.Left;
            nudMinBuyVolSol.DecimalPlaces = 2;
            nudMinBuyVolSol.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            nudMinBuyVolSol.Location = new Point(410, 40);
            nudMinBuyVolSol.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudMinBuyVolSol.Name = "nudMinBuyVolSol";
            nudMinBuyVolSol.Size = new Size(110, 31);
            nudMinBuyVolSol.TabIndex = 3;
            nudMinBuyVolSol.Tag = "MinBuyVolSol";
            nudMinBuyVolSol.TextAlign = HorizontalAlignment.Right;
            // 
            // lblMinVolAccel
            // 
            lblMinVolAccel.Anchor = AnchorStyles.Left;
            lblMinVolAccel.AutoSize = true;
            lblMinVolAccel.Location = new Point(8, 80);
            lblMinVolAccel.Margin = new Padding(8, 6, 16, 6);
            lblMinVolAccel.Name = "lblMinVolAccel";
            lblMinVolAccel.Size = new Size(353, 25);
            lblMinVolAccel.TabIndex = 4;
            lblMinVolAccel.Text = "Volume growth (2nd half ÷ 1st half)";
            // 
            // nudMinVolAccel
            // 
            nudMinVolAccel.Anchor = AnchorStyles.Left;
            nudMinVolAccel.DecimalPlaces = 1;
            nudMinVolAccel.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            nudMinVolAccel.Location = new Point(410, 77);
            nudMinVolAccel.Name = "nudMinVolAccel";
            nudMinVolAccel.Size = new Size(110, 31);
            nudMinVolAccel.TabIndex = 5;
            nudMinVolAccel.Tag = "MinVolAccel";
            nudMinVolAccel.TextAlign = HorizontalAlignment.Right;
            // 
            // lblMinBuySellRatio
            // 
            lblMinBuySellRatio.Anchor = AnchorStyles.Left;
            lblMinBuySellRatio.AutoSize = true;
            lblMinBuySellRatio.Location = new Point(8, 117);
            lblMinBuySellRatio.Margin = new Padding(8, 6, 16, 6);
            lblMinBuySellRatio.Name = "lblMinBuySellRatio";
            lblMinBuySellRatio.Size = new Size(265, 25);
            lblMinBuySellRatio.TabIndex = 6;
            lblMinBuySellRatio.Text = "Min buy ÷ sell amount ratio";
            // 
            // nudMinBuySellRatio
            // 
            nudMinBuySellRatio.Anchor = AnchorStyles.Left;
            nudMinBuySellRatio.DecimalPlaces = 1;
            nudMinBuySellRatio.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            nudMinBuySellRatio.Location = new Point(410, 114);
            nudMinBuySellRatio.Name = "nudMinBuySellRatio";
            nudMinBuySellRatio.Size = new Size(110, 31);
            nudMinBuySellRatio.TabIndex = 7;
            nudMinBuySellRatio.Tag = "MinBuySellRatio";
            nudMinBuySellRatio.TextAlign = HorizontalAlignment.Right;
            // 
            // lblMinMcapGrowthPct
            // 
            lblMinMcapGrowthPct.Anchor = AnchorStyles.Left;
            lblMinMcapGrowthPct.AutoSize = true;
            lblMinMcapGrowthPct.Location = new Point(8, 154);
            lblMinMcapGrowthPct.Margin = new Padding(8, 6, 16, 6);
            lblMinMcapGrowthPct.Name = "lblMinMcapGrowthPct";
            lblMinMcapGrowthPct.Size = new Size(247, 25);
            lblMinMcapGrowthPct.TabIndex = 8;
            lblMinMcapGrowthPct.Text = "Min mcap rise in window (%)";
            // 
            // nudMinMcapGrowthPct
            // 
            nudMinMcapGrowthPct.Anchor = AnchorStyles.Left;
            nudMinMcapGrowthPct.Location = new Point(410, 151);
            nudMinMcapGrowthPct.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudMinMcapGrowthPct.Name = "nudMinMcapGrowthPct";
            nudMinMcapGrowthPct.Size = new Size(110, 31);
            nudMinMcapGrowthPct.TabIndex = 9;
            nudMinMcapGrowthPct.Tag = "MinMcapGrowthPct";
            nudMinMcapGrowthPct.TextAlign = HorizontalAlignment.Right;
            // 
            // grpOrder
            // 
            grpOrder.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpOrder.Controls.Add(tblOrder);
            grpOrder.Location = new Point(15, 887);
            grpOrder.MinimumSize = new Size(660, 0);
            grpOrder.Name = "grpOrder";
            grpOrder.Padding = new Padding(8, 6, 8, 8);
            grpOrder.Size = new Size(1090, 149);
            grpOrder.TabIndex = 2;
            grpOrder.TabStop = false;
            grpOrder.Text = "Orders";
            // 
            // tblOrder
            // 
            tblOrder.AutoSize = true;
            tblOrder.ColumnCount = 2;
            tblOrder.ColumnStyles.Add(new ColumnStyle());
            tblOrder.ColumnStyles.Add(new ColumnStyle());
            tblOrder.Controls.Add(lblBuySol, 0, 0);
            tblOrder.Controls.Add(nudBuySol, 1, 0);
            tblOrder.Controls.Add(lblSlippagePct, 0, 1);
            tblOrder.Controls.Add(nudSlippagePct, 1, 1);
            tblOrder.Controls.Add(lblPriorityFeeSol, 0, 2);
            tblOrder.Controls.Add(nudPriorityFeeSol, 1, 2);
            tblOrder.Dock = DockStyle.Top;
            tblOrder.Location = new Point(8, 30);
            tblOrder.Name = "tblOrder";
            tblOrder.RowCount = 3;
            tblOrder.RowStyles.Add(new RowStyle());
            tblOrder.RowStyles.Add(new RowStyle());
            tblOrder.RowStyles.Add(new RowStyle());
            tblOrder.Size = new Size(1074, 111);
            tblOrder.TabIndex = 0;
            // 
            // lblBuySol
            // 
            lblBuySol.Anchor = AnchorStyles.Left;
            lblBuySol.AutoSize = true;
            lblBuySol.Location = new Point(8, 6);
            lblBuySol.Margin = new Padding(8, 6, 16, 6);
            lblBuySol.Name = "lblBuySol";
            lblBuySol.Size = new Size(173, 25);
            lblBuySol.TabIndex = 0;
            lblBuySol.Text = "Amount per buy (SOL)";
            // 
            // nudBuySol
            // 
            nudBuySol.Anchor = AnchorStyles.Left;
            nudBuySol.DecimalPlaces = 3;
            nudBuySol.Increment = new decimal(new int[] { 5, 0, 0, 196608 });
            nudBuySol.Location = new Point(300, 3);
            nudBuySol.Minimum = new decimal(new int[] { 1, 0, 0, 196608 });
            nudBuySol.Name = "nudBuySol";
            nudBuySol.Size = new Size(110, 31);
            nudBuySol.TabIndex = 1;
            nudBuySol.Tag = "BuySol";
            nudBuySol.TextAlign = HorizontalAlignment.Right;
            nudBuySol.Value = new decimal(new int[] { 1, 0, 0, 196608 });
            // 
            // lblSlippagePct
            // 
            lblSlippagePct.Anchor = AnchorStyles.Left;
            lblSlippagePct.AutoSize = true;
            lblSlippagePct.Location = new Point(8, 43);
            lblSlippagePct.Margin = new Padding(8, 6, 16, 6);
            lblSlippagePct.Name = "lblSlippagePct";
            lblSlippagePct.Size = new Size(195, 25);
            lblSlippagePct.TabIndex = 2;
            lblSlippagePct.Text = "Slippage (%)  *live";
            // 
            // nudSlippagePct
            // 
            nudSlippagePct.Anchor = AnchorStyles.Left;
            nudSlippagePct.DecimalPlaces = 1;
            nudSlippagePct.Location = new Point(300, 40);
            nudSlippagePct.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
            nudSlippagePct.Name = "nudSlippagePct";
            nudSlippagePct.Size = new Size(110, 31);
            nudSlippagePct.TabIndex = 3;
            nudSlippagePct.Tag = "SlippagePct";
            nudSlippagePct.TextAlign = HorizontalAlignment.Right;
            nudSlippagePct.Value = new decimal(new int[] { 1, 0, 0, 65536 });
            // 
            // lblPriorityFeeSol
            // 
            lblPriorityFeeSol.Anchor = AnchorStyles.Left;
            lblPriorityFeeSol.AutoSize = true;
            lblPriorityFeeSol.Location = new Point(8, 80);
            lblPriorityFeeSol.Margin = new Padding(8, 6, 16, 6);
            lblPriorityFeeSol.Name = "lblPriorityFeeSol";
            lblPriorityFeeSol.Size = new Size(273, 25);
            lblPriorityFeeSol.TabIndex = 4;
            lblPriorityFeeSol.Text = "Priority fee (SOL)  *live";
            // 
            // nudPriorityFeeSol
            // 
            nudPriorityFeeSol.Anchor = AnchorStyles.Left;
            nudPriorityFeeSol.DecimalPlaces = 5;
            nudPriorityFeeSol.Increment = new decimal(new int[] { 1, 0, 0, 262144 });
            nudPriorityFeeSol.Location = new Point(300, 77);
            nudPriorityFeeSol.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            nudPriorityFeeSol.Name = "nudPriorityFeeSol";
            nudPriorityFeeSol.Size = new Size(110, 31);
            nudPriorityFeeSol.TabIndex = 5;
            nudPriorityFeeSol.Tag = "PriorityFeeSol";
            nudPriorityFeeSol.TextAlign = HorizontalAlignment.Right;
            // 
            // grpExit
            // 
            grpExit.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpExit.Controls.Add(tblExit);
            grpExit.Location = new Point(15, 1042);
            grpExit.MinimumSize = new Size(660, 0);
            grpExit.Name = "grpExit";
            grpExit.Padding = new Padding(8, 6, 8, 8);
            grpExit.Size = new Size(1090, 233);
            grpExit.TabIndex = 3;
            grpExit.TabStop = false;
            grpExit.Text = "Exit";
            // 
            // tblExit
            // 
            tblExit.AutoSize = true;
            tblExit.ColumnCount = 2;
            tblExit.ColumnStyles.Add(new ColumnStyle());
            tblExit.ColumnStyles.Add(new ColumnStyle());
            tblExit.Controls.Add(lblTakeProfitPct, 0, 0);
            tblExit.Controls.Add(nudTakeProfitPct, 1, 0);
            tblExit.Controls.Add(lblStopLossPct, 0, 1);
            tblExit.Controls.Add(nudStopLossPct, 1, 1);
            tblExit.Controls.Add(lblMaxHoldSeconds, 0, 2);
            tblExit.Controls.Add(nudMaxHoldSeconds, 1, 2);
            tblExit.Controls.Add(lblExitMinBuySellRatio, 0, 3);
            tblExit.Controls.Add(nudExitMinBuySellRatio, 1, 3);
            tblExit.Controls.Add(lblExitVolDropPct, 0, 4);
            tblExit.Controls.Add(nudExitVolDropPct, 1, 4);
            tblExit.Dock = DockStyle.Top;
            tblExit.Location = new Point(8, 30);
            tblExit.Name = "tblExit";
            tblExit.RowCount = 5;
            tblExit.RowStyles.Add(new RowStyle());
            tblExit.RowStyles.Add(new RowStyle());
            tblExit.RowStyles.Add(new RowStyle());
            tblExit.RowStyles.Add(new RowStyle());
            tblExit.RowStyles.Add(new RowStyle());
            tblExit.Size = new Size(1074, 185);
            tblExit.TabIndex = 0;
            // 
            // lblTakeProfitPct
            // 
            lblTakeProfitPct.Anchor = AnchorStyles.Left;
            lblTakeProfitPct.AutoSize = true;
            lblTakeProfitPct.Location = new Point(8, 6);
            lblTakeProfitPct.Margin = new Padding(8, 6, 16, 6);
            lblTakeProfitPct.Name = "lblTakeProfitPct";
            lblTakeProfitPct.Size = new Size(79, 25);
            lblTakeProfitPct.TabIndex = 0;
            lblTakeProfitPct.Text = "Take profit (%)";
            // 
            // nudTakeProfitPct
            // 
            nudTakeProfitPct.Anchor = AnchorStyles.Left;
            nudTakeProfitPct.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudTakeProfitPct.Location = new Point(625, 3);
            nudTakeProfitPct.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudTakeProfitPct.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudTakeProfitPct.Name = "nudTakeProfitPct";
            nudTakeProfitPct.Size = new Size(110, 31);
            nudTakeProfitPct.TabIndex = 1;
            nudTakeProfitPct.Tag = "TakeProfitPct";
            nudTakeProfitPct.TextAlign = HorizontalAlignment.Right;
            nudTakeProfitPct.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblStopLossPct
            // 
            lblStopLossPct.Anchor = AnchorStyles.Left;
            lblStopLossPct.AutoSize = true;
            lblStopLossPct.Location = new Point(8, 43);
            lblStopLossPct.Margin = new Padding(8, 6, 16, 6);
            lblStopLossPct.Name = "lblStopLossPct";
            lblStopLossPct.Size = new Size(79, 25);
            lblStopLossPct.TabIndex = 2;
            lblStopLossPct.Text = "Stop loss (%)";
            // 
            // nudStopLossPct
            // 
            nudStopLossPct.Anchor = AnchorStyles.Left;
            nudStopLossPct.Location = new Point(625, 40);
            nudStopLossPct.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudStopLossPct.Name = "nudStopLossPct";
            nudStopLossPct.Size = new Size(110, 31);
            nudStopLossPct.TabIndex = 3;
            nudStopLossPct.Tag = "StopLossPct";
            nudStopLossPct.TextAlign = HorizontalAlignment.Right;
            nudStopLossPct.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblMaxHoldSeconds
            // 
            lblMaxHoldSeconds.Anchor = AnchorStyles.Left;
            lblMaxHoldSeconds.AutoSize = true;
            lblMaxHoldSeconds.Location = new Point(8, 80);
            lblMaxHoldSeconds.Margin = new Padding(8, 6, 16, 6);
            lblMaxHoldSeconds.Name = "lblMaxHoldSeconds";
            lblMaxHoldSeconds.Size = new Size(166, 25);
            lblMaxHoldSeconds.TabIndex = 4;
            lblMaxHoldSeconds.Text = "Max holding time (sec)";
            // 
            // nudMaxHoldSeconds
            // 
            nudMaxHoldSeconds.Anchor = AnchorStyles.Left;
            nudMaxHoldSeconds.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudMaxHoldSeconds.Location = new Point(625, 77);
            nudMaxHoldSeconds.Maximum = new decimal(new int[] { 3600, 0, 0, 0 });
            nudMaxHoldSeconds.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudMaxHoldSeconds.Name = "nudMaxHoldSeconds";
            nudMaxHoldSeconds.Size = new Size(110, 31);
            nudMaxHoldSeconds.TabIndex = 5;
            nudMaxHoldSeconds.Tag = "MaxHoldSeconds";
            nudMaxHoldSeconds.TextAlign = HorizontalAlignment.Right;
            nudMaxHoldSeconds.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // lblExitMinBuySellRatio
            // 
            lblExitMinBuySellRatio.Anchor = AnchorStyles.Left;
            lblExitMinBuySellRatio.AutoSize = true;
            lblExitMinBuySellRatio.Location = new Point(8, 117);
            lblExitMinBuySellRatio.Margin = new Padding(8, 6, 16, 6);
            lblExitMinBuySellRatio.Name = "lblExitMinBuySellRatio";
            lblExitMinBuySellRatio.Size = new Size(566, 25);
            lblExitMinBuySellRatio.TabIndex = 6;
            lblExitMinBuySellRatio.Text = "Volume exit: sell if recent buy÷sell is below (0 = off)";
            // 
            // nudExitMinBuySellRatio
            // 
            nudExitMinBuySellRatio.Anchor = AnchorStyles.Left;
            nudExitMinBuySellRatio.DecimalPlaces = 1;
            nudExitMinBuySellRatio.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            nudExitMinBuySellRatio.Location = new Point(625, 114);
            nudExitMinBuySellRatio.Name = "nudExitMinBuySellRatio";
            nudExitMinBuySellRatio.Size = new Size(110, 31);
            nudExitMinBuySellRatio.TabIndex = 7;
            nudExitMinBuySellRatio.Tag = "ExitMinBuySellRatio";
            nudExitMinBuySellRatio.TextAlign = HorizontalAlignment.Right;
            // 
            // lblExitVolDropPct
            // 
            lblExitVolDropPct.Anchor = AnchorStyles.Left;
            lblExitVolDropPct.AutoSize = true;
            lblExitVolDropPct.Location = new Point(8, 154);
            lblExitVolDropPct.Margin = new Padding(8, 6, 16, 6);
            lblExitVolDropPct.Name = "lblExitVolDropPct";
            lblExitVolDropPct.Size = new Size(598, 25);
            lblExitVolDropPct.TabIndex = 8;
            lblExitVolDropPct.Text = "Volume exit: sell if buy volume drops by this % (0 = off)";
            // 
            // nudExitVolDropPct
            // 
            nudExitVolDropPct.Anchor = AnchorStyles.Left;
            nudExitVolDropPct.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudExitVolDropPct.Location = new Point(625, 151);
            nudExitVolDropPct.Name = "nudExitVolDropPct";
            nudExitVolDropPct.Size = new Size(110, 31);
            nudExitVolDropPct.TabIndex = 9;
            nudExitVolDropPct.Tag = "ExitVolDropPct";
            nudExitVolDropPct.TextAlign = HorizontalAlignment.Right;
            // 
            // grpLimit
            // 
            grpLimit.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpLimit.Controls.Add(tblLimit);
            grpLimit.Location = new Point(15, 1281);
            grpLimit.MinimumSize = new Size(660, 0);
            grpLimit.Name = "grpLimit";
            grpLimit.Padding = new Padding(8, 6, 8, 8);
            grpLimit.Size = new Size(1090, 158);
            grpLimit.TabIndex = 4;
            grpLimit.TabStop = false;
            grpLimit.Text = "Limits";
            // 
            // tblLimit
            // 
            tblLimit.AutoSize = true;
            tblLimit.ColumnCount = 2;
            tblLimit.ColumnStyles.Add(new ColumnStyle());
            tblLimit.ColumnStyles.Add(new ColumnStyle());
            tblLimit.Controls.Add(lblMaxOpenPositions, 0, 0);
            tblLimit.Controls.Add(nudMaxOpenPositions, 1, 0);
            tblLimit.Controls.Add(lblMaxTrackedTokens, 0, 1);
            tblLimit.Controls.Add(nudMaxTrackedTokens, 1, 1);
            tblLimit.Controls.Add(lblMaxTotalSpendSol, 0, 2);
            tblLimit.Controls.Add(nudMaxTotalSpendSol, 1, 2);
            tblLimit.Dock = DockStyle.Top;
            tblLimit.Location = new Point(8, 30);
            tblLimit.Name = "tblLimit";
            tblLimit.RowCount = 3;
            tblLimit.RowStyles.Add(new RowStyle());
            tblLimit.RowStyles.Add(new RowStyle());
            tblLimit.RowStyles.Add(new RowStyle());
            tblLimit.Size = new Size(1074, 111);
            tblLimit.TabIndex = 0;
            // 
            // lblMaxOpenPositions
            // 
            lblMaxOpenPositions.Anchor = AnchorStyles.Left;
            lblMaxOpenPositions.AutoSize = true;
            lblMaxOpenPositions.Location = new Point(8, 6);
            lblMaxOpenPositions.Margin = new Padding(8, 6, 16, 6);
            lblMaxOpenPositions.Name = "lblMaxOpenPositions";
            lblMaxOpenPositions.Size = new Size(192, 25);
            lblMaxOpenPositions.TabIndex = 0;
            lblMaxOpenPositions.Text = "Max open positions";
            // 
            // nudMaxOpenPositions
            // 
            nudMaxOpenPositions.Anchor = AnchorStyles.Left;
            nudMaxOpenPositions.Location = new Point(354, 3);
            nudMaxOpenPositions.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudMaxOpenPositions.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMaxOpenPositions.Name = "nudMaxOpenPositions";
            nudMaxOpenPositions.Size = new Size(110, 31);
            nudMaxOpenPositions.TabIndex = 1;
            nudMaxOpenPositions.Tag = "MaxOpenPositions";
            nudMaxOpenPositions.TextAlign = HorizontalAlignment.Right;
            nudMaxOpenPositions.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblMaxTrackedTokens
            // 
            lblMaxTrackedTokens.Anchor = AnchorStyles.Left;
            lblMaxTrackedTokens.AutoSize = true;
            lblMaxTrackedTokens.Location = new Point(8, 43);
            lblMaxTrackedTokens.Margin = new Padding(8, 6, 16, 6);
            lblMaxTrackedTokens.Name = "lblMaxTrackedTokens";
            lblMaxTrackedTokens.Size = new Size(192, 25);
            lblMaxTrackedTokens.TabIndex = 2;
            lblMaxTrackedTokens.Text = "Max watched tokens";
            // 
            // nudMaxTrackedTokens
            // 
            nudMaxTrackedTokens.Anchor = AnchorStyles.Left;
            nudMaxTrackedTokens.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            nudMaxTrackedTokens.Location = new Point(354, 40);
            nudMaxTrackedTokens.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudMaxTrackedTokens.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            nudMaxTrackedTokens.Name = "nudMaxTrackedTokens";
            nudMaxTrackedTokens.Size = new Size(110, 31);
            nudMaxTrackedTokens.TabIndex = 3;
            nudMaxTrackedTokens.Tag = "MaxTrackedTokens";
            nudMaxTrackedTokens.TextAlign = HorizontalAlignment.Right;
            nudMaxTrackedTokens.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblMaxTotalSpendSol
            // 
            lblMaxTotalSpendSol.Anchor = AnchorStyles.Left;
            lblMaxTotalSpendSol.AutoSize = true;
            lblMaxTotalSpendSol.Location = new Point(8, 80);
            lblMaxTotalSpendSol.Margin = new Padding(8, 6, 16, 6);
            lblMaxTotalSpendSol.Name = "lblMaxTotalSpendSol";
            lblMaxTotalSpendSol.Size = new Size(327, 25);
            lblMaxTotalSpendSol.TabIndex = 4;
            lblMaxTotalSpendSol.Text = "Max total spend this run (SOL)  *live";
            // 
            // nudMaxTotalSpendSol
            // 
            nudMaxTotalSpendSol.Anchor = AnchorStyles.Left;
            nudMaxTotalSpendSol.DecimalPlaces = 3;
            nudMaxTotalSpendSol.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            nudMaxTotalSpendSol.Location = new Point(354, 77);
            nudMaxTotalSpendSol.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudMaxTotalSpendSol.Minimum = new decimal(new int[] { 1, 0, 0, 196608 });
            nudMaxTotalSpendSol.Name = "nudMaxTotalSpendSol";
            nudMaxTotalSpendSol.Size = new Size(110, 31);
            nudMaxTotalSpendSol.TabIndex = 5;
            nudMaxTotalSpendSol.Tag = "MaxTotalSpendSol";
            nudMaxTotalSpendSol.TextAlign = HorizontalAlignment.Right;
            nudMaxTotalSpendSol.Value = new decimal(new int[] { 1, 0, 0, 196608 });
            // 
            // grpSim
            // 
            grpSim.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpSim.Controls.Add(tblSim);
            grpSim.Location = new Point(15, 1445);
            grpSim.MinimumSize = new Size(660, 0);
            grpSim.Name = "grpSim";
            grpSim.Padding = new Padding(8, 6, 8, 8);
            grpSim.Size = new Size(1090, 112);
            grpSim.TabIndex = 5;
            grpSim.TabStop = false;
            grpSim.Text = "Paper trading cost assumptions";
            // 
            // tblSim
            // 
            tblSim.AutoSize = true;
            tblSim.ColumnCount = 2;
            tblSim.ColumnStyles.Add(new ColumnStyle());
            tblSim.ColumnStyles.Add(new ColumnStyle());
            tblSim.Controls.Add(lblFeePctPerSide, 0, 0);
            tblSim.Controls.Add(nudFeePctPerSide, 1, 0);
            tblSim.Controls.Add(lblSlipModelPct, 0, 1);
            tblSim.Controls.Add(nudSlipModelPct, 1, 1);
            tblSim.Dock = DockStyle.Top;
            tblSim.Location = new Point(8, 30);
            tblSim.Name = "tblSim";
            tblSim.RowCount = 2;
            tblSim.RowStyles.Add(new RowStyle());
            tblSim.RowStyles.Add(new RowStyle());
            tblSim.Size = new Size(1074, 74);
            tblSim.TabIndex = 0;
            // 
            // lblFeePctPerSide
            // 
            lblFeePctPerSide.Anchor = AnchorStyles.Left;
            lblFeePctPerSide.AutoSize = true;
            lblFeePctPerSide.Location = new Point(8, 6);
            lblFeePctPerSide.Margin = new Padding(8, 6, 16, 6);
            lblFeePctPerSide.Name = "lblFeePctPerSide";
            lblFeePctPerSide.Size = new Size(139, 25);
            lblFeePctPerSide.TabIndex = 0;
            lblFeePctPerSide.Text = "Fee per side (%)";
            // 
            // nudFeePctPerSide
            // 
            nudFeePctPerSide.Anchor = AnchorStyles.Left;
            nudFeePctPerSide.DecimalPlaces = 2;
            nudFeePctPerSide.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            nudFeePctPerSide.Location = new Point(184, 3);
            nudFeePctPerSide.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudFeePctPerSide.Name = "nudFeePctPerSide";
            nudFeePctPerSide.Size = new Size(110, 31);
            nudFeePctPerSide.TabIndex = 1;
            nudFeePctPerSide.Tag = "FeePctPerSide";
            nudFeePctPerSide.TextAlign = HorizontalAlignment.Right;
            // 
            // lblSlipModelPct
            // 
            lblSlipModelPct.Anchor = AnchorStyles.Left;
            lblSlipModelPct.AutoSize = true;
            lblSlipModelPct.Location = new Point(8, 43);
            lblSlipModelPct.Margin = new Padding(8, 6, 16, 6);
            lblSlipModelPct.Name = "lblSlipModelPct";
            lblSlipModelPct.Size = new Size(157, 25);
            lblSlipModelPct.TabIndex = 2;
            lblSlipModelPct.Text = "Slippage per side (%)";
            // 
            // nudSlipModelPct
            // 
            nudSlipModelPct.Anchor = AnchorStyles.Left;
            nudSlipModelPct.DecimalPlaces = 2;
            nudSlipModelPct.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            nudSlipModelPct.Location = new Point(184, 40);
            nudSlipModelPct.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudSlipModelPct.Name = "nudSlipModelPct";
            nudSlipModelPct.Size = new Size(110, 31);
            nudSlipModelPct.TabIndex = 3;
            nudSlipModelPct.Tag = "SlipModelPct";
            nudSlipModelPct.TextAlign = HorizontalAlignment.Right;
            // 
            // grpHolders
            // 
            grpHolders.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpHolders.Controls.Add(tblHolders);
            grpHolders.Location = new Point(15, 1563);
            grpHolders.MinimumSize = new Size(660, 0);
            grpHolders.Name = "grpHolders";
            grpHolders.Padding = new Padding(8, 6, 8, 8);
            grpHolders.Size = new Size(1090, 210);
            grpHolders.TabIndex = 9;
            grpHolders.TabStop = false;
            grpHolders.Text = "Holder conditions";
            // 
            // tblHolders
            // 
            tblHolders.AutoSize = true;
            tblHolders.ColumnCount = 2;
            tblHolders.ColumnStyles.Add(new ColumnStyle());
            tblHolders.ColumnStyles.Add(new ColumnStyle());
            tblHolders.Controls.Add(lblMinHolders, 0, 0);
            tblHolders.Controls.Add(nudMinHolders, 1, 0);
            tblHolders.Controls.Add(lblMaxTopHolderPct, 0, 1);
            tblHolders.Controls.Add(nudMaxTopHolderPct, 1, 1);
            tblHolders.Controls.Add(lblHolderNote, 0, 2);
            tblHolders.Dock = DockStyle.Top;
            tblHolders.Location = new Point(8, 30);
            tblHolders.Name = "tblHolders";
            tblHolders.RowCount = 3;
            tblHolders.RowStyles.Add(new RowStyle());
            tblHolders.RowStyles.Add(new RowStyle());
            tblHolders.RowStyles.Add(new RowStyle());
            tblHolders.Size = new Size(1074, 184);
            tblHolders.TabIndex = 0;
            // 
            // lblMinHolders
            // 
            lblMinHolders.Anchor = AnchorStyles.Left;
            lblMinHolders.AutoSize = true;
            lblMinHolders.Location = new Point(8, 6);
            lblMinHolders.Margin = new Padding(8, 6, 16, 6);
            lblMinHolders.Name = "lblMinHolders";
            lblMinHolders.Size = new Size(313, 25);
            lblMinHolders.TabIndex = 0;
            lblMinHolders.Text = "Min holder wallets (0 = off)";
            // 
            // nudMinHolders
            // 
            nudMinHolders.Anchor = AnchorStyles.Left;
            nudMinHolders.Location = new Point(451, 3);
            nudMinHolders.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudMinHolders.Name = "nudMinHolders";
            nudMinHolders.Size = new Size(110, 31);
            nudMinHolders.TabIndex = 1;
            nudMinHolders.Tag = "MinHolders";
            nudMinHolders.TextAlign = HorizontalAlignment.Right;
            // 
            // lblMaxTopHolderPct
            // 
            lblMaxTopHolderPct.Anchor = AnchorStyles.Left;
            lblMaxTopHolderPct.AutoSize = true;
            lblMaxTopHolderPct.Location = new Point(8, 43);
            lblMaxTopHolderPct.Margin = new Padding(8, 6, 16, 6);
            lblMaxTopHolderPct.Name = "lblMaxTopHolderPct";
            lblMaxTopHolderPct.Size = new Size(424, 25);
            lblMaxTopHolderPct.TabIndex = 0;
            lblMaxTopHolderPct.Text = "Max share of the top wallet % (0 = off)";
            // 
            // nudMaxTopHolderPct
            // 
            nudMaxTopHolderPct.Anchor = AnchorStyles.Left;
            nudMaxTopHolderPct.DecimalPlaces = 1;
            nudMaxTopHolderPct.Location = new Point(451, 40);
            nudMaxTopHolderPct.Name = "nudMaxTopHolderPct";
            nudMaxTopHolderPct.Size = new Size(110, 31);
            nudMaxTopHolderPct.TabIndex = 3;
            nudMaxTopHolderPct.Tag = "MaxTopHolderPct";
            nudMaxTopHolderPct.TextAlign = HorizontalAlignment.Right;
            // 
            // lblHolderNote
            // 
            tblHolders.SetColumnSpan(lblHolderNote, 2);
            lblHolderNote.ForeColor = Color.DimGray;
            lblHolderNote.Location = new Point(8, 80);
            lblHolderNote.Margin = new Padding(8, 6, 8, 4);
            lblHolderNote.MaximumSize = new Size(1090, 100);
            lblHolderNote.Name = "lblHolderNote";
            lblHolderNote.Size = new Size(1000, 100);
            lblHolderNote.TabIndex = 4;
            lblHolderNote.Text = "Automatic, manual and dip buys only trade tokens that pass these.\nHolders are calculated from trades the bot received. Accurate for tokens watched since creation; lower than real for tokens added later.";
            // 
            // grpCopy
            // 
            grpCopy.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpCopy.Controls.Add(tblCopy);
            grpCopy.Location = new Point(15, 1779);
            grpCopy.MinimumSize = new Size(660, 0);
            grpCopy.Name = "grpCopy";
            grpCopy.Padding = new Padding(8, 6, 8, 8);
            grpCopy.Size = new Size(1090, 500);
            grpCopy.TabIndex = 10;
            grpCopy.TabStop = false;
            grpCopy.Text = "Copy wallets";
            // 
            // tblCopy
            // 
            tblCopy.AutoSize = true;
            tblCopy.ColumnCount = 2;
            tblCopy.ColumnStyles.Add(new ColumnStyle());
            tblCopy.ColumnStyles.Add(new ColumnStyle());
            tblCopy.Controls.Add(chkCopyEnabled, 0, 0);
            tblCopy.Controls.Add(lblCopyWallets, 0, 1);
            tblCopy.Controls.Add(txtCopyWallets, 0, 2);
            tblCopy.Controls.Add(lblCopyBuySol, 0, 3);
            tblCopy.Controls.Add(nudCopyBuySol, 1, 3);
            tblCopy.Controls.Add(lblCopyMinTargetSol, 0, 4);
            tblCopy.Controls.Add(nudCopyMinTargetSol, 1, 4);
            tblCopy.Controls.Add(lblCopyMaxMcapSol, 0, 5);
            tblCopy.Controls.Add(nudCopyMaxMcapSol, 1, 5);
            tblCopy.Controls.Add(lblCopyExitSoldPct, 0, 6);
            tblCopy.Controls.Add(nudCopyExitSoldPct, 1, 6);
            tblCopy.Controls.Add(chkCopyUseTpSl, 0, 7);
            tblCopy.Controls.Add(chkCopyMirrorSell, 0, 8);
            tblCopy.Controls.Add(lblCopyNote, 0, 9);
            tblCopy.Dock = DockStyle.Top;
            tblCopy.Location = new Point(8, 30);
            tblCopy.Name = "tblCopy";
            tblCopy.RowCount = 10;
            tblCopy.RowStyles.Add(new RowStyle());
            tblCopy.RowStyles.Add(new RowStyle());
            tblCopy.RowStyles.Add(new RowStyle());
            tblCopy.RowStyles.Add(new RowStyle());
            tblCopy.RowStyles.Add(new RowStyle());
            tblCopy.RowStyles.Add(new RowStyle());
            tblCopy.RowStyles.Add(new RowStyle());
            tblCopy.RowStyles.Add(new RowStyle());
            tblCopy.RowStyles.Add(new RowStyle());
            tblCopy.RowStyles.Add(new RowStyle());
            tblCopy.Size = new Size(1074, 465);
            tblCopy.TabIndex = 0;
            // 
            // chkCopyEnabled
            // 
            chkCopyEnabled.AutoSize = true;
            tblCopy.SetColumnSpan(chkCopyEnabled, 2);
            chkCopyEnabled.Location = new Point(8, 6);
            chkCopyEnabled.Margin = new Padding(8, 6, 8, 3);
            chkCopyEnabled.Name = "chkCopyEnabled";
            chkCopyEnabled.Size = new Size(738, 29);
            chkCopyEnabled.TabIndex = 0;
            chkCopyEnabled.Tag = "CopyEnabled";
            chkCopyEnabled.Text = "Copy wallets — buy when these wallets buy a pump.fun token, sell when they sell";
            chkCopyEnabled.UseVisualStyleBackColor = true;
            // 
            // lblCopyWallets
            // 
            lblCopyWallets.AutoSize = true;
            tblCopy.SetColumnSpan(lblCopyWallets, 2);
            lblCopyWallets.Location = new Point(8, 44);
            lblCopyWallets.Margin = new Padding(8, 6, 8, 3);
            lblCopyWallets.Name = "lblCopyWallets";
            lblCopyWallets.Size = new Size(268, 25);
            lblCopyWallets.TabIndex = 1;
            lblCopyWallets.Text = "Wallets to copy (one per line)";
            // 
            // txtCopyWallets
            // 
            tblCopy.SetColumnSpan(txtCopyWallets, 2);
            txtCopyWallets.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 129);
            txtCopyWallets.Location = new Point(8, 75);
            txtCopyWallets.Margin = new Padding(8, 3, 8, 6);
            txtCopyWallets.Multiline = true;
            txtCopyWallets.Name = "txtCopyWallets";
            txtCopyWallets.ScrollBars = ScrollBars.Vertical;
            txtCopyWallets.Size = new Size(700, 90);
            txtCopyWallets.TabIndex = 2;
            txtCopyWallets.Tag = "CopyWallets";
            // 
            // lblCopyBuySol
            // 
            lblCopyBuySol.Anchor = AnchorStyles.Left;
            lblCopyBuySol.AutoSize = true;
            lblCopyBuySol.Location = new Point(8, 177);
            lblCopyBuySol.Margin = new Padding(8, 6, 16, 6);
            lblCopyBuySol.Name = "lblCopyBuySol";
            lblCopyBuySol.Size = new Size(221, 25);
            lblCopyBuySol.TabIndex = 3;
            lblCopyBuySol.Text = "Amount per copy buy (SOL)";
            // 
            // nudCopyBuySol
            // 
            nudCopyBuySol.Anchor = AnchorStyles.Left;
            nudCopyBuySol.DecimalPlaces = 4;
            nudCopyBuySol.Location = new Point(523, 174);
            nudCopyBuySol.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudCopyBuySol.Minimum = new decimal(new int[] { 1, 0, 0, 262144 });
            nudCopyBuySol.Name = "nudCopyBuySol";
            nudCopyBuySol.Size = new Size(110, 31);
            nudCopyBuySol.TabIndex = 4;
            nudCopyBuySol.Tag = "CopyBuySol";
            nudCopyBuySol.TextAlign = HorizontalAlignment.Right;
            nudCopyBuySol.Value = new decimal(new int[] { 2, 0, 0, 131072 });
            // 
            // lblCopyMinTargetSol
            // 
            lblCopyMinTargetSol.Anchor = AnchorStyles.Left;
            lblCopyMinTargetSol.AutoSize = true;
            lblCopyMinTargetSol.Location = new Point(8, 214);
            lblCopyMinTargetSol.Margin = new Padding(8, 6, 16, 6);
            lblCopyMinTargetSol.Name = "lblCopyMinTargetSol";
            lblCopyMinTargetSol.Size = new Size(337, 25);
            lblCopyMinTargetSol.TabIndex = 5;
            lblCopyMinTargetSol.Text = "Ignore their buys below (SOL)";
            // 
            // nudCopyMinTargetSol
            // 
            nudCopyMinTargetSol.Anchor = AnchorStyles.Left;
            nudCopyMinTargetSol.DecimalPlaces = 2;
            nudCopyMinTargetSol.Location = new Point(523, 211);
            nudCopyMinTargetSol.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudCopyMinTargetSol.Name = "nudCopyMinTargetSol";
            nudCopyMinTargetSol.Size = new Size(110, 31);
            nudCopyMinTargetSol.TabIndex = 6;
            nudCopyMinTargetSol.Tag = "CopyMinTargetSol";
            nudCopyMinTargetSol.TextAlign = HorizontalAlignment.Right;
            nudCopyMinTargetSol.Value = new decimal(new int[] { 5, 0, 0, 65536 });
            // 
            // lblCopyMaxMcapSol
            // 
            lblCopyMaxMcapSol.Anchor = AnchorStyles.Left;
            lblCopyMaxMcapSol.AutoSize = true;
            lblCopyMaxMcapSol.Location = new Point(8, 251);
            lblCopyMaxMcapSol.Margin = new Padding(8, 6, 16, 6);
            lblCopyMaxMcapSol.Name = "lblCopyMaxMcapSol";
            lblCopyMaxMcapSol.Size = new Size(496, 25);
            lblCopyMaxMcapSol.TabIndex = 7;
            lblCopyMaxMcapSol.Text = "Ignore if mcap is above (SOL, 0 = off)";
            // 
            // nudCopyMaxMcapSol
            // 
            nudCopyMaxMcapSol.Anchor = AnchorStyles.Left;
            nudCopyMaxMcapSol.DecimalPlaces = 1;
            nudCopyMaxMcapSol.Location = new Point(523, 248);
            nudCopyMaxMcapSol.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudCopyMaxMcapSol.Name = "nudCopyMaxMcapSol";
            nudCopyMaxMcapSol.Size = new Size(110, 31);
            nudCopyMaxMcapSol.TabIndex = 8;
            nudCopyMaxMcapSol.Tag = "CopyMaxMcapSol";
            nudCopyMaxMcapSol.TextAlign = HorizontalAlignment.Right;
            // 
            // lblCopyExitSoldPct
            // 
            lblCopyExitSoldPct.Anchor = AnchorStyles.Left;
            lblCopyExitSoldPct.AutoSize = true;
            lblCopyExitSoldPct.Location = new Point(8, 288);
            lblCopyExitSoldPct.Margin = new Padding(8, 6, 16, 6);
            lblCopyExitSoldPct.Name = "lblCopyExitSoldPct";
            lblCopyExitSoldPct.Size = new Size(403, 25);
            lblCopyExitSoldPct.TabIndex = 9;
            lblCopyExitSoldPct.Text = "Sell when they sell this share (%) or more";
            // 
            // nudCopyExitSoldPct
            // 
            nudCopyExitSoldPct.Anchor = AnchorStyles.Left;
            nudCopyExitSoldPct.Location = new Point(523, 285);
            nudCopyExitSoldPct.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCopyExitSoldPct.Name = "nudCopyExitSoldPct";
            nudCopyExitSoldPct.Size = new Size(110, 31);
            nudCopyExitSoldPct.TabIndex = 10;
            nudCopyExitSoldPct.Tag = "CopyExitSoldPct";
            nudCopyExitSoldPct.TextAlign = HorizontalAlignment.Right;
            nudCopyExitSoldPct.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // chkCopyUseTpSl
            // 
            chkCopyUseTpSl.AutoSize = true;
            tblCopy.SetColumnSpan(chkCopyUseTpSl, 2);
            chkCopyUseTpSl.Location = new Point(8, 325);
            chkCopyUseTpSl.Margin = new Padding(8, 6, 8, 3);
            chkCopyUseTpSl.Name = "chkCopyUseTpSl";
            chkCopyUseTpSl.Size = new Size(518, 29);
            chkCopyUseTpSl.TabIndex = 11;
            chkCopyUseTpSl.Tag = "CopyUseTpSl";
            chkCopyUseTpSl.Text = "Apply take profit / stop loss to copied positions";
            chkCopyUseTpSl.UseVisualStyleBackColor = true;
            // 
            // chkCopyMirrorSell
            // 
            chkCopyMirrorSell.AutoSize = true;
            tblCopy.SetColumnSpan(chkCopyMirrorSell, 2);
            chkCopyMirrorSell.Location = new Point(8, 363);
            chkCopyMirrorSell.Margin = new Padding(8, 6, 8, 3);
            chkCopyMirrorSell.Name = "chkCopyMirrorSell";
            chkCopyMirrorSell.Size = new Size(218, 29);
            chkCopyMirrorSell.TabIndex = 12;
            chkCopyMirrorSell.Tag = "CopyMirrorSell";
            chkCopyMirrorSell.Text = "Sell when they sell";
            chkCopyMirrorSell.UseVisualStyleBackColor = true;
            // 
            // lblCopyNote
            // 
            tblCopy.SetColumnSpan(lblCopyNote, 2);
            lblCopyNote.ForeColor = Color.DimGray;
            lblCopyNote.Location = new Point(8, 401);
            lblCopyNote.Margin = new Padding(8, 6, 8, 4);
            lblCopyNote.Name = "lblCopyNote";
            lblCopyNote.Size = new Size(1000, 60);
            lblCopyNote.TabIndex = 13;
            lblCopyNote.Text = "Wallet trades arrive through the PumpPortal websocket, so fills are later than theirs. Test in paper mode first. Position and daily loss limits and the buy pause also apply.";
            // 
            // grpRisk
            // 
            grpRisk.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpRisk.Controls.Add(tblRisk);
            grpRisk.Location = new Point(15, 2285);
            grpRisk.MinimumSize = new Size(660, 0);
            grpRisk.Name = "grpRisk";
            grpRisk.Padding = new Padding(8, 6, 8, 8);
            grpRisk.Size = new Size(1090, 300);
            grpRisk.TabIndex = 11;
            grpRisk.TabStop = false;
            grpRisk.Text = "Risk management";
            // 
            // tblRisk
            // 
            tblRisk.AutoSize = true;
            tblRisk.ColumnCount = 2;
            tblRisk.ColumnStyles.Add(new ColumnStyle());
            tblRisk.ColumnStyles.Add(new ColumnStyle());
            tblRisk.Controls.Add(lblTrailingStopPct, 0, 0);
            tblRisk.Controls.Add(nudTrailingStopPct, 1, 0);
            tblRisk.Controls.Add(lblTrailingActivatePct, 0, 1);
            tblRisk.Controls.Add(nudTrailingActivatePct, 1, 1);
            tblRisk.Controls.Add(lblDailyLossLimitSol, 0, 2);
            tblRisk.Controls.Add(nudDailyLossLimitSol, 1, 2);
            tblRisk.Controls.Add(lblMaxConsecutiveLosses, 0, 3);
            tblRisk.Controls.Add(nudMaxConsecutiveLosses, 1, 3);
            tblRisk.Controls.Add(lblLossPauseMinutes, 0, 4);
            tblRisk.Controls.Add(nudLossPauseMinutes, 1, 4);
            tblRisk.Controls.Add(lblRiskNote, 0, 5);
            tblRisk.Dock = DockStyle.Top;
            tblRisk.Location = new Point(8, 30);
            tblRisk.Name = "tblRisk";
            tblRisk.RowCount = 6;
            tblRisk.RowStyles.Add(new RowStyle());
            tblRisk.RowStyles.Add(new RowStyle());
            tblRisk.RowStyles.Add(new RowStyle());
            tblRisk.RowStyles.Add(new RowStyle());
            tblRisk.RowStyles.Add(new RowStyle());
            tblRisk.RowStyles.Add(new RowStyle());
            tblRisk.Size = new Size(1074, 270);
            tblRisk.TabIndex = 0;
            // 
            // lblTrailingStopPct
            // 
            lblTrailingStopPct.Anchor = AnchorStyles.Left;
            lblTrailingStopPct.AutoSize = true;
            lblTrailingStopPct.Location = new Point(8, 6);
            lblTrailingStopPct.Margin = new Padding(8, 6, 16, 6);
            lblTrailingStopPct.Name = "lblTrailingStopPct";
            lblTrailingStopPct.Size = new Size(572, 25);
            lblTrailingStopPct.TabIndex = 0;
            lblTrailingStopPct.Text = "Trailing stop: sell on this drop (%) from the peak (0 = off)";
            // 
            // nudTrailingStopPct
            // 
            nudTrailingStopPct.Anchor = AnchorStyles.Left;
            nudTrailingStopPct.DecimalPlaces = 1;
            nudTrailingStopPct.Location = new Point(599, 3);
            nudTrailingStopPct.Name = "nudTrailingStopPct";
            nudTrailingStopPct.Size = new Size(110, 31);
            nudTrailingStopPct.TabIndex = 1;
            nudTrailingStopPct.Tag = "TrailingStopPct";
            nudTrailingStopPct.TextAlign = HorizontalAlignment.Right;
            // 
            // lblTrailingActivatePct
            // 
            lblTrailingActivatePct.Anchor = AnchorStyles.Left;
            lblTrailingActivatePct.AutoSize = true;
            lblTrailingActivatePct.Location = new Point(8, 43);
            lblTrailingActivatePct.Margin = new Padding(8, 6, 16, 6);
            lblTrailingActivatePct.Name = "lblTrailingActivatePct";
            lblTrailingActivatePct.Size = new Size(443, 25);
            lblTrailingActivatePct.TabIndex = 2;
            lblTrailingActivatePct.Text = "Trailing starts after this profit (%)";
            // 
            // nudTrailingActivatePct
            // 
            nudTrailingActivatePct.Anchor = AnchorStyles.Left;
            nudTrailingActivatePct.DecimalPlaces = 1;
            nudTrailingActivatePct.Location = new Point(599, 40);
            nudTrailingActivatePct.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudTrailingActivatePct.Name = "nudTrailingActivatePct";
            nudTrailingActivatePct.Size = new Size(110, 31);
            nudTrailingActivatePct.TabIndex = 3;
            nudTrailingActivatePct.Tag = "TrailingActivatePct";
            nudTrailingActivatePct.TextAlign = HorizontalAlignment.Right;
            nudTrailingActivatePct.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // lblDailyLossLimitSol
            // 
            lblDailyLossLimitSol.Anchor = AnchorStyles.Left;
            lblDailyLossLimitSol.AutoSize = true;
            lblDailyLossLimitSol.Location = new Point(8, 80);
            lblDailyLossLimitSol.Margin = new Padding(8, 6, 16, 6);
            lblDailyLossLimitSol.Name = "lblDailyLossLimitSol";
            lblDailyLossLimitSol.Size = new Size(310, 25);
            lblDailyLossLimitSol.TabIndex = 4;
            lblDailyLossLimitSol.Text = "Daily loss limit (SOL, 0 = off)";
            // 
            // nudDailyLossLimitSol
            // 
            nudDailyLossLimitSol.Anchor = AnchorStyles.Left;
            nudDailyLossLimitSol.DecimalPlaces = 3;
            nudDailyLossLimitSol.Location = new Point(599, 77);
            nudDailyLossLimitSol.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudDailyLossLimitSol.Name = "nudDailyLossLimitSol";
            nudDailyLossLimitSol.Size = new Size(110, 31);
            nudDailyLossLimitSol.TabIndex = 5;
            nudDailyLossLimitSol.Tag = "DailyLossLimitSol";
            nudDailyLossLimitSol.TextAlign = HorizontalAlignment.Right;
            // 
            // lblMaxConsecutiveLosses
            // 
            lblMaxConsecutiveLosses.Anchor = AnchorStyles.Left;
            lblMaxConsecutiveLosses.AutoSize = true;
            lblMaxConsecutiveLosses.Location = new Point(8, 117);
            lblMaxConsecutiveLosses.Margin = new Padding(8, 6, 16, 6);
            lblMaxConsecutiveLosses.Name = "lblMaxConsecutiveLosses";
            lblMaxConsecutiveLosses.Size = new Size(347, 25);
            lblMaxConsecutiveLosses.TabIndex = 6;
            lblMaxConsecutiveLosses.Text = "Pause after N losses in a row (0 = off)";
            // 
            // nudMaxConsecutiveLosses
            // 
            nudMaxConsecutiveLosses.Anchor = AnchorStyles.Left;
            nudMaxConsecutiveLosses.Location = new Point(599, 114);
            nudMaxConsecutiveLosses.Name = "nudMaxConsecutiveLosses";
            nudMaxConsecutiveLosses.Size = new Size(110, 31);
            nudMaxConsecutiveLosses.TabIndex = 7;
            nudMaxConsecutiveLosses.Tag = "MaxConsecutiveLosses";
            nudMaxConsecutiveLosses.TextAlign = HorizontalAlignment.Right;
            // 
            // lblLossPauseMinutes
            // 
            lblLossPauseMinutes.Anchor = AnchorStyles.Left;
            lblLossPauseMinutes.AutoSize = true;
            lblLossPauseMinutes.Location = new Point(8, 154);
            lblLossPauseMinutes.Margin = new Padding(8, 6, 16, 6);
            lblLossPauseMinutes.Name = "lblLossPauseMinutes";
            lblLossPauseMinutes.Size = new Size(226, 25);
            lblLossPauseMinutes.TabIndex = 8;
            lblLossPauseMinutes.Text = "Pause length after losses (min)";
            // 
            // nudLossPauseMinutes
            // 
            nudLossPauseMinutes.Anchor = AnchorStyles.Left;
            nudLossPauseMinutes.Location = new Point(599, 151);
            nudLossPauseMinutes.Maximum = new decimal(new int[] { 1440, 0, 0, 0 });
            nudLossPauseMinutes.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudLossPauseMinutes.Name = "nudLossPauseMinutes";
            nudLossPauseMinutes.Size = new Size(110, 31);
            nudLossPauseMinutes.TabIndex = 9;
            nudLossPauseMinutes.Tag = "LossPauseMinutes";
            nudLossPauseMinutes.TextAlign = HorizontalAlignment.Right;
            nudLossPauseMinutes.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // lblRiskNote
            // 
            lblRiskNote.AutoSize = true;
            tblRisk.SetColumnSpan(lblRiskNote, 2);
            lblRiskNote.ForeColor = Color.DimGray;
            lblRiskNote.Location = new Point(8, 191);
            lblRiskNote.Margin = new Padding(8, 6, 8, 4);
            lblRiskNote.MaximumSize = new Size(900, 0);
            lblRiskNote.Name = "lblRiskNote";
            lblRiskNote.Size = new Size(898, 75);
            lblRiskNote.TabIndex = 10;
            lblRiskNote.Text = "Trailing stop applies to automatic, manual (with TP/SL) and copied positions. Loss limit and pause apply to automatic, dip and copy buys, not manual buys. P/L is for this run and the daily figure resets at midnight.";
            // 
            // grpOptions
            // 
            grpOptions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpOptions.Controls.Add(flowOptions);
            grpOptions.Location = new Point(15, 2591);
            grpOptions.MinimumSize = new Size(660, 0);
            grpOptions.Name = "grpOptions";
            grpOptions.Padding = new Padding(8, 6, 8, 8);
            grpOptions.Size = new Size(1090, 145);
            grpOptions.TabIndex = 6;
            grpOptions.TabStop = false;
            grpOptions.Text = "Options";
            // 
            // flowOptions
            // 
            flowOptions.AutoSize = true;
            flowOptions.Controls.Add(chkUseDevFilter);
            flowOptions.Controls.Add(chkSkipIfDevSold);
            flowOptions.Controls.Add(chkExitIfDevSells);
            flowOptions.Dock = DockStyle.Top;
            flowOptions.FlowDirection = FlowDirection.TopDown;
            flowOptions.Location = new Point(8, 30);
            flowOptions.Name = "flowOptions";
            flowOptions.Size = new Size(1074, 111);
            flowOptions.TabIndex = 0;
            flowOptions.WrapContents = false;
            // 
            // chkUseDevFilter
            // 
            chkUseDevFilter.AutoSize = true;
            chkUseDevFilter.Checked = true;
            chkUseDevFilter.CheckState = CheckState.Checked;
            chkUseDevFilter.Location = new Point(8, 4);
            chkUseDevFilter.Margin = new Padding(8, 4, 3, 4);
            chkUseDevFilter.Name = "chkUseDevFilter";
            chkUseDevFilter.Size = new Size(517, 29);
            chkUseDevFilter.TabIndex = 0;
            chkUseDevFilter.Tag = "UseDevFilter";
            chkUseDevFilter.Text = "Use developer conditions  (off = volume flow only)";
            chkUseDevFilter.UseVisualStyleBackColor = true;
            chkUseDevFilter.CheckedChanged += chkUseDevFilter_CheckedChanged;
            // 
            // chkSkipIfDevSold
            // 
            chkSkipIfDevSold.AutoSize = true;
            chkSkipIfDevSold.Location = new Point(8, 41);
            chkSkipIfDevSold.Margin = new Padding(8, 4, 3, 4);
            chkSkipIfDevSold.Name = "chkSkipIfDevSold";
            chkSkipIfDevSold.Size = new Size(350, 29);
            chkSkipIfDevSold.TabIndex = 1;
            chkSkipIfDevSold.Tag = "SkipIfDevSold";
            chkSkipIfDevSold.Text = "Do not enter if the developer already sold";
            chkSkipIfDevSold.UseVisualStyleBackColor = true;
            // 
            // chkExitIfDevSells
            // 
            chkExitIfDevSells.AutoSize = true;
            chkExitIfDevSells.Location = new Point(8, 78);
            chkExitIfDevSells.Margin = new Padding(8, 4, 3, 4);
            chkExitIfDevSells.Name = "chkExitIfDevSells";
            chkExitIfDevSells.Size = new Size(302, 29);
            chkExitIfDevSells.TabIndex = 2;
            chkExitIfDevSells.Tag = "ExitIfDevSells";
            chkExitIfDevSells.Text = "Exit at once if the developer sells";
            chkExitIfDevSells.UseVisualStyleBackColor = true;
            // 
            // grpLive
            // 
            grpLive.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpLive.Controls.Add(tblLive);
            grpLive.Location = new Point(15, 2742);
            grpLive.MinimumSize = new Size(660, 0);
            grpLive.Name = "grpLive";
            grpLive.Padding = new Padding(8, 6, 8, 8);
            grpLive.Size = new Size(1090, 201);
            grpLive.TabIndex = 7;
            grpLive.TabStop = false;
            grpLive.Text = "Live trading  (not used in paper mode)";
            // 
            // tblLive
            // 
            tblLive.AutoSize = true;
            tblLive.ColumnCount = 2;
            tblLive.ColumnStyles.Add(new ColumnStyle());
            tblLive.ColumnStyles.Add(new ColumnStyle());
            tblLive.Controls.Add(lblKey, 0, 0);
            tblLive.Controls.Add(txtKey, 1, 0);
            tblLive.Controls.Add(lblRpc, 0, 1);
            tblLive.Controls.Add(txtRpc, 1, 1);
            tblLive.Controls.Add(lblLiveNote, 0, 2);
            tblLive.Dock = DockStyle.Top;
            tblLive.Location = new Point(8, 30);
            tblLive.Name = "tblLive";
            tblLive.RowCount = 3;
            tblLive.RowStyles.Add(new RowStyle());
            tblLive.RowStyles.Add(new RowStyle());
            tblLive.RowStyles.Add(new RowStyle());
            tblLive.Size = new Size(1074, 163);
            tblLive.TabIndex = 0;
            // 
            // lblKey
            // 
            lblKey.Anchor = AnchorStyles.Left;
            lblKey.AutoSize = true;
            lblKey.Location = new Point(8, 6);
            lblKey.Margin = new Padding(8, 6, 16, 6);
            lblKey.Name = "lblKey";
            lblKey.Size = new Size(206, 25);
            lblKey.TabIndex = 0;
            lblKey.Text = "Bot wallet private key (base58)";
            // 
            // txtKey
            // 
            txtKey.Anchor = AnchorStyles.Left;
            txtKey.Location = new Point(278, 3);
            txtKey.Name = "txtKey";
            txtKey.Size = new Size(460, 31);
            txtKey.TabIndex = 1;
            txtKey.UseSystemPasswordChar = true;
            // 
            // lblRpc
            // 
            lblRpc.Anchor = AnchorStyles.Left;
            lblRpc.AutoSize = true;
            lblRpc.Location = new Point(8, 43);
            lblRpc.Margin = new Padding(8, 6, 16, 6);
            lblRpc.Name = "lblRpc";
            lblRpc.Size = new Size(251, 25);
            lblRpc.TabIndex = 2;
            lblRpc.Text = "RPC URL  (also used for CA check)";
            // 
            // txtRpc
            // 
            txtRpc.Anchor = AnchorStyles.Left;
            txtRpc.Location = new Point(278, 40);
            txtRpc.Name = "txtRpc";
            txtRpc.Size = new Size(460, 31);
            txtRpc.TabIndex = 3;
            txtRpc.Text = "https://api.mainnet-beta.solana.com";
            // 
            // lblLiveNote
            // 
            tblLive.SetColumnSpan(lblLiveNote, 2);
            lblLiveNote.ForeColor = Color.Firebrick;
            lblLiveNote.Location = new Point(8, 78);
            lblLiveNote.Margin = new Padding(8, 4, 3, 4);
            lblLiveNote.Name = "lblLiveNote";
            lblLiveNote.Size = new Size(1074, 81);
            lblLiveNote.TabIndex = 4;
            lblLiveNote.Text = "* The key is not saved in settings. If empty, the PUMPBOT_PRIVATE_KEY environment variable is used.\n* Use a new bot-only wallet with a small amount you can afford to lose. Never enter your main wallet key.\n* The public RPC is slow and limited. Use your own RPC URL if you can.";
            // 
            // flowSaveButtons
            // 
            flowSaveButtons.AutoSize = true;
            flowSaveButtons.Controls.Add(btnSave);
            flowSaveButtons.Controls.Add(btnReset);
            flowSaveButtons.Controls.Add(btnPresetVolume);
            flowSaveButtons.Location = new Point(15, 2949);
            flowSaveButtons.Name = "flowSaveButtons";
            flowSaveButtons.Size = new Size(571, 60);
            flowSaveButtons.TabIndex = 8;
            // 
            // btnSave
            // 
            btnSave.AutoSize = true;
            btnSave.Location = new Point(8, 16);
            btnSave.Margin = new Padding(8, 16, 8, 3);
            btnSave.Name = "btnSave";
            btnSave.Padding = new Padding(12, 3, 12, 3);
            btnSave.Size = new Size(124, 41);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save settings";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnReset
            // 
            btnReset.AutoSize = true;
            btnReset.Location = new Point(143, 16);
            btnReset.Margin = new Padding(3, 16, 3, 3);
            btnReset.Name = "btnReset";
            btnReset.Padding = new Padding(12, 3, 12, 3);
            btnReset.Size = new Size(136, 41);
            btnReset.TabIndex = 1;
            btnReset.Text = "Defaults";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnPresetVolume
            // 
            btnPresetVolume.AutoSize = true;
            btnPresetVolume.Location = new Point(306, 16);
            btnPresetVolume.Margin = new Padding(24, 16, 3, 3);
            btnPresetVolume.Name = "btnPresetVolume";
            btnPresetVolume.Padding = new Padding(12, 3, 12, 3);
            btnPresetVolume.Size = new Size(262, 41);
            btnPresetVolume.TabIndex = 2;
            btnPresetVolume.Text = "Fill volume-based preset";
            btnPresetVolume.UseVisualStyleBackColor = true;
            btnPresetVolume.Click += btnPresetVolume_Click;
            // 
            // tabCa
            // 
            tabCa.BackColor = Color.Khaki;
            tabCa.Controls.Add(tblCa);
            tabCa.Location = new Point(4, 34);
            tabCa.Name = "tabCa";
            tabCa.Padding = new Padding(6);
            tabCa.Size = new Size(1166, 865);
            tabCa.TabIndex = 2;
            tabCa.Text = "CA check";
            // 
            // tblCa
            // 
            tblCa.ColumnCount = 1;
            tblCa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblCa.Controls.Add(flowCaInput, 0, 0);
            tblCa.Controls.Add(lblCaHelp, 0, 1);
            tblCa.Controls.Add(lblCaVerdict, 0, 2);
            tblCa.Controls.Add(lblCaDetail, 0, 3);
            tblCa.Controls.Add(lvCa, 0, 4);
            tblCa.Controls.Add(flowCaButtons, 0, 5);
            tblCa.Dock = DockStyle.Fill;
            tblCa.Location = new Point(6, 6);
            tblCa.Name = "tblCa";
            tblCa.RowCount = 6;
            tblCa.RowStyles.Add(new RowStyle());
            tblCa.RowStyles.Add(new RowStyle());
            tblCa.RowStyles.Add(new RowStyle());
            tblCa.RowStyles.Add(new RowStyle());
            tblCa.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblCa.RowStyles.Add(new RowStyle());
            tblCa.Size = new Size(1154, 853);
            tblCa.TabIndex = 0;
            // 
            // flowCaInput
            // 
            flowCaInput.AutoSize = true;
            flowCaInput.Controls.Add(lblCaTitle);
            flowCaInput.Controls.Add(txtCa);
            flowCaInput.Controls.Add(btnCaPaste);
            flowCaInput.Controls.Add(btnCaVerify);
            flowCaInput.Dock = DockStyle.Fill;
            flowCaInput.Location = new Point(0, 0);
            flowCaInput.Margin = new Padding(0);
            flowCaInput.Name = "flowCaInput";
            flowCaInput.Size = new Size(1154, 43);
            flowCaInput.TabIndex = 0;
            // 
            // lblCaTitle
            // 
            lblCaTitle.Anchor = AnchorStyles.Left;
            lblCaTitle.AutoSize = true;
            lblCaTitle.Font = new Font("Malgun Gothic", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 129);
            lblCaTitle.Location = new Point(3, 10);
            lblCaTitle.Margin = new Padding(3, 6, 8, 3);
            lblCaTitle.Name = "lblCaTitle";
            lblCaTitle.Size = new Size(134, 25);
            lblCaTitle.TabIndex = 0;
            lblCaTitle.Text = "Token address (CA)";
            // 
            // txtCa
            // 
            txtCa.Location = new Point(148, 3);
            txtCa.Name = "txtCa";
            txtCa.Size = new Size(520, 31);
            txtCa.TabIndex = 1;
            txtCa.KeyDown += txtCa_KeyDown;
            // 
            // btnCaPaste
            // 
            btnCaPaste.AutoSize = true;
            btnCaPaste.Location = new Point(674, 3);
            btnCaPaste.Name = "btnCaPaste";
            btnCaPaste.Padding = new Padding(8, 1, 8, 1);
            btnCaPaste.Size = new Size(110, 37);
            btnCaPaste.TabIndex = 2;
            btnCaPaste.Text = "Paste";
            btnCaPaste.UseVisualStyleBackColor = true;
            btnCaPaste.Click += btnCaPaste_Click;
            // 
            // btnCaVerify
            // 
            btnCaVerify.AutoSize = true;
            btnCaVerify.BackColor = Color.Gold;
            btnCaVerify.Font = new Font("Malgun Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 129);
            btnCaVerify.Location = new Point(790, 3);
            btnCaVerify.Name = "btnCaVerify";
            btnCaVerify.Padding = new Padding(12, 1, 12, 1);
            btnCaVerify.Size = new Size(112, 37);
            btnCaVerify.TabIndex = 3;
            btnCaVerify.Text = "CA check";
            btnCaVerify.UseVisualStyleBackColor = false;
            btnCaVerify.Click += btnCaVerify_Click;
            // 
            // lblCaHelp
            // 
            lblCaHelp.AutoSize = true;
            lblCaHelp.ForeColor = Color.DimGray;
            lblCaHelp.Location = new Point(3, 47);
            lblCaHelp.Margin = new Padding(3, 4, 3, 8);
            lblCaHelp.MaximumSize = new Size(900, 0);
            lblCaHelp.Name = "lblCaHelp";
            lblCaHelp.Size = new Size(892, 50);
            lblCaHelp.TabIndex = 1;
            lblCaHelp.Text = "Paste an address or pump.fun / solscan link to check mint and freeze authority, extensions and holder concentration on chain. Uses the RPC URL from Settings; read only, no key needed.";
            // 
            // lblCaVerdict
            // 
            lblCaVerdict.AutoSize = true;
            lblCaVerdict.Font = new Font("Malgun Gothic", 13F, FontStyle.Bold, GraphicsUnit.Point, 129);
            lblCaVerdict.Location = new Point(3, 109);
            lblCaVerdict.Margin = new Padding(3, 4, 3, 2);
            lblCaVerdict.Name = "lblCaVerdict";
            lblCaVerdict.Size = new Size(477, 36);
            lblCaVerdict.TabIndex = 2;
            lblCaVerdict.Text = "Enter an address and press [Verify CA]";
            // 
            // lblCaDetail
            // 
            lblCaDetail.AutoSize = true;
            lblCaDetail.ForeColor = Color.DimGray;
            lblCaDetail.Location = new Point(3, 149);
            lblCaDetail.Margin = new Padding(3, 2, 3, 6);
            lblCaDetail.MaximumSize = new Size(900, 0);
            lblCaDetail.Name = "lblCaDetail";
            lblCaDetail.Size = new Size(0, 25);
            lblCaDetail.TabIndex = 3;
            // 
            // lvCa
            // 
            lvCa.Columns.AddRange(new ColumnHeader[] { lvCaColName, lvCaColValue, lvCaColLevel, lvCaColNote });
            lvCa.Dock = DockStyle.Fill;
            lvCa.FullRowSelect = true;
            lvCa.GridLines = true;
            lvCa.Location = new Point(3, 183);
            lvCa.Name = "lvCa";
            lvCa.Size = new Size(1148, 584);
            lvCa.TabIndex = 4;
            lvCa.UseCompatibleStateImageBehavior = false;
            lvCa.View = View.Details;
            // 
            // lvCaColName
            // 
            lvCaColName.Name = "lvCaColName";
            lvCaColName.Text = "Item";
            lvCaColName.Width = 170;
            // 
            // lvCaColValue
            // 
            lvCaColValue.Name = "lvCaColValue";
            lvCaColValue.Text = "Value";
            lvCaColValue.Width = 300;
            // 
            // lvCaColLevel
            // 
            lvCaColLevel.Name = "lvCaColLevel";
            lvCaColLevel.Text = "Result";
            lvCaColLevel.Width = 80;
            // 
            // lvCaColNote
            // 
            lvCaColNote.Name = "lvCaColNote";
            lvCaColNote.Text = "Explanation";
            lvCaColNote.Width = 520;
            // 
            // flowCaButtons
            // 
            flowCaButtons.AutoSize = true;
            flowCaButtons.Controls.Add(btnCaSolscan);
            flowCaButtons.Controls.Add(btnCaPump);
            flowCaButtons.Controls.Add(btnCaCopy);
            flowCaButtons.Controls.Add(btnCaPin);
            flowCaButtons.Controls.Add(lblCaWarn);
            flowCaButtons.Dock = DockStyle.Fill;
            flowCaButtons.Location = new Point(0, 776);
            flowCaButtons.Margin = new Padding(0, 6, 0, 0);
            flowCaButtons.Name = "flowCaButtons";
            flowCaButtons.Size = new Size(1154, 77);
            flowCaButtons.TabIndex = 5;
            // 
            // btnCaSolscan
            // 
            btnCaSolscan.AutoSize = true;
            btnCaSolscan.Location = new Point(3, 3);
            btnCaSolscan.Name = "btnCaSolscan";
            btnCaSolscan.Padding = new Padding(8, 1, 8, 1);
            btnCaSolscan.Size = new Size(183, 37);
            btnCaSolscan.TabIndex = 0;
            btnCaSolscan.Text = "View on Solscan";
            btnCaSolscan.UseVisualStyleBackColor = true;
            btnCaSolscan.Click += btnCaSolscan_Click;
            // 
            // btnCaPump
            // 
            btnCaPump.AutoSize = true;
            btnCaPump.Location = new Point(192, 3);
            btnCaPump.Name = "btnCaPump";
            btnCaPump.Padding = new Padding(8, 1, 8, 1);
            btnCaPump.Size = new Size(200, 37);
            btnCaPump.TabIndex = 1;
            btnCaPump.Text = "View on pump.fun";
            btnCaPump.UseVisualStyleBackColor = true;
            btnCaPump.Click += btnCaPump_Click;
            // 
            // btnCaCopy
            // 
            btnCaCopy.AutoSize = true;
            btnCaCopy.Location = new Point(398, 3);
            btnCaCopy.Name = "btnCaCopy";
            btnCaCopy.Padding = new Padding(8, 1, 8, 1);
            btnCaCopy.Size = new Size(116, 37);
            btnCaCopy.TabIndex = 2;
            btnCaCopy.Text = "Copy address";
            btnCaCopy.UseVisualStyleBackColor = true;
            btnCaCopy.Click += btnCaCopy_Click;
            // 
            // btnCaPin
            // 
            btnCaPin.AutoSize = true;
            btnCaPin.Location = new Point(520, 3);
            btnCaPin.Name = "btnCaPin";
            btnCaPin.Padding = new Padding(8, 1, 8, 1);
            btnCaPin.Size = new Size(200, 37);
            btnCaPin.TabIndex = 3;
            btnCaPin.Text = "Pin this token";
            btnCaPin.UseVisualStyleBackColor = true;
            btnCaPin.Click += btnCaPin_Click;
            // 
            // lblCaWarn
            // 
            lblCaWarn.Anchor = AnchorStyles.Left;
            lblCaWarn.AutoSize = true;
            lblCaWarn.ForeColor = Color.Firebrick;
            lblCaWarn.Location = new Point(16, 49);
            lblCaWarn.Margin = new Padding(16, 6, 3, 3);
            lblCaWarn.Name = "lblCaWarn";
            lblCaWarn.Size = new Size(895, 25);
            lblCaWarn.TabIndex = 3;
            lblCaWarn.Text = "* Anyone can copy a token name or ticker. Check that the CA matches the official one character by character.";
            // 
            // tabLog
            // 
            tabLog.Controls.Add(txtLog);
            tabLog.Controls.Add(flowLogButtons);
            tabLog.Location = new Point(4, 34);
            tabLog.Name = "tabLog";
            tabLog.Padding = new Padding(6);
            tabLog.Size = new Size(1166, 865);
            tabLog.TabIndex = 3;
            tabLog.Text = "Log";
            tabLog.UseVisualStyleBackColor = true;
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.Khaki;
            txtLog.Dock = DockStyle.Fill;
            txtLog.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 129);
            txtLog.Location = new Point(6, 6);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(1154, 802);
            txtLog.TabIndex = 0;
            // 
            // flowLogButtons
            // 
            flowLogButtons.AutoSize = true;
            flowLogButtons.BackColor = Color.LightGray;
            flowLogButtons.Controls.Add(btnClearLog);
            flowLogButtons.Controls.Add(btnCsv);
            flowLogButtons.Controls.Add(chkDump);
            flowLogButtons.Dock = DockStyle.Bottom;
            flowLogButtons.Location = new Point(6, 808);
            flowLogButtons.Name = "flowLogButtons";
            flowLogButtons.Padding = new Padding(0, 6, 0, 0);
            flowLogButtons.Size = new Size(1154, 51);
            flowLogButtons.TabIndex = 1;
            // 
            // btnClearLog
            // 
            btnClearLog.AutoSize = true;
            btnClearLog.Location = new Point(3, 9);
            btnClearLog.Name = "btnClearLog";
            btnClearLog.Padding = new Padding(8, 2, 8, 2);
            btnClearLog.Size = new Size(134, 39);
            btnClearLog.TabIndex = 0;
            btnClearLog.Text = "Clear log";
            btnClearLog.UseVisualStyleBackColor = true;
            btnClearLog.Click += btnClearLog_Click;
            // 
            // btnCsv
            // 
            btnCsv.AutoSize = true;
            btnCsv.Location = new Point(143, 9);
            btnCsv.Name = "btnCsv";
            btnCsv.Padding = new Padding(8, 2, 8, 2);
            btnCsv.Size = new Size(248, 39);
            btnCsv.TabIndex = 1;
            btnCsv.Text = "Open trade log (trades.csv)";
            btnCsv.UseVisualStyleBackColor = true;
            btnCsv.Click += btnCsv_Click;
            // 
            // chkDump
            // 
            chkDump.AutoSize = true;
            chkDump.Location = new Point(410, 13);
            chkDump.Margin = new Padding(16, 7, 3, 3);
            chkDump.Name = "chkDump";
            chkDump.Size = new Size(350, 29);
            chkDump.TabIndex = 2;
            chkDump.Text = "Show 30 raw messages (from next start)";
            chkDump.UseVisualStyleBackColor = true;
            // 
            // tblTop
            // 
            tblTop.AutoSize = true;
            tblTop.BackColor = Color.Khaki;
            tblTop.ColumnCount = 2;
            tblTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 177F));
            tblTop.Controls.Add(flowBar, 0, 0);
            tblTop.Controls.Add(lblMode, 0, 1);
            tblTop.Controls.Add(picLink, 1, 0);
            tblTop.Dock = DockStyle.Top;
            tblTop.Location = new Point(0, 0);
            tblTop.Name = "tblTop";
            tblTop.Padding = new Padding(10, 8, 10, 4);
            tblTop.RowCount = 2;
            tblTop.RowStyles.Add(new RowStyle());
            tblTop.RowStyles.Add(new RowStyle());
            tblTop.Size = new Size(1174, 151);
            tblTop.TabIndex = 2;
            // 
            // flowBar
            // 
            flowBar.AutoSize = true;
            flowBar.BackColor = Color.Khaki;
            flowBar.Controls.Add(rbPaper);
            flowBar.Controls.Add(rbLive);
            flowBar.Controls.Add(btnStart);
            flowBar.Controls.Add(btnStop);
            flowBar.Controls.Add(btnCloseAll);
            flowBar.Controls.Add(chkPause);
            flowBar.Dock = DockStyle.Fill;
            flowBar.Location = new Point(10, 8);
            flowBar.Margin = new Padding(0);
            flowBar.Name = "flowBar";
            flowBar.Size = new Size(977, 106);
            flowBar.TabIndex = 0;
            // 
            // rbPaper
            // 
            rbPaper.AutoSize = true;
            rbPaper.Checked = true;
            rbPaper.Location = new Point(3, 8);
            rbPaper.Margin = new Padding(3, 8, 16, 3);
            rbPaper.Name = "rbPaper";
            rbPaper.Size = new Size(245, 29);
            rbPaper.TabIndex = 0;
            rbPaper.TabStop = true;
            rbPaper.Text = "Paper trading (no real orders)";
            rbPaper.UseVisualStyleBackColor = true;
            rbPaper.CheckedChanged += rbMode_CheckedChanged;
            // 
            // rbLive
            // 
            rbLive.AutoSize = true;
            rbLive.ForeColor = Color.Firebrick;
            rbLive.Location = new Point(267, 8);
            rbLive.Margin = new Padding(3, 8, 24, 3);
            rbLive.Name = "rbLive";
            rbLive.Size = new Size(209, 29);
            rbLive.TabIndex = 1;
            rbLive.Text = "Live trading (real money)";
            rbLive.UseVisualStyleBackColor = true;
            // 
            // btnStart
            // 
            btnStart.AutoSize = true;
            btnStart.BackColor = Color.Gold;
            btnStart.Font = new Font("Malgun Gothic", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 129);
            btnStart.Location = new Point(503, 3);
            btnStart.MinimumSize = new Size(0, 34);
            btnStart.Name = "btnStart";
            btnStart.Padding = new Padding(12, 2, 12, 2);
            btnStart.Size = new Size(110, 39);
            btnStart.TabIndex = 2;
            btnStart.Text = "▶ Start";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.AutoSize = true;
            btnStop.Location = new Point(619, 3);
            btnStop.MinimumSize = new Size(0, 34);
            btnStop.Name = "btnStop";
            btnStop.Padding = new Padding(12, 2, 12, 2);
            btnStop.Size = new Size(106, 39);
            btnStop.TabIndex = 3;
            btnStop.Text = "■ Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // btnCloseAll
            // 
            btnCloseAll.AutoSize = true;
            btnCloseAll.Location = new Point(731, 3);
            btnCloseAll.MinimumSize = new Size(0, 34);
            btnCloseAll.Name = "btnCloseAll";
            btnCloseAll.Padding = new Padding(10, 2, 10, 2);
            btnCloseAll.Size = new Size(162, 39);
            btnCloseAll.TabIndex = 4;
            btnCloseAll.Text = "Sell all positions";
            btnCloseAll.UseVisualStyleBackColor = true;
            btnCloseAll.Click += btnCloseAll_Click;
            // 
            // chkPause
            // 
            chkPause.AutoSize = true;
            chkPause.Location = new Point(16, 53);
            chkPause.Margin = new Padding(16, 8, 3, 3);
            chkPause.Name = "chkPause";
            chkPause.Size = new Size(194, 29);
            chkPause.TabIndex = 5;
            chkPause.Text = "Pause new buys";
            chkPause.UseVisualStyleBackColor = true;
            chkPause.CheckedChanged += chkPause_CheckedChanged;
            // 
            // lblMode
            // 
            lblMode.AutoSize = true;
            lblMode.BackColor = Color.Khaki;
            lblMode.ForeColor = Color.DimGray;
            lblMode.Location = new Point(14, 118);
            lblMode.Margin = new Padding(4);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(80, 25);
            lblMode.TabIndex = 1;
            lblMode.Text = "lblMode";
            // 
            // picLink
            // 
            picLink.BackColor = Color.Khaki;
            picLink.Dock = DockStyle.Fill;
            picLink.Image = (Image)resources.GetObject("picLink.Image");
            picLink.Location = new Point(990, 11);
            picLink.Name = "picLink";
            picLink.Size = new Size(171, 100);
            picLink.SizeMode = PictureBoxSizeMode.CenterImage;
            picLink.TabIndex = 2;
            picLink.TabStop = false;
            picLink.Click += pictureBox1_Click;
            // 
            // statusStrip
            // 
            statusStrip.BackColor = SystemColors.ActiveCaption;
            statusStrip.ImageScalingSize = new Size(24, 24);
            statusStrip.Items.AddRange(new ToolStripItem[] { stConn, stCounts, stPnl });
            statusStrip.Location = new Point(0, 1054);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1174, 30);
            statusStrip.SizingGrip = false;
            statusStrip.TabIndex = 3;
            // 
            // stConn
            // 
            stConn.Margin = new Padding(8, 3, 16, 2);
            stConn.Name = "stConn";
            stConn.Size = new Size(90, 25);
            stConn.Text = "○ Stopped";
            // 
            // stCounts
            // 
            stCounts.Margin = new Padding(0, 3, 16, 2);
            stCounts.Name = "stCounts";
            stCounts.Size = new Size(0, 25);
            // 
            // stPnl
            // 
            stPnl.Name = "stPnl";
            stPnl.Size = new Size(1029, 23);
            stPnl.Spring = true;
            stPnl.TextAlign = ContentAlignment.MiddleRight;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1174, 1084);
            Controls.Add(tabs);
            Controls.Add(tblTop);
            Controls.Add(statusStrip);
            Font = new Font("Malgun Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 129);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(900, 620);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pump.Fun Bot (paper / live)";
            FormClosing += MainForm_FormClosing;
            ctxList.ResumeLayout(false);
            tabs.ResumeLayout(false);
            tabDash.ResumeLayout(false);
            tabDash.PerformLayout();
            tblDash.ResumeLayout(false);
            tblDash.PerformLayout();
            pnlManual.ResumeLayout(false);
            pnlManual.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudManualSol).EndInit();
            pnlAddWatch.ResumeLayout(false);
            pnlAddWatch.PerformLayout();
            tabSettings.ResumeLayout(false);
            flowSettings.ResumeLayout(false);
            flowSettings.PerformLayout();
            grpSource.ResumeLayout(false);
            grpSource.PerformLayout();
            tblSource.ResumeLayout(false);
            tblSource.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudExistMinMcapSol).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudExistMaxMcapSol).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudScanIntervalSec).EndInit();
            grpEntry.ResumeLayout(false);
            grpEntry.PerformLayout();
            tblEntry.ResumeLayout(false);
            tblEntry.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMinDevBuySol).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxDevBuySol).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudObserveSeconds).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMinBuysInObserve).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMinUniqueBuyers).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxEntryMarketCapSol).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMinEntryMarketCapSol).EndInit();
            grpVolume.ResumeLayout(false);
            grpVolume.PerformLayout();
            tblVolume.ResumeLayout(false);
            tblVolume.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudWatchSeconds).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMinBuyVolSol).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMinVolAccel).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMinBuySellRatio).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMinMcapGrowthPct).EndInit();
            grpOrder.ResumeLayout(false);
            grpOrder.PerformLayout();
            tblOrder.ResumeLayout(false);
            tblOrder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudBuySol).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSlippagePct).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPriorityFeeSol).EndInit();
            grpExit.ResumeLayout(false);
            grpExit.PerformLayout();
            tblExit.ResumeLayout(false);
            tblExit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudTakeProfitPct).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStopLossPct).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxHoldSeconds).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudExitMinBuySellRatio).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudExitVolDropPct).EndInit();
            grpLimit.ResumeLayout(false);
            grpLimit.PerformLayout();
            tblLimit.ResumeLayout(false);
            tblLimit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMaxOpenPositions).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxTrackedTokens).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxTotalSpendSol).EndInit();
            grpSim.ResumeLayout(false);
            grpSim.PerformLayout();
            tblSim.ResumeLayout(false);
            tblSim.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudFeePctPerSide).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSlipModelPct).EndInit();
            grpHolders.ResumeLayout(false);
            grpHolders.PerformLayout();
            tblHolders.ResumeLayout(false);
            tblHolders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMinHolders).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxTopHolderPct).EndInit();
            grpCopy.ResumeLayout(false);
            grpCopy.PerformLayout();
            tblCopy.ResumeLayout(false);
            tblCopy.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCopyBuySol).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCopyMinTargetSol).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCopyMaxMcapSol).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCopyExitSoldPct).EndInit();
            grpRisk.ResumeLayout(false);
            grpRisk.PerformLayout();
            tblRisk.ResumeLayout(false);
            tblRisk.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudTrailingStopPct).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTrailingActivatePct).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDailyLossLimitSol).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxConsecutiveLosses).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudLossPauseMinutes).EndInit();
            grpOptions.ResumeLayout(false);
            grpOptions.PerformLayout();
            flowOptions.ResumeLayout(false);
            flowOptions.PerformLayout();
            grpLive.ResumeLayout(false);
            grpLive.PerformLayout();
            tblLive.ResumeLayout(false);
            tblLive.PerformLayout();
            flowSaveButtons.ResumeLayout(false);
            flowSaveButtons.PerformLayout();
            tabCa.ResumeLayout(false);
            tblCa.ResumeLayout(false);
            tblCa.PerformLayout();
            flowCaInput.ResumeLayout(false);
            flowCaInput.PerformLayout();
            flowCaButtons.ResumeLayout(false);
            flowCaButtons.PerformLayout();
            tabLog.ResumeLayout(false);
            tabLog.PerformLayout();
            flowLogButtons.ResumeLayout(false);
            flowLogButtons.PerformLayout();
            tblTop.ResumeLayout(false);
            tblTop.PerformLayout();
            flowBar.ResumeLayout(false);
            flowBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLink).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer tmrRefresh;
        private System.Windows.Forms.ContextMenuStrip ctxList;
        private System.Windows.Forms.ToolStripMenuItem miCopyMint;
        private System.Windows.Forms.ToolStripMenuItem miVerifyMint;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabDash;
        private System.Windows.Forms.TableLayoutPanel tblDash;
        private System.Windows.Forms.Label lblCapPos;
        private PumpBot.BufferedListView lvPos;
        private System.Windows.Forms.ColumnHeader lvPosColSymbol;
        private System.Windows.Forms.ColumnHeader lvPosColMint;
        private System.Windows.Forms.ColumnHeader lvPosColHeld;
        private System.Windows.Forms.ColumnHeader lvPosColEntryMcap;
        private System.Windows.Forms.ColumnHeader lvPosColMcap;
        private System.Windows.Forms.ColumnHeader lvPosColPnlPct;
        private System.Windows.Forms.ColumnHeader lvPosColSolIn;
        private System.Windows.Forms.ColumnHeader lvPosColState;
        private System.Windows.Forms.Label lblCapTok;
        private PumpBot.BufferedListView lvTok;
        private System.Windows.Forms.ColumnHeader lvTokColSymbol;
        private System.Windows.Forms.ColumnHeader lvTokColMint;
        private System.Windows.Forms.ColumnHeader lvTokColAge;
        private System.Windows.Forms.ColumnHeader lvTokColMcap;
        private System.Windows.Forms.ColumnHeader lvTokColBuys;
        private System.Windows.Forms.ColumnHeader lvTokColSells;
        private System.Windows.Forms.ColumnHeader lvTokColBuyers;
        private System.Windows.Forms.ColumnHeader lvTokColState;
        private System.Windows.Forms.Label lblCapClosed;
        private PumpBot.BufferedListView lvClosed;
        private System.Windows.Forms.ColumnHeader lvClosedColSymbol;
        private System.Windows.Forms.ColumnHeader lvClosedColMode;
        private System.Windows.Forms.ColumnHeader lvClosedColReason;
        private System.Windows.Forms.ColumnHeader lvClosedColHeld;
        private System.Windows.Forms.ColumnHeader lvClosedColEntryMcap;
        private System.Windows.Forms.ColumnHeader lvClosedColExitMcap;
        private System.Windows.Forms.ColumnHeader lvClosedColPnlSol;
        private System.Windows.Forms.ColumnHeader lvClosedColPnlPct;
        private System.Windows.Forms.TabPage tabSettings;
        private System.Windows.Forms.FlowLayoutPanel flowSettings;
        private System.Windows.Forms.GroupBox grpEntry;
        private System.Windows.Forms.TableLayoutPanel tblEntry;
        private System.Windows.Forms.Label lblMinDevBuySol;
        private System.Windows.Forms.NumericUpDown nudMinDevBuySol;
        private System.Windows.Forms.Label lblMaxDevBuySol;
        private System.Windows.Forms.NumericUpDown nudMaxDevBuySol;
        private System.Windows.Forms.Label lblObserveSeconds;
        private System.Windows.Forms.NumericUpDown nudObserveSeconds;
        private System.Windows.Forms.Label lblMinBuysInObserve;
        private System.Windows.Forms.NumericUpDown nudMinBuysInObserve;
        private System.Windows.Forms.Label lblMinUniqueBuyers;
        private System.Windows.Forms.NumericUpDown nudMinUniqueBuyers;
        private System.Windows.Forms.Label lblMaxEntryMarketCapSol;
        private System.Windows.Forms.NumericUpDown nudMaxEntryMarketCapSol;
        private System.Windows.Forms.GroupBox grpVolume;
        private System.Windows.Forms.TableLayoutPanel tblVolume;
        private System.Windows.Forms.Label lblWatchSeconds;
        private System.Windows.Forms.NumericUpDown nudWatchSeconds;
        private System.Windows.Forms.Label lblMinBuyVolSol;
        private System.Windows.Forms.NumericUpDown nudMinBuyVolSol;
        private System.Windows.Forms.Label lblMinVolAccel;
        private System.Windows.Forms.NumericUpDown nudMinVolAccel;
        private System.Windows.Forms.Label lblMinBuySellRatio;
        private System.Windows.Forms.NumericUpDown nudMinBuySellRatio;
        private System.Windows.Forms.Label lblMinMcapGrowthPct;
        private System.Windows.Forms.NumericUpDown nudMinMcapGrowthPct;
        private System.Windows.Forms.GroupBox grpOrder;
        private System.Windows.Forms.TableLayoutPanel tblOrder;
        private System.Windows.Forms.Label lblBuySol;
        private System.Windows.Forms.NumericUpDown nudBuySol;
        private System.Windows.Forms.Label lblSlippagePct;
        private System.Windows.Forms.NumericUpDown nudSlippagePct;
        private System.Windows.Forms.Label lblPriorityFeeSol;
        private System.Windows.Forms.NumericUpDown nudPriorityFeeSol;
        private System.Windows.Forms.GroupBox grpExit;
        private System.Windows.Forms.TableLayoutPanel tblExit;
        private System.Windows.Forms.Label lblTakeProfitPct;
        private System.Windows.Forms.NumericUpDown nudTakeProfitPct;
        private System.Windows.Forms.Label lblStopLossPct;
        private System.Windows.Forms.NumericUpDown nudStopLossPct;
        private System.Windows.Forms.Label lblMaxHoldSeconds;
        private System.Windows.Forms.NumericUpDown nudMaxHoldSeconds;
        private System.Windows.Forms.Label lblExitMinBuySellRatio;
        private System.Windows.Forms.NumericUpDown nudExitMinBuySellRatio;
        private System.Windows.Forms.Label lblExitVolDropPct;
        private System.Windows.Forms.NumericUpDown nudExitVolDropPct;
        private System.Windows.Forms.GroupBox grpLimit;
        private System.Windows.Forms.TableLayoutPanel tblLimit;
        private System.Windows.Forms.Label lblMaxOpenPositions;
        private System.Windows.Forms.NumericUpDown nudMaxOpenPositions;
        private System.Windows.Forms.Label lblMaxTrackedTokens;
        private System.Windows.Forms.NumericUpDown nudMaxTrackedTokens;
        private System.Windows.Forms.Label lblMaxTotalSpendSol;
        private System.Windows.Forms.NumericUpDown nudMaxTotalSpendSol;
        private System.Windows.Forms.GroupBox grpSim;
        private System.Windows.Forms.TableLayoutPanel tblSim;
        private System.Windows.Forms.Label lblFeePctPerSide;
        private System.Windows.Forms.NumericUpDown nudFeePctPerSide;
        private System.Windows.Forms.Label lblSlipModelPct;
        private System.Windows.Forms.NumericUpDown nudSlipModelPct;
        private System.Windows.Forms.GroupBox grpOptions;
        private System.Windows.Forms.FlowLayoutPanel flowOptions;
        private System.Windows.Forms.CheckBox chkUseDevFilter;
        private System.Windows.Forms.CheckBox chkSkipIfDevSold;
        private System.Windows.Forms.CheckBox chkExitIfDevSells;
        private System.Windows.Forms.GroupBox grpLive;
        private System.Windows.Forms.TableLayoutPanel tblLive;
        private System.Windows.Forms.Label lblKey;
        private System.Windows.Forms.TextBox txtKey;
        private System.Windows.Forms.Label lblRpc;
        private System.Windows.Forms.TextBox txtRpc;
        private System.Windows.Forms.Label lblLiveNote;
        private System.Windows.Forms.FlowLayoutPanel flowSaveButtons;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnPresetVolume;
        private System.Windows.Forms.TabPage tabCa;
        private System.Windows.Forms.TableLayoutPanel tblCa;
        private System.Windows.Forms.FlowLayoutPanel flowCaInput;
        private System.Windows.Forms.Label lblCaTitle;
        private System.Windows.Forms.TextBox txtCa;
        private System.Windows.Forms.Button btnCaPaste;
        private System.Windows.Forms.Button btnCaVerify;
        private System.Windows.Forms.Label lblCaHelp;
        private System.Windows.Forms.Label lblCaVerdict;
        private System.Windows.Forms.Label lblCaDetail;
        private PumpBot.BufferedListView lvCa;
        private System.Windows.Forms.ColumnHeader lvCaColName;
        private System.Windows.Forms.ColumnHeader lvCaColValue;
        private System.Windows.Forms.ColumnHeader lvCaColLevel;
        private System.Windows.Forms.ColumnHeader lvCaColNote;
        private System.Windows.Forms.FlowLayoutPanel flowCaButtons;
        private System.Windows.Forms.Button btnCaSolscan;
        private System.Windows.Forms.Button btnCaPump;
        private System.Windows.Forms.Button btnCaCopy;
        private System.Windows.Forms.Label lblCaWarn;
        private System.Windows.Forms.TabPage tabLog;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.FlowLayoutPanel flowLogButtons;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.Button btnCsv;
        private System.Windows.Forms.CheckBox chkDump;
        private System.Windows.Forms.TableLayoutPanel tblTop;
        private System.Windows.Forms.FlowLayoutPanel flowBar;
        private System.Windows.Forms.RadioButton rbPaper;
        private System.Windows.Forms.RadioButton rbLive;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnCloseAll;
        private System.Windows.Forms.CheckBox chkPause;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel stConn;
        private System.Windows.Forms.ToolStripStatusLabel stCounts;
        private System.Windows.Forms.ToolStripStatusLabel stPnl;
        private System.Windows.Forms.ToolStripMenuItem miPump;
        private System.Windows.Forms.ToolStripMenuItem miPin;
        private System.Windows.Forms.ToolStripMenuItem miBuy;
        private System.Windows.Forms.ToolStripMenuItem miSell;
        private System.Windows.Forms.ToolStripMenuItem miDip;
        private System.Windows.Forms.ToolStripMenuItem miDipCancel;
        private System.Windows.Forms.ToolStripSeparator sepMenu1;
        private System.Windows.Forms.ToolStripSeparator sepMenu2;
        private System.Windows.Forms.ColumnHeader lvTokColHolders;
        private System.Windows.Forms.ColumnHeader lvTokColTopPct;
        private System.Windows.Forms.FlowLayoutPanel pnlManual;
        private System.Windows.Forms.Label lblSel;
        private System.Windows.Forms.Label lblManualSol;
        private System.Windows.Forms.NumericUpDown nudManualSol;
        private System.Windows.Forms.CheckBox chkManualTpSl;
        private System.Windows.Forms.Button btnManualBuy;
        private System.Windows.Forms.Button btnManualSell;
        private System.Windows.Forms.Button btnCaPin;
        private System.Windows.Forms.GroupBox grpSource;
        private System.Windows.Forms.TableLayoutPanel tblSource;
        private System.Windows.Forms.CheckBox chkWatchNewTokens;
        private System.Windows.Forms.CheckBox chkWatchExistingTokens;
        private System.Windows.Forms.Label lblExistMinMcapSol;
        private System.Windows.Forms.NumericUpDown nudExistMinMcapSol;
        private System.Windows.Forms.Label lblExistMaxMcapSol;
        private System.Windows.Forms.NumericUpDown nudExistMaxMcapSol;
        private System.Windows.Forms.Label lblScanIntervalSec;
        private System.Windows.Forms.NumericUpDown nudScanIntervalSec;
        private System.Windows.Forms.Label lblSourceNote;
        private System.Windows.Forms.GroupBox grpHolders;
        private System.Windows.Forms.TableLayoutPanel tblHolders;
        private System.Windows.Forms.Label lblMinHolders;
        private System.Windows.Forms.NumericUpDown nudMinHolders;
        private System.Windows.Forms.Label lblMaxTopHolderPct;
        private System.Windows.Forms.NumericUpDown nudMaxTopHolderPct;
        private System.Windows.Forms.Label lblHolderNote;
        private System.Windows.Forms.Label lblMinEntryMarketCapSol;
        private System.Windows.Forms.NumericUpDown nudMinEntryMarketCapSol;
        private System.Windows.Forms.FlowLayoutPanel pnlAddWatch;
        private System.Windows.Forms.Label lblAddMint;
        private System.Windows.Forms.Label lblCopyWallets;
        private System.Windows.Forms.Label lblCopyBuySol;
        private System.Windows.Forms.Label lblCopyMinTargetSol;
        private System.Windows.Forms.Label lblCopyMaxMcapSol;
        private System.Windows.Forms.Label lblCopyExitSoldPct;
        private System.Windows.Forms.Label lblCopyNote;
        private System.Windows.Forms.Label lblTrailingStopPct;
        private System.Windows.Forms.Label lblTrailingActivatePct;
        private System.Windows.Forms.Label lblDailyLossLimitSol;
        private System.Windows.Forms.Label lblMaxConsecutiveLosses;
        private System.Windows.Forms.Label lblLossPauseMinutes;
        private System.Windows.Forms.Label lblRiskNote;
        private System.Windows.Forms.TextBox txtAddMint;
        private System.Windows.Forms.TextBox txtCopyWallets;
        private System.Windows.Forms.Button btnAddMint;
        private System.Windows.Forms.Button btnUnpinAll;
        private System.Windows.Forms.GroupBox grpCopy;
        private System.Windows.Forms.GroupBox grpRisk;
        private System.Windows.Forms.TableLayoutPanel tblCopy;
        private System.Windows.Forms.TableLayoutPanel tblRisk;
        private System.Windows.Forms.CheckBox chkCopyEnabled;
        private System.Windows.Forms.CheckBox chkCopyUseTpSl;
        private System.Windows.Forms.CheckBox chkCopyMirrorSell;
        private System.Windows.Forms.NumericUpDown nudCopyBuySol;
        private System.Windows.Forms.NumericUpDown nudCopyMinTargetSol;
        private System.Windows.Forms.NumericUpDown nudCopyMaxMcapSol;
        private System.Windows.Forms.NumericUpDown nudCopyExitSoldPct;
        private System.Windows.Forms.NumericUpDown nudTrailingStopPct;
        private System.Windows.Forms.NumericUpDown nudTrailingActivatePct;
        private System.Windows.Forms.NumericUpDown nudDailyLossLimitSol;
        private System.Windows.Forms.NumericUpDown nudMaxConsecutiveLosses;
        private System.Windows.Forms.NumericUpDown nudLossPauseMinutes;
        private PictureBox picLink;
    }
}
