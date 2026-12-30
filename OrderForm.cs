namespace PumpBot;

/// <summary>
/// 지정 토큰 주문 입력 창 (코드로 만든 작은 대화상자).
///  - Kind.Buy : 수동 매수 (금액, 자동 익절/손절 여부)
///  - Kind.Dip : 하락 시 매수 예약 (하락률, 기준, 금액, 자동 익절/손절 여부)
/// </summary>
public sealed class OrderForm : Form
{
    public enum Kind { Buy, Dip }

    private readonly NumericUpDown _nudSol = new() { DecimalPlaces = 4, Increment = 0.01m, Minimum = 0.0001m, Maximum = 1000m, Width = 140 };
    private readonly NumericUpDown _nudDrop = new() { DecimalPlaces = 1, Increment = 1m, Minimum = 0.1m, Maximum = 99m, Width = 140 };
    private readonly ComboBox _cmbRef = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    private readonly CheckBox _chkTpSl = new() { AutoSize = true };

    public double Sol => (double)_nudSol.Value;
    public double DropPct => (double)_nudDrop.Value;
    public bool FromPeak => _cmbRef.SelectedIndex == 0;
    public bool TpSl => _chkTpSl.Checked;

    public OrderForm(Kind kind, string symbol, double mcap, double defaultSol, double defaultDropPct, bool live)
    {
        Text = kind == Kind.Buy ? "Manual buy" : "Set dip buy";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Dpi;
        ShowInTaskbar = false;

        _nudSol.Value = Math.Clamp((decimal)defaultSol, _nudSol.Minimum, _nudSol.Maximum);
        _nudDrop.Value = Math.Clamp((decimal)defaultDropPct, _nudDrop.Minimum, _nudDrop.Maximum);
        _cmbRef.Items.AddRange(new object[] { "Drop from peak (highest mcap after setting)", "Drop from current mcap" });
        _cmbRef.SelectedIndex = 0;
        _chkTpSl.Text = "Apply take profit / stop loss after fill (Settings values)";
        _chkTpSl.Checked = kind == Kind.Dip;

        var grid = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Dock = DockStyle.Top, Padding = new Padding(12, 12, 12, 4) };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var head = new Label
        {
            AutoSize = true, MaximumSize = new Size(460, 0), Margin = new Padding(3, 0, 3, 10),
            Text = $"{symbol}   Mcap now {(mcap > 0 ? mcap.ToString("0.0") + " SOL" : "(no price yet)")}\n" +
                   (live ? "※ LIVE mode: real money is used." : "※ Paper mode: simulated trades.")
        };
        grid.Controls.Add(head, 0, 0); grid.SetColumnSpan(head, 2);

        int row = 1;
        void Row(string label, Control c)
        {
            grid.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 6, 12, 6) }, 0, row);
            grid.Controls.Add(c, 1, row);
            row++;
        }
        if (kind == Kind.Dip) { Row("Drop (%)", _nudDrop); Row("Basis", _cmbRef); }
        Row("Buy amount (SOL)", _nudSol);
        grid.Controls.Add(_chkTpSl, 0, row); grid.SetColumnSpan(_chkTpSl, 2); row++;

        var note = new Label
        {
            AutoSize = true, MaximumSize = new Size(460, 0), ForeColor = Color.DimGray, Margin = new Padding(3, 8, 3, 0),
            Text = kind == Kind.Dip
                ? "Buys once when met, then the order is removed. A crashing token may keep falling to zero."
                : "If unchecked, held until you sell it or press Sell all (no time-based exit)."
        };
        grid.Controls.Add(note, 0, row); grid.SetColumnSpan(note, 2);

        var ok = new Button { Text = kind == Kind.Buy ? "Buy" : "Set", DialogResult = DialogResult.OK, AutoSize = true, Padding = new Padding(10, 2, 10, 2) };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true, Padding = new Padding(10, 2, 10, 2) };
        var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(8) };
        buttons.Controls.Add(cancel); buttons.Controls.Add(ok);

        Controls.Add(grid);
        Controls.Add(buttons);
        AcceptButton = ok; CancelButton = cancel;
        ClientSize = new Size(520, kind == Kind.Dip ? 350 : 300);
    }
}
