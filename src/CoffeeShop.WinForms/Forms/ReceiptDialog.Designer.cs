#nullable disable

namespace CoffeeShop.WinForms.Forms
{
    partial class ReceiptDialog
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
            this._txtReceipt = new System.Windows.Forms.TextBox();
            this._btnPrint = new System.Windows.Forms.Button();
            this._btnPreview = new System.Windows.Forms.Button();
            this._btnSticker = new System.Windows.Forms.Button();
            this._btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // _txtReceipt
            //
            this._txtReceipt.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._txtReceipt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtReceipt.Font = new System.Drawing.Font("Consolas", 9.5F, System.Drawing.FontStyle.Regular);
            this._txtReceipt.Location = new System.Drawing.Point(16, 16);
            this._txtReceipt.Multiline = true;
            this._txtReceipt.Name = "_txtReceipt";
            this._txtReceipt.ReadOnly = true;
            this._txtReceipt.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._txtReceipt.Size = new System.Drawing.Size(428, 476);
            this._txtReceipt.TabIndex = 0;
            //
            // _btnPrint
            //
            this._btnPrint.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this._btnPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnPrint.FlatAppearance.BorderSize = 0;
            this._btnPrint.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this._btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnPrint.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnPrint.ForeColor = System.Drawing.Color.White;
            this._btnPrint.Location = new System.Drawing.Point(16, 506);
            this._btnPrint.Name = "_btnPrint";
            this._btnPrint.Size = new System.Drawing.Size(112, 36);
            this._btnPrint.TabIndex = 1;
            this._btnPrint.Text = "In hóa đơn";
            this._btnPrint.UseMnemonic = false;
            this._btnPrint.UseVisualStyleBackColor = false;
            //
            // _btnPreview
            //
            this._btnPreview.BackColor = System.Drawing.Color.White;
            this._btnPreview.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnPreview.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnPreview.FlatAppearance.BorderSize = 1;
            this._btnPreview.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnPreview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnPreview.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnPreview.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnPreview.Location = new System.Drawing.Point(134, 506);
            this._btnPreview.Name = "_btnPreview";
            this._btnPreview.Size = new System.Drawing.Size(96, 36);
            this._btnPreview.TabIndex = 2;
            this._btnPreview.Text = "Xem trước";
            this._btnPreview.UseMnemonic = false;
            this._btnPreview.UseVisualStyleBackColor = false;
            //
            // _btnSticker
            //
            this._btnSticker.BackColor = System.Drawing.Color.White;
            this._btnSticker.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnSticker.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnSticker.FlatAppearance.BorderSize = 1;
            this._btnSticker.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnSticker.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSticker.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnSticker.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnSticker.Location = new System.Drawing.Point(236, 506);
            this._btnSticker.Name = "_btnSticker";
            this._btnSticker.Size = new System.Drawing.Size(104, 36);
            this._btnSticker.TabIndex = 3;
            this._btnSticker.Text = "In tem cốc";
            this._btnSticker.UseMnemonic = false;
            this._btnSticker.UseVisualStyleBackColor = false;
            //
            // _btnClose
            //
            this._btnClose.BackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this._btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnClose.FlatAppearance.BorderSize = 0;
            this._btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(90, 62, 43);
            this._btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnClose.ForeColor = System.Drawing.Color.White;
            this._btnClose.Location = new System.Drawing.Point(346, 506);
            this._btnClose.Name = "_btnClose";
            this._btnClose.Size = new System.Drawing.Size(98, 36);
            this._btnClose.TabIndex = 4;
            this._btnClose.Text = "Đóng";
            this._btnClose.UseMnemonic = false;
            this._btnClose.UseVisualStyleBackColor = false;
            //
            // ReceiptDialog
            //
            this.AcceptButton = this._btnClose;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(460, 560);
            this.Controls.Add(this._txtReceipt);
            this.Controls.Add(this._btnPrint);
            this.Controls.Add(this._btnPreview);
            this.Controls.Add(this._btnSticker);
            this.Controls.Add(this._btnClose);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReceiptDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Hóa đơn";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox _txtReceipt;
        private System.Windows.Forms.Button _btnPrint;
        private System.Windows.Forms.Button _btnPreview;
        private System.Windows.Forms.Button _btnSticker;
        private System.Windows.Forms.Button _btnClose;
    }
}

#nullable restore
