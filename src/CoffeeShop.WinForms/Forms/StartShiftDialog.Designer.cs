#nullable disable

namespace CoffeeShop.WinForms.Forms
{
    partial class StartShiftDialog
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
            this._warnPanel = new System.Windows.Forms.Panel();
            this._lblWarn = new System.Windows.Forms.Label();
            this._lblStartCash = new System.Windows.Forms.Label();
            this._numStartCash = new System.Windows.Forms.NumericUpDown();
            this._btnCancel = new System.Windows.Forms.Button();
            this._btnConfirm = new System.Windows.Forms.Button();
            this._warnPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._numStartCash)).BeginInit();
            this.SuspendLayout();
            //
            // _warnPanel
            //
            this._warnPanel.BackColor = System.Drawing.Color.FromArgb(255, 243, 224);
            this._warnPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._warnPanel.Controls.Add(this._lblWarn);
            this._warnPanel.Location = new System.Drawing.Point(20, 20);
            this._warnPanel.Name = "_warnPanel";
            this._warnPanel.Padding = new System.Windows.Forms.Padding(10);
            this._warnPanel.Size = new System.Drawing.Size(400, 62);
            this._warnPanel.TabIndex = 0;
            //
            // _lblWarn
            //
            this._lblWarn.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblWarn.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this._lblWarn.ForeColor = System.Drawing.Color.FromArgb(239, 108, 0);
            this._lblWarn.Location = new System.Drawing.Point(10, 10);
            this._lblWarn.Name = "_lblWarn";
            this._lblWarn.Size = new System.Drawing.Size(378, 40);
            this._lblWarn.TabIndex = 0;
            this._lblWarn.Text = "Cảnh báo ca trước chưa đóng.";
            //
            // _lblStartCash
            //
            this._lblStartCash.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblStartCash.Location = new System.Drawing.Point(20, 96);
            this._lblStartCash.Name = "_lblStartCash";
            this._lblStartCash.Size = new System.Drawing.Size(400, 24);
            this._lblStartCash.TabIndex = 1;
            this._lblStartCash.Text = "Tiền mặt đầu ca trong két (VNĐ):";
            //
            // _numStartCash
            //
            this._numStartCash.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this._numStartCash.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            this._numStartCash.Location = new System.Drawing.Point(20, 124);
            this._numStartCash.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this._numStartCash.Name = "_numStartCash";
            this._numStartCash.Size = new System.Drawing.Size(400, 32);
            this._numStartCash.TabIndex = 2;
            this._numStartCash.ThousandsSeparator = true;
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
            this._btnCancel.Location = new System.Drawing.Point(160, 182);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(120, 38);
            this._btnCancel.TabIndex = 3;
            this._btnCancel.Text = "Để sau";
            this._btnCancel.UseMnemonic = false;
            this._btnCancel.UseVisualStyleBackColor = false;
            //
            // _btnConfirm
            //
            this._btnConfirm.BackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this._btnConfirm.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnConfirm.FlatAppearance.BorderSize = 0;
            this._btnConfirm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(90, 62, 43);
            this._btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnConfirm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnConfirm.ForeColor = System.Drawing.Color.White;
            this._btnConfirm.Location = new System.Drawing.Point(288, 182);
            this._btnConfirm.Name = "_btnConfirm";
            this._btnConfirm.Size = new System.Drawing.Size(140, 38);
            this._btnConfirm.TabIndex = 4;
            this._btnConfirm.Text = "Xác nhận mở ca";
            this._btnConfirm.UseMnemonic = false;
            this._btnConfirm.UseVisualStyleBackColor = false;
            //
            // StartShiftDialog
            //
            this.AcceptButton = this._btnConfirm;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(440, 290);
            this.Controls.Add(this._warnPanel);
            this.Controls.Add(this._lblStartCash);
            this.Controls.Add(this._numStartCash);
            this.Controls.Add(this._btnCancel);
            this.Controls.Add(this._btnConfirm);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "StartShiftDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bắt đầu ca làm việc";
            this._warnPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._numStartCash)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel _warnPanel;
        private System.Windows.Forms.Label _lblWarn;
        private System.Windows.Forms.Label _lblStartCash;
        private System.Windows.Forms.NumericUpDown _numStartCash;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.Button _btnConfirm;
    }
}

#nullable restore
