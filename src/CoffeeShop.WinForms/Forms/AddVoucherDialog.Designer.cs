#nullable disable

namespace CoffeeShop.WinForms.Forms
{
    partial class AddVoucherDialog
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
            this._lblCode = new System.Windows.Forms.Label();
            this._txtCode = new System.Windows.Forms.TextBox();
            this._lblPercent = new System.Windows.Forms.Label();
            this._numPercent = new System.Windows.Forms.NumericUpDown();
            this._lblMinOrder = new System.Windows.Forms.Label();
            this._numMinOrder = new System.Windows.Forms.NumericUpDown();
            this._lblDesc = new System.Windows.Forms.Label();
            this._txtDesc = new System.Windows.Forms.TextBox();
            this._chkHasExpiry = new System.Windows.Forms.CheckBox();
            this._dtExpiry = new System.Windows.Forms.DateTimePicker();
            this._btnCancel = new System.Windows.Forms.Button();
            this._btnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this._numPercent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._numMinOrder)).BeginInit();
            this.SuspendLayout();
            //
            // _lblCode
            //
            this._lblCode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblCode.Location = new System.Drawing.Point(20, 16);
            this._lblCode.Name = "_lblCode";
            this._lblCode.Size = new System.Drawing.Size(380, 20);
            this._lblCode.TabIndex = 0;
            this._lblCode.Text = "Mã Voucher *";
            //
            // _txtCode
            //
            this._txtCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this._txtCode.Location = new System.Drawing.Point(20, 38);
            this._txtCode.Name = "_txtCode";
            this._txtCode.Size = new System.Drawing.Size(380, 28);
            this._txtCode.TabIndex = 1;
            //
            // _lblPercent
            //
            this._lblPercent.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblPercent.Location = new System.Drawing.Point(20, 76);
            this._lblPercent.Name = "_lblPercent";
            this._lblPercent.Size = new System.Drawing.Size(380, 20);
            this._lblPercent.TabIndex = 2;
            this._lblPercent.Text = "Phần trăm giảm giá (1-100%) *";
            //
            // _numPercent
            //
            this._numPercent.Location = new System.Drawing.Point(20, 98);
            this._numPercent.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this._numPercent.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this._numPercent.Name = "_numPercent";
            this._numPercent.Size = new System.Drawing.Size(380, 28);
            this._numPercent.TabIndex = 3;
            this._numPercent.Value = new decimal(new int[] { 10, 0, 0, 0 });
            //
            // _lblMinOrder
            //
            this._lblMinOrder.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblMinOrder.Location = new System.Drawing.Point(20, 136);
            this._lblMinOrder.Name = "_lblMinOrder";
            this._lblMinOrder.Size = new System.Drawing.Size(380, 20);
            this._lblMinOrder.TabIndex = 4;
            this._lblMinOrder.Text = "Đơn tối thiểu áp dụng (VNĐ)";
            //
            // _numMinOrder
            //
            this._numMinOrder.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            this._numMinOrder.Location = new System.Drawing.Point(20, 158);
            this._numMinOrder.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            this._numMinOrder.Name = "_numMinOrder";
            this._numMinOrder.Size = new System.Drawing.Size(380, 28);
            this._numMinOrder.TabIndex = 5;
            this._numMinOrder.ThousandsSeparator = true;
            //
            // _lblDesc
            //
            this._lblDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblDesc.Location = new System.Drawing.Point(20, 236);
            this._lblDesc.Name = "_lblDesc";
            this._lblDesc.Size = new System.Drawing.Size(380, 20);
            this._lblDesc.TabIndex = 8;
            this._lblDesc.Text = "Mô tả";
            //
            // _txtDesc
            //
            this._txtDesc.Location = new System.Drawing.Point(20, 258);
            this._txtDesc.Name = "_txtDesc";
            this._txtDesc.Size = new System.Drawing.Size(380, 28);
            this._txtDesc.TabIndex = 9;
            //
            // _chkHasExpiry
            //
            this._chkHasExpiry.Location = new System.Drawing.Point(20, 200);
            this._chkHasExpiry.Name = "_chkHasExpiry";
            this._chkHasExpiry.Size = new System.Drawing.Size(170, 24);
            this._chkHasExpiry.TabIndex = 6;
            this._chkHasExpiry.Text = "Giới hạn ngày hết hạn";
            this._chkHasExpiry.UseVisualStyleBackColor = true;
            //
            // _dtExpiry
            //
            this._dtExpiry.Enabled = false;
            this._dtExpiry.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtExpiry.Location = new System.Drawing.Point(196, 198);
            this._dtExpiry.Name = "_dtExpiry";
            this._dtExpiry.Size = new System.Drawing.Size(204, 28);
            this._dtExpiry.TabIndex = 7;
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
            this._btnCancel.Location = new System.Drawing.Point(188, 316);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(100, 36);
            this._btnCancel.TabIndex = 10;
            this._btnCancel.Text = "Hủy";
            this._btnCancel.UseMnemonic = false;
            this._btnCancel.UseVisualStyleBackColor = false;
            //
            // _btnSave
            //
            this._btnSave.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this._btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnSave.FlatAppearance.BorderSize = 0;
            this._btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this._btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnSave.ForeColor = System.Drawing.Color.White;
            this._btnSave.Location = new System.Drawing.Point(296, 316);
            this._btnSave.Name = "_btnSave";
            this._btnSave.Size = new System.Drawing.Size(120, 36);
            this._btnSave.TabIndex = 11;
            this._btnSave.Text = "Tạo mã";
            this._btnSave.UseMnemonic = false;
            this._btnSave.UseVisualStyleBackColor = false;
            //
            // AddVoucherDialog
            //
            this.AcceptButton = this._btnSave;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(420, 370);
            this.Controls.Add(this._lblCode);
            this.Controls.Add(this._txtCode);
            this.Controls.Add(this._lblPercent);
            this.Controls.Add(this._numPercent);
            this.Controls.Add(this._lblMinOrder);
            this.Controls.Add(this._numMinOrder);
            this.Controls.Add(this._lblDesc);
            this.Controls.Add(this._txtDesc);
            this.Controls.Add(this._chkHasExpiry);
            this.Controls.Add(this._dtExpiry);
            this.Controls.Add(this._btnCancel);
            this.Controls.Add(this._btnSave);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddVoucherDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm mã khuyến mãi";
            ((System.ComponentModel.ISupportInitialize)(this._numPercent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._numMinOrder)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label _lblCode;
        private System.Windows.Forms.TextBox _txtCode;
        private System.Windows.Forms.Label _lblPercent;
        private System.Windows.Forms.NumericUpDown _numPercent;
        private System.Windows.Forms.Label _lblMinOrder;
        private System.Windows.Forms.NumericUpDown _numMinOrder;
        private System.Windows.Forms.Label _lblDesc;
        private System.Windows.Forms.TextBox _txtDesc;
        private System.Windows.Forms.CheckBox _chkHasExpiry;
        private System.Windows.Forms.DateTimePicker _dtExpiry;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.Button _btnSave;
    }
}

#nullable restore
