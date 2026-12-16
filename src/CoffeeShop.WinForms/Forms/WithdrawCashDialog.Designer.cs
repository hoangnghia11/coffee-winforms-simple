#nullable disable

namespace CoffeeShop.WinForms.Forms
{
    partial class WithdrawCashDialog
    {
        private System.ComponentModel.IContainer components = null;

        partial void DisposeCustomResources();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
                DisposeCustomResources();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this._infoBox = new System.Windows.Forms.Panel();
            this._lblInfo = new System.Windows.Forms.Label();
            this._lblAmount = new System.Windows.Forms.Label();
            this._numAmount = new System.Windows.Forms.NumericUpDown();
            this._lblReason = new System.Windows.Forms.Label();
            this._txtReason = new System.Windows.Forms.TextBox();
            this._btnCancel = new System.Windows.Forms.Button();
            this._btnConfirm = new System.Windows.Forms.Button();
            this._infoBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._numAmount)).BeginInit();
            this.SuspendLayout();
            //
            // _infoBox
            //
            this._infoBox.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._infoBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._infoBox.Controls.Add(this._lblInfo);
            this._infoBox.Location = new System.Drawing.Point(20, 16);
            this._infoBox.Name = "_infoBox";
            this._infoBox.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this._infoBox.Size = new System.Drawing.Size(420, 74);
            this._infoBox.TabIndex = 0;
            //
            // _lblInfo
            //
            this._lblInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this._lblInfo.Location = new System.Drawing.Point(12, 10);
            this._lblInfo.Name = "_lblInfo";
            this._lblInfo.Size = new System.Drawing.Size(394, 52);
            this._lblInfo.TabIndex = 0;
            this._lblInfo.Text = "Thông tin két tiền";
            //
            // _lblAmount
            //
            this._lblAmount.AutoSize = true;
            this._lblAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblAmount.Location = new System.Drawing.Point(20, 104);
            this._lblAmount.Name = "_lblAmount";
            this._lblAmount.Size = new System.Drawing.Size(172, 17);
            this._lblAmount.TabIndex = 1;
            this._lblAmount.Text = "Số tiền muốn rút (VNĐ):";
            //
            // _numAmount
            //
            this._numAmount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this._numAmount.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            this._numAmount.Location = new System.Drawing.Point(20, 128);
            this._numAmount.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this._numAmount.Name = "_numAmount";
            this._numAmount.Size = new System.Drawing.Size(420, 32);
            this._numAmount.TabIndex = 2;
            this._numAmount.ThousandsSeparator = true;
            //
            // _lblReason
            //
            this._lblReason.AutoSize = true;
            this._lblReason.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblReason.Location = new System.Drawing.Point(20, 170);
            this._lblReason.Name = "_lblReason";
            this._lblReason.Size = new System.Drawing.Size(277, 17);
            this._lblReason.TabIndex = 3;
            this._lblReason.Text = "Lý do rút tiền (bắt buộc để lưu Audit Log):";
            //
            // _txtReason
            //
            this._txtReason.Location = new System.Drawing.Point(20, 194);
            this._txtReason.MaxLength = 500;
            this._txtReason.Multiline = true;
            this._txtReason.Name = "_txtReason";
            this._txtReason.PlaceholderText = "VD: Nộp tiền về két tổng, chi mua nguyên liệu gấp...";
            this._txtReason.Size = new System.Drawing.Size(420, 72);
            this._txtReason.TabIndex = 4;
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
            this._btnCancel.Location = new System.Drawing.Point(192, 282);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(100, 38);
            this._btnCancel.TabIndex = 5;
            this._btnCancel.Text = "Hủy";
            this._btnCancel.UseMnemonic = false;
            this._btnCancel.UseVisualStyleBackColor = false;
            //
            // _btnConfirm
            //
            this._btnConfirm.BackColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this._btnConfirm.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnConfirm.FlatAppearance.BorderSize = 0;
            this._btnConfirm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(142, 0, 0);
            this._btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnConfirm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnConfirm.ForeColor = System.Drawing.Color.White;
            this._btnConfirm.Location = new System.Drawing.Point(300, 282);
            this._btnConfirm.Name = "_btnConfirm";
            this._btnConfirm.Size = new System.Drawing.Size(140, 38);
            this._btnConfirm.TabIndex = 6;
            this._btnConfirm.Text = "Xác nhận rút tiền";
            this._btnConfirm.UseMnemonic = false;
            this._btnConfirm.UseVisualStyleBackColor = false;
            //
            // WithdrawCashDialog
            //
            this.AcceptButton = this._btnConfirm;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(460, 340);
            this.Controls.Add(this._infoBox);
            this.Controls.Add(this._lblAmount);
            this.Controls.Add(this._numAmount);
            this.Controls.Add(this._lblReason);
            this.Controls.Add(this._txtReason);
            this.Controls.Add(this._btnCancel);
            this.Controls.Add(this._btnConfirm);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "WithdrawCashDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Admin rút tiền khỏi két";
            this._infoBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._numAmount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel _infoBox;
        private System.Windows.Forms.Label _lblInfo;
        private System.Windows.Forms.Label _lblAmount;
        private System.Windows.Forms.NumericUpDown _numAmount;
        private System.Windows.Forms.Label _lblReason;
        private System.Windows.Forms.TextBox _txtReason;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.Button _btnConfirm;
    }
}

#nullable restore
