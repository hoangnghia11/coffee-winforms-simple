#nullable disable
namespace CoffeeShop.WinForms.Forms
{
    partial class PaymentDialog
    {
        private System.ComponentModel.IContainer components = null;

        partial void DisposeCustomResources();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                DisposeCustomResources();
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this._lblTotal = new System.Windows.Forms.Label();
            this._methodBox = new System.Windows.Forms.FlowLayoutPanel();
            this._rbCash = new System.Windows.Forms.RadioButton();
            this._rbTransfer = new System.Windows.Forms.RadioButton();
            this._cashPanel = new System.Windows.Forms.Panel();
            this._lblRec = new System.Windows.Forms.Label();
            this._numReceived = new System.Windows.Forms.NumericUpDown();
            this._quickFlow = new System.Windows.Forms.FlowLayoutPanel();
            this._lblChange = new System.Windows.Forms.Label();
            this._transferPanel = new System.Windows.Forms.Panel();
            this._picQr = new System.Windows.Forms.PictureBox();
            this._lblTransferInfo = new System.Windows.Forms.Label();
            this._btnCancel = new System.Windows.Forms.Button();
            this._btnPay = new System.Windows.Forms.Button();
            this._methodBox.SuspendLayout();
            this._cashPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._numReceived)).BeginInit();
            this._transferPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._picQr)).BeginInit();
            this.SuspendLayout();
            // 
            // _lblTotal
            // 
            this._lblTotal.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._lblTotal.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblTotal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this._lblTotal.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this._lblTotal.Location = new System.Drawing.Point(0, 0);
            this._lblTotal.Name = "_lblTotal";
            this._lblTotal.Size = new System.Drawing.Size(490, 56);
            this._lblTotal.TabIndex = 5;
            this._lblTotal.Text = "TỔNG CẦN THANH TOÁN: 0 đ";
            this._lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _methodBox
            // 
            this._methodBox.Controls.Add(this._rbCash);
            this._methodBox.Controls.Add(this._rbTransfer);
            this._methodBox.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this._methodBox.Location = new System.Drawing.Point(24, 70);
            this._methodBox.Name = "_methodBox";
            this._methodBox.Size = new System.Drawing.Size(442, 38);
            this._methodBox.TabIndex = 0;
            // 
            // _rbCash
            // 
            this._rbCash.AutoSize = true;
            this._rbCash.Checked = true;
            this._rbCash.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._rbCash.Location = new System.Drawing.Point(0, 6);
            this._rbCash.Margin = new System.Windows.Forms.Padding(0, 6, 30, 0);
            this._rbCash.Name = "_rbCash";
            this._rbCash.Size = new System.Drawing.Size(80, 21);
            this._rbCash.TabIndex = 0;
            this._rbCash.TabStop = true;
            this._rbCash.Text = "Tiền mặt";
            // 
            // _rbTransfer
            // 
            this._rbTransfer.AutoSize = true;
            this._rbTransfer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._rbTransfer.Location = new System.Drawing.Point(110, 6);
            this._rbTransfer.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this._rbTransfer.Name = "_rbTransfer";
            this._rbTransfer.Size = new System.Drawing.Size(134, 21);
            this._rbTransfer.TabIndex = 1;
            this._rbTransfer.Text = "Chuyển khoản QR";
            // 
            // _cashPanel
            // 
            this._cashPanel.BackColor = System.Drawing.Color.White;
            this._cashPanel.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._cashPanel.Controls.Add(this._lblRec);
            this._cashPanel.Controls.Add(this._numReceived);
            this._cashPanel.Controls.Add(this._quickFlow);
            this._cashPanel.Controls.Add(this._lblChange);
            this._cashPanel.Location = new System.Drawing.Point(24, 116);
            this._cashPanel.Name = "_cashPanel";
            this._cashPanel.Padding = new System.Windows.Forms.Padding(14);
            this._cashPanel.Size = new System.Drawing.Size(442, 224);
            this._cashPanel.TabIndex = 1;
            // 
            // _lblRec
            // 
            this._lblRec.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblRec.Location = new System.Drawing.Point(14, 14);
            this._lblRec.Name = "_lblRec";
            this._lblRec.Size = new System.Drawing.Size(410, 22);
            this._lblRec.TabIndex = 0;
            this._lblRec.Text = "Tiền khách đưa (VNĐ):";
            // 
            // _numReceived
            // 
            this._numReceived.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this._numReceived.Location = new System.Drawing.Point(14, 40);
            this._numReceived.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this._numReceived.Name = "_numReceived";
            this._numReceived.Size = new System.Drawing.Size(410, 34);
            this._numReceived.TabIndex = 1;
            this._numReceived.ThousandsSeparator = true;
            // 
            // _quickFlow
            // 
            this._quickFlow.Location = new System.Drawing.Point(12, 86);
            this._quickFlow.Name = "_quickFlow";
            this._quickFlow.Size = new System.Drawing.Size(416, 44);
            this._quickFlow.TabIndex = 2;
            // 
            // _lblChange
            // 
            this._lblChange.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this._lblChange.Location = new System.Drawing.Point(14, 148);
            this._lblChange.Name = "_lblChange";
            this._lblChange.Size = new System.Drawing.Size(410, 36);
            this._lblChange.TabIndex = 3;
            // 
            // _transferPanel
            // 
            this._transferPanel.BackColor = System.Drawing.Color.White;
            this._transferPanel.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._transferPanel.Controls.Add(this._picQr);
            this._transferPanel.Controls.Add(this._lblTransferInfo);
            this._transferPanel.Location = new System.Drawing.Point(24, 116);
            this._transferPanel.Name = "_transferPanel";
            this._transferPanel.Padding = new System.Windows.Forms.Padding(12);
            this._transferPanel.Size = new System.Drawing.Size(442, 224);
            this._transferPanel.TabIndex = 2;
            this._transferPanel.Visible = false;
            // 
            // _picQr
            // 
            this._picQr.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._picQr.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._picQr.Location = new System.Drawing.Point(12, 16);
            this._picQr.Name = "_picQr";
            this._picQr.Size = new System.Drawing.Size(184, 192);
            this._picQr.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._picQr.TabIndex = 0;
            this._picQr.TabStop = false;
            // 
            // _lblTransferInfo
            // 
            this._lblTransferInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this._lblTransferInfo.Location = new System.Drawing.Point(208, 18);
            this._lblTransferInfo.Name = "_lblTransferInfo";
            this._lblTransferInfo.Size = new System.Drawing.Size(222, 190);
            this._lblTransferInfo.TabIndex = 1;
            this._lblTransferInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _btnCancel
            // 
            this._btnCancel.BackColor = System.Drawing.Color.White;
            this._btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnCancel.FlatAppearance.BorderSize = 1;
            this._btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnCancel.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnCancel.Location = new System.Drawing.Point(186, 360);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(120, 40);
            this._btnCancel.TabIndex = 3;
            this._btnCancel.Text = "Đóng";
            this._btnCancel.UseMnemonic = false;
            this._btnCancel.UseVisualStyleBackColor = false;
            // 
            // _btnPay
            // 
            this._btnPay.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this._btnPay.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnPay.FlatAppearance.BorderSize = 0;
            this._btnPay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this._btnPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnPay.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnPay.ForeColor = System.Drawing.Color.White;
            this._btnPay.Location = new System.Drawing.Point(314, 360);
            this._btnPay.Name = "_btnPay";
            this._btnPay.Size = new System.Drawing.Size(152, 40);
            this._btnPay.TabIndex = 4;
            this._btnPay.Text = "Xác nhận thanh toán";
            this._btnPay.UseMnemonic = false;
            this._btnPay.UseVisualStyleBackColor = false;
            // 
            // PaymentDialog
            // 
            this.AcceptButton = this._btnPay;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(490, 420);
            this.Controls.Add(this._methodBox);
            this.Controls.Add(this._cashPanel);
            this.Controls.Add(this._transferPanel);
            this.Controls.Add(this._btnCancel);
            this.Controls.Add(this._btnPay);
            this.Controls.Add(this._lblTotal);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PaymentDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thanh toán đơn hàng";
            this._methodBox.ResumeLayout(false);
            this._methodBox.PerformLayout();
            this._cashPanel.ResumeLayout(false);
            this._cashPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._numReceived)).EndInit();
            this._transferPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._picQr)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label _lblTotal;
        private System.Windows.Forms.FlowLayoutPanel _methodBox;
        private System.Windows.Forms.RadioButton _rbCash;
        private System.Windows.Forms.RadioButton _rbTransfer;
        private System.Windows.Forms.Panel _cashPanel;
        private System.Windows.Forms.Label _lblRec;
        private System.Windows.Forms.NumericUpDown _numReceived;
        private System.Windows.Forms.FlowLayoutPanel _quickFlow;
        private System.Windows.Forms.Label _lblChange;
        private System.Windows.Forms.Panel _transferPanel;
        private System.Windows.Forms.PictureBox _picQr;
        private System.Windows.Forms.Label _lblTransferInfo;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.Button _btnPay;
    }
}
#nullable restore
