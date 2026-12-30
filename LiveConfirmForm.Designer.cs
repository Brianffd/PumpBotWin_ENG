#nullable disable
namespace PumpBot
{
    partial class LiveConfirmForm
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
            this.components = new System.ComponentModel.Container();
            this.tblMain = new System.Windows.Forms.TableLayoutPanel();
            this.lblMessage = new System.Windows.Forms.Label();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.tblMain.SuspendLayout();
            this.flowButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblMain
            // 
            this.tblMain.ColumnCount = 1;
            this.tblMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tblMain.RowCount = 2;
            this.tblMain.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblMain.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblMain.Controls.Add(this.lblMessage, 0, 0);
            this.tblMain.Controls.Add(this.flowButtons, 0, 1);
            this.tblMain.AutoSize = true;
            this.tblMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblMain.Name = "tblMain";
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblMessage.MaximumSize = new System.Drawing.Size(520, 0);
            this.lblMessage.Text = "LIVE mode. Real money is used.";
            this.lblMessage.Name = "lblMessage";
            // 
            // flowButtons
            // 
            this.flowButtons.Controls.Add(this.btnCancel);
            this.flowButtons.Controls.Add(this.btnOk);
            this.flowButtons.AutoSize = true;
            this.flowButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowButtons.Name = "flowButtons";
            // 
            // btnCancel
            // 
            this.btnCancel.AutoSize = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Padding = new System.Windows.Forms.Padding(10, 2, 10, 2);
            this.btnCancel.Text = "No(&N)";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Name = "btnCancel";
            // 
            // btnOk
            // 
            this.btnOk.AutoSize = true;
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.Padding = new System.Windows.Forms.Padding(10, 2, 10, 2);
            this.btnOk.Text = "Yes(&Y)";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Name = "btnOk";
            // 
            // LiveConfirmForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(548, 220);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Padding = new System.Windows.Forms.Padding(14, 14, 14, 14);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Confirm live trading";
            this.Controls.Add(this.tblMain);
            this.Name = "LiveConfirmForm";
            this.tblMain.ResumeLayout(false);
            this.tblMain.PerformLayout();
            this.flowButtons.ResumeLayout(false);
            this.flowButtons.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblMain;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOk;
    }
}
