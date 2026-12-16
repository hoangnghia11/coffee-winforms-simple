#nullable disable
namespace CoffeeShop.WinForms.Forms
{
    partial class QrSettingsDialog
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
            this._lblBank = new System.Windows.Forms.Label();
            this._cboBankCode = new System.Windows.Forms.ComboBox();
            this._lblAccNo = new System.Windows.Forms.Label();
            this._txtAccountNo = new System.Windows.Forms.TextBox();
            this._lblAccName = new System.Windows.Forms.Label();
            this._txtAccountName = new System.Windows.Forms.TextBox();
            this._lblCustomQr = new System.Windows.Forms.Label();
            this._txtCustomQrPath = new System.Windows.Forms.TextBox();
            this._btnChooseImg = new System.Windows.Forms.Button();
            this._btnClearImg = new System.Windows.Forms.Button();
            this._btnRefreshPreview = new System.Windows.Forms.Button();
            this._previewFrame = new System.Windows.Forms.Panel();
            this._picPreview = new System.Windows.Forms.PictureBox();
            this._lblStatus = new System.Windows.Forms.Label();
            this._btnCancel = new System.Windows.Forms.Button();
            this._btnSave = new System.Windows.Forms.Button();
            this._previewFrame.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._picPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // _lblBank
            // 
            this._lblBank.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblBank.Location = new System.Drawing.Point(24, 22);
            this._lblBank.Name = "_lblBank";
            this._lblBank.Size = new System.Drawing.Size(340, 20);
            this._lblBank.TabIndex = 0;
            this._lblBank.Text = "Ngân hàng (mã VietQR):";
            // 
            // _cboBankCode
            // 
            this._cboBankCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this._cboBankCode.FormattingEnabled = true;
            this._cboBankCode.Location = new System.Drawing.Point(24, 46);
            this._cboBankCode.Name = "_cboBankCode";
            this._cboBankCode.Size = new System.Drawing.Size(340, 28);
            this._cboBankCode.TabIndex = 1;
            // 
            // _lblAccNo
            // 
            this._lblAccNo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblAccNo.Location = new System.Drawing.Point(24, 86);
            this._lblAccNo.Name = "_lblAccNo";
            this._lblAccNo.Size = new System.Drawing.Size(340, 20);
            this._lblAccNo.TabIndex = 2;
            this._lblAccNo.Text = "Số tài khoản:";
            // 
            // _txtAccountNo
            // 
            this._txtAccountNo.Location = new System.Drawing.Point(24, 110);
            this._txtAccountNo.Name = "_txtAccountNo";
            this._txtAccountNo.Size = new System.Drawing.Size(340, 28);
            this._txtAccountNo.TabIndex = 3;
            // 
            // _lblAccName
            // 
            this._lblAccName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblAccName.Location = new System.Drawing.Point(24, 150);
            this._lblAccName.Name = "_lblAccName";
            this._lblAccName.Size = new System.Drawing.Size(340, 20);
            this._lblAccName.TabIndex = 4;
            this._lblAccName.Text = "Tên chủ tài khoản:";
            // 
            // _txtAccountName
            // 
            this._txtAccountName.Location = new System.Drawing.Point(24, 174);
            this._txtAccountName.Name = "_txtAccountName";
            this._txtAccountName.Size = new System.Drawing.Size(340, 28);
            this._txtAccountName.TabIndex = 5;
            // 
            // _lblCustomQr
            // 
            this._lblCustomQr.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblCustomQr.Location = new System.Drawing.Point(24, 214);
            this._lblCustomQr.Name = "_lblCustomQr";
            this._lblCustomQr.Size = new System.Drawing.Size(340, 20);
            this._lblCustomQr.TabIndex = 6;
            this._lblCustomQr.Text = "Ảnh QR riêng (tùy chọn — trống = dùng VietQR):";
            // 
            // _txtCustomQrPath
            // 
            this._txtCustomQrPath.Location = new System.Drawing.Point(24, 238);
            this._txtCustomQrPath.Name = "_txtCustomQrPath";
            this._txtCustomQrPath.ReadOnly = true;
            this._txtCustomQrPath.Size = new System.Drawing.Size(340, 28);
            this._txtCustomQrPath.TabIndex = 7;
            // 
            // _btnChooseImg
            // 
            this._btnChooseImg.BackColor = System.Drawing.Color.White;
            this._btnChooseImg.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnChooseImg.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnChooseImg.FlatAppearance.BorderSize = 1;
            this._btnChooseImg.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnChooseImg.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnChooseImg.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnChooseImg.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnChooseImg.Location = new System.Drawing.Point(24, 274);
            this._btnChooseImg.Name = "_btnChooseImg";
            this._btnChooseImg.Size = new System.Drawing.Size(128, 32);
            this._btnChooseImg.TabIndex = 8;
            this._btnChooseImg.Text = "Chọn ảnh QR...";
            this._btnChooseImg.UseMnemonic = false;
            this._btnChooseImg.UseVisualStyleBackColor = false;
            // 
            // _btnClearImg
            // 
            this._btnClearImg.BackColor = System.Drawing.Color.White;
            this._btnClearImg.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnClearImg.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnClearImg.FlatAppearance.BorderSize = 1;
            this._btnClearImg.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnClearImg.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnClearImg.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnClearImg.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnClearImg.Location = new System.Drawing.Point(160, 274);
            this._btnClearImg.Name = "_btnClearImg";
            this._btnClearImg.Size = new System.Drawing.Size(112, 32);
            this._btnClearImg.TabIndex = 9;
            this._btnClearImg.Text = "Dùng VietQR";
            this._btnClearImg.UseMnemonic = false;
            this._btnClearImg.UseVisualStyleBackColor = false;
            // 
            // _btnRefreshPreview
            // 
            this._btnRefreshPreview.BackColor = System.Drawing.Color.White;
            this._btnRefreshPreview.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnRefreshPreview.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnRefreshPreview.FlatAppearance.BorderSize = 1;
            this._btnRefreshPreview.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnRefreshPreview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnRefreshPreview.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnRefreshPreview.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnRefreshPreview.Location = new System.Drawing.Point(278, 274);
            this._btnRefreshPreview.Name = "_btnRefreshPreview";
            this._btnRefreshPreview.Size = new System.Drawing.Size(86, 32);
            this._btnRefreshPreview.TabIndex = 10;
            this._btnRefreshPreview.Text = "Xem trước";
            this._btnRefreshPreview.UseMnemonic = false;
            this._btnRefreshPreview.UseVisualStyleBackColor = false;
            // 
            // _previewFrame
            // 
            this._previewFrame.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._previewFrame.Controls.Add(this._picPreview);
            this._previewFrame.Location = new System.Drawing.Point(392, 24);
            this._previewFrame.Name = "_previewFrame";
            this._previewFrame.Padding = new System.Windows.Forms.Padding(8);
            this._previewFrame.Size = new System.Drawing.Size(224, 248);
            this._previewFrame.TabIndex = 11;
            // 
            // _picPreview
            // 
            this._picPreview.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._picPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this._picPreview.Location = new System.Drawing.Point(8, 8);
            this._picPreview.Name = "_picPreview";
            this._picPreview.Size = new System.Drawing.Size(208, 232);
            this._picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._picPreview.TabIndex = 0;
            this._picPreview.TabStop = false;
            // 
            // _lblStatus
            // 
            this._lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this._lblStatus.ForeColor = System.Drawing.Color.FromArgb(122, 106, 99);
            this._lblStatus.Location = new System.Drawing.Point(392, 278);
            this._lblStatus.Name = "_lblStatus";
            this._lblStatus.Size = new System.Drawing.Size(224, 44);
            this._lblStatus.TabIndex = 12;
            this._lblStatus.TextAlign = System.Drawing.ContentAlignment.TopCenter;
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
            this._btnCancel.Location = new System.Drawing.Point(392, 330);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(100, 38);
            this._btnCancel.TabIndex = 13;
            this._btnCancel.Text = "Hủy";
            this._btnCancel.UseMnemonic = false;
            this._btnCancel.UseVisualStyleBackColor = false;
            // 
            // _btnSave
            // 
            this._btnSave.BackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this._btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnSave.FlatAppearance.BorderSize = 0;
            this._btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(90, 62, 43);
            this._btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnSave.ForeColor = System.Drawing.Color.White;
            this._btnSave.Location = new System.Drawing.Point(500, 330);
            this._btnSave.Name = "_btnSave";
            this._btnSave.Size = new System.Drawing.Size(116, 38);
            this._btnSave.TabIndex = 14;
            this._btnSave.Text = "Lưu cấu hình";
            this._btnSave.UseMnemonic = false;
            this._btnSave.UseVisualStyleBackColor = false;
            // 
            // QrSettingsDialog
            // 
            this.AcceptButton = this._btnSave;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(640, 390);
            this.Controls.Add(this._lblBank);
            this.Controls.Add(this._cboBankCode);
            this.Controls.Add(this._lblAccNo);
            this.Controls.Add(this._txtAccountNo);
            this.Controls.Add(this._lblAccName);
            this.Controls.Add(this._txtAccountName);
            this.Controls.Add(this._lblCustomQr);
            this.Controls.Add(this._txtCustomQrPath);
            this.Controls.Add(this._btnChooseImg);
            this.Controls.Add(this._btnClearImg);
            this.Controls.Add(this._btnRefreshPreview);
            this.Controls.Add(this._previewFrame);
            this.Controls.Add(this._lblStatus);
            this.Controls.Add(this._btnCancel);
            this.Controls.Add(this._btnSave);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "QrSettingsDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cài đặt mã QR chuyển khoản";
            this._previewFrame.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._picPreview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label _lblBank;
        private System.Windows.Forms.ComboBox _cboBankCode;
        private System.Windows.Forms.Label _lblAccNo;
        private System.Windows.Forms.TextBox _txtAccountNo;
        private System.Windows.Forms.Label _lblAccName;
        private System.Windows.Forms.TextBox _txtAccountName;
        private System.Windows.Forms.Label _lblCustomQr;
        private System.Windows.Forms.TextBox _txtCustomQrPath;
        private System.Windows.Forms.Button _btnChooseImg;
        private System.Windows.Forms.Button _btnClearImg;
        private System.Windows.Forms.Button _btnRefreshPreview;
        private System.Windows.Forms.Panel _previewFrame;
        private System.Windows.Forms.PictureBox _picPreview;
        private System.Windows.Forms.Label _lblStatus;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.Button _btnSave;
    }
}
#nullable restore
