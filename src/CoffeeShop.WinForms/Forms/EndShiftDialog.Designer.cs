#nullable disable
namespace CoffeeShop.WinForms.Forms
{
    partial class EndShiftDialog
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
            this._infoBox = new System.Windows.Forms.Panel();
            this._lblSummary = new System.Windows.Forms.Label();
            this._lblCash = new System.Windows.Forms.Label();
            this._numEndCash = new System.Windows.Forms.NumericUpDown();
            this._lblVariance = new System.Windows.Forms.Label();
            this._lblNote = new System.Windows.Forms.Label();
            this._txtNote = new System.Windows.Forms.TextBox();
            this._btnCancel = new System.Windows.Forms.Button();
            this._btnConfirm = new System.Windows.Forms.Button();
            this._infoBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._numEndCash)).BeginInit();
            this.SuspendLayout();
            // 
            // _infoBox
            // 
            this._infoBox.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._infoBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._infoBox.Controls.Add(this._lblSummary);
            this._infoBox.Location = new System.Drawing.Point(20, 16);
            this._infoBox.Name = "_infoBox";
            this._infoBox.Padding = new System.Windows.Forms.Padding(12);
            this._infoBox.Size = new System.Drawing.Size(420, 152);
            this._infoBox.TabIndex = 0;
            // 
            // _lblSummary
            // 
            this._lblSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblSummary.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this._lblSummary.Location = new System.Drawing.Point(12, 12);
            this._lblSummary.Name = "_lblSummary";
            this._lblSummary.Size = new System.Drawing.Size(396, 128);
            this._lblSummary.TabIndex = 0;
            // 
            // _lblCash
            // 
            this._lblCash.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblCash.Location = new System.Drawing.Point(20, 182);
            this._lblCash.Name = "_lblCash";
            this._lblCash.Size = new System.Drawing.Size(420, 22);
            this._lblCash.TabIndex = 1;
            this._lblCash.Text = "Tiền mặt thực tế đếm được (VNĐ):";
            // 
            // _numEndCash
            // 
            this._numEndCash.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this._numEndCash.Location = new System.Drawing.Point(20, 206);
            this._numEndCash.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this._numEndCash.Name = "_numEndCash";
            this._numEndCash.Size = new System.Drawing.Size(420, 32);
            this._numEndCash.TabIndex = 2;
            this._numEndCash.ThousandsSeparator = true;
            // 
            // _lblVariance
            // 
            this._lblVariance.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblVariance.Location = new System.Drawing.Point(20, 242);
            this._lblVariance.Name = "_lblVariance";
            this._lblVariance.Size = new System.Drawing.Size(420, 22);
            this._lblVariance.TabIndex = 3;
            // 
            // _lblNote
            // 
            this._lblNote.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblNote.Location = new System.Drawing.Point(20, 272);
            this._lblNote.Name = "_lblNote";
            this._lblNote.Size = new System.Drawing.Size(420, 22);
            this._lblNote.TabIndex = 4;
            this._lblNote.Text = "Ghi chú bàn giao / chênh lệch:";
            // 
            // _txtNote
            // 
            this._txtNote.Location = new System.Drawing.Point(20, 296);
            this._txtNote.Multiline = true;
            this._txtNote.Name = "_txtNote";
            this._txtNote.Size = new System.Drawing.Size(420, 56);
            this._txtNote.TabIndex = 5;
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
            this._btnCancel.Location = new System.Drawing.Point(176, 366);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(120, 38);
            this._btnCancel.TabIndex = 6;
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
            this._btnConfirm.Location = new System.Drawing.Point(304, 366);
            this._btnConfirm.Name = "_btnConfirm";
            this._btnConfirm.Size = new System.Drawing.Size(136, 38);
            this._btnConfirm.TabIndex = 7;
            this._btnConfirm.Text = "Xác nhận chốt ca";
            this._btnConfirm.UseMnemonic = false;
            this._btnConfirm.UseVisualStyleBackColor = false;
            // 
            // EndShiftDialog
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(460, 420);
            this.Controls.Add(this._infoBox);
            this.Controls.Add(this._lblCash);
            this.Controls.Add(this._numEndCash);
            this.Controls.Add(this._lblVariance);
            this.Controls.Add(this._lblNote);
            this.Controls.Add(this._txtNote);
            this.Controls.Add(this._btnCancel);
            this.Controls.Add(this._btnConfirm);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EndShiftDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chốt ca";
            this._infoBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._numEndCash)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel _infoBox;
        private System.Windows.Forms.Label _lblSummary;
        private System.Windows.Forms.Label _lblCash;
        private System.Windows.Forms.NumericUpDown _numEndCash;
        private System.Windows.Forms.Label _lblVariance;
        private System.Windows.Forms.Label _lblNote;
        private System.Windows.Forms.TextBox _txtNote;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.Button _btnConfirm;
    }
}
#nullable restore
