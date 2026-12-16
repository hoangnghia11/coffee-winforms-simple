#nullable disable

namespace CoffeeShop.WinForms.Forms
{
    partial class AddIngredientDialog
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
            this._lblName = new System.Windows.Forms.Label();
            this._txtName = new System.Windows.Forms.TextBox();
            this._lblUnit = new System.Windows.Forms.Label();
            this._txtUnit = new System.Windows.Forms.TextBox();
            this._lblInitQty = new System.Windows.Forms.Label();
            this._numInitQty = new System.Windows.Forms.NumericUpDown();
            this._lblMinQty = new System.Windows.Forms.Label();
            this._numMinQty = new System.Windows.Forms.NumericUpDown();
            this._lblInitCost = new System.Windows.Forms.Label();
            this._numInitCost = new System.Windows.Forms.NumericUpDown();
            this._btnCancel = new System.Windows.Forms.Button();
            this._btnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this._numInitQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._numMinQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._numInitCost)).BeginInit();
            this.SuspendLayout();
            //
            // _lblName
            //
            this._lblName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblName.Location = new System.Drawing.Point(20, 16);
            this._lblName.Name = "_lblName";
            this._lblName.Size = new System.Drawing.Size(380, 20);
            this._lblName.TabIndex = 0;
            this._lblName.Text = "Tên nguyên liệu *";
            //
            // _txtName
            //
            this._txtName.Location = new System.Drawing.Point(20, 38);
            this._txtName.Name = "_txtName";
            this._txtName.Size = new System.Drawing.Size(380, 28);
            this._txtName.TabIndex = 1;
            //
            // _lblUnit
            //
            this._lblUnit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblUnit.Location = new System.Drawing.Point(20, 76);
            this._lblUnit.Name = "_lblUnit";
            this._lblUnit.Size = new System.Drawing.Size(380, 20);
            this._lblUnit.TabIndex = 2;
            this._lblUnit.Text = "Đơn vị tính (g, ml, túi, quả...) *";
            //
            // _txtUnit
            //
            this._txtUnit.Location = new System.Drawing.Point(20, 98);
            this._txtUnit.Name = "_txtUnit";
            this._txtUnit.Size = new System.Drawing.Size(380, 28);
            this._txtUnit.TabIndex = 3;
            //
            // _lblInitQty
            //
            this._lblInitQty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblInitQty.Location = new System.Drawing.Point(20, 136);
            this._lblInitQty.Name = "_lblInitQty";
            this._lblInitQty.Size = new System.Drawing.Size(380, 20);
            this._lblInitQty.TabIndex = 4;
            this._lblInitQty.Text = "Số lượng tồn ban đầu";
            //
            // _numInitQty
            //
            this._numInitQty.DecimalPlaces = 2;
            this._numInitQty.Location = new System.Drawing.Point(20, 158);
            this._numInitQty.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this._numInitQty.Name = "_numInitQty";
            this._numInitQty.Size = new System.Drawing.Size(380, 28);
            this._numInitQty.TabIndex = 5;
            //
            // _lblMinQty
            //
            this._lblMinQty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblMinQty.Location = new System.Drawing.Point(20, 196);
            this._lblMinQty.Name = "_lblMinQty";
            this._lblMinQty.Size = new System.Drawing.Size(380, 20);
            this._lblMinQty.TabIndex = 6;
            this._lblMinQty.Text = "Ngưỡng cảnh báo sắp hết";
            //
            // _numMinQty
            //
            this._numMinQty.DecimalPlaces = 2;
            this._numMinQty.Location = new System.Drawing.Point(20, 218);
            this._numMinQty.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this._numMinQty.Name = "_numMinQty";
            this._numMinQty.Size = new System.Drawing.Size(380, 28);
            this._numMinQty.TabIndex = 7;
            this._numMinQty.Value = new decimal(new int[] { 100, 0, 0, 0 });
            //
            // _lblInitCost
            //
            this._lblInitCost.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblInitCost.Location = new System.Drawing.Point(20, 256);
            this._lblInitCost.Name = "_lblInitCost";
            this._lblInitCost.Size = new System.Drawing.Size(380, 20);
            this._lblInitCost.TabIndex = 8;
            this._lblInitCost.Text = "Tổng tiền vốn nhập ban đầu (VNĐ)";
            //
            // _numInitCost
            //
            this._numInitCost.Location = new System.Drawing.Point(20, 278);
            this._numInitCost.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this._numInitCost.Name = "_numInitCost";
            this._numInitCost.Size = new System.Drawing.Size(380, 28);
            this._numInitCost.TabIndex = 9;
            this._numInitCost.ThousandsSeparator = true;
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
            this._btnCancel.Location = new System.Drawing.Point(188, 310);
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
            this._btnSave.Location = new System.Drawing.Point(296, 310);
            this._btnSave.Name = "_btnSave";
            this._btnSave.Size = new System.Drawing.Size(120, 36);
            this._btnSave.TabIndex = 11;
            this._btnSave.Text = "Lưu nguyên liệu";
            this._btnSave.UseMnemonic = false;
            this._btnSave.UseVisualStyleBackColor = false;
            //
            // AddIngredientDialog
            //
            this.AcceptButton = this._btnSave;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(420, 360);
            this.Controls.Add(this._lblName);
            this.Controls.Add(this._txtName);
            this.Controls.Add(this._lblUnit);
            this.Controls.Add(this._txtUnit);
            this.Controls.Add(this._lblInitQty);
            this.Controls.Add(this._numInitQty);
            this.Controls.Add(this._lblMinQty);
            this.Controls.Add(this._numMinQty);
            this.Controls.Add(this._lblInitCost);
            this.Controls.Add(this._numInitCost);
            this.Controls.Add(this._btnCancel);
            this.Controls.Add(this._btnSave);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddIngredientDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm nguyên liệu mới";
            ((System.ComponentModel.ISupportInitialize)(this._numInitQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._numMinQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._numInitCost)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label _lblName;
        private System.Windows.Forms.TextBox _txtName;
        private System.Windows.Forms.Label _lblUnit;
        private System.Windows.Forms.TextBox _txtUnit;
        private System.Windows.Forms.Label _lblInitQty;
        private System.Windows.Forms.NumericUpDown _numInitQty;
        private System.Windows.Forms.Label _lblMinQty;
        private System.Windows.Forms.NumericUpDown _numMinQty;
        private System.Windows.Forms.Label _lblInitCost;
        private System.Windows.Forms.NumericUpDown _numInitCost;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.Button _btnSave;
    }
}

#nullable restore
