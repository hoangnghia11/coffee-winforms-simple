#nullable disable

namespace CoffeeShop.WinForms.Forms
{
    partial class ImportStockDialog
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
            this._lblIng = new System.Windows.Forms.Label();
            this._cboIng = new System.Windows.Forms.ComboBox();
            this._lblQty = new System.Windows.Forms.Label();
            this._numQty = new System.Windows.Forms.NumericUpDown();
            this._lblCost = new System.Windows.Forms.Label();
            this._numCost = new System.Windows.Forms.NumericUpDown();
            this._lblNote = new System.Windows.Forms.Label();
            this._txtNote = new System.Windows.Forms.TextBox();
            this._btnCancel = new System.Windows.Forms.Button();
            this._btnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this._numQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._numCost)).BeginInit();
            this.SuspendLayout();
            //
            // _lblIng
            //
            this._lblIng.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblIng.Location = new System.Drawing.Point(20, 16);
            this._lblIng.Name = "_lblIng";
            this._lblIng.Size = new System.Drawing.Size(380, 20);
            this._lblIng.TabIndex = 0;
            this._lblIng.Text = "Nguyên liệu *";
            //
            // _cboIng
            //
            this._cboIng.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboIng.FormattingEnabled = true;
            this._cboIng.Location = new System.Drawing.Point(20, 38);
            this._cboIng.Name = "_cboIng";
            this._cboIng.Size = new System.Drawing.Size(380, 28);
            this._cboIng.TabIndex = 1;
            //
            // _lblQty
            //
            this._lblQty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblQty.Location = new System.Drawing.Point(20, 76);
            this._lblQty.Name = "_lblQty";
            this._lblQty.Size = new System.Drawing.Size(380, 20);
            this._lblQty.TabIndex = 2;
            this._lblQty.Text = "Số lượng nhập thêm *";
            //
            // _numQty
            //
            this._numQty.DecimalPlaces = 2;
            this._numQty.Location = new System.Drawing.Point(20, 98);
            this._numQty.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this._numQty.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            this._numQty.Name = "_numQty";
            this._numQty.Size = new System.Drawing.Size(380, 28);
            this._numQty.TabIndex = 3;
            this._numQty.Value = new decimal(new int[] { 100, 0, 0, 0 });
            //
            // _lblCost
            //
            this._lblCost.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblCost.Location = new System.Drawing.Point(20, 136);
            this._lblCost.Name = "_lblCost";
            this._lblCost.Size = new System.Drawing.Size(380, 20);
            this._lblCost.TabIndex = 4;
            this._lblCost.Text = "Tổng chi phí lô nhập (VNĐ)";
            //
            // _numCost
            //
            this._numCost.Location = new System.Drawing.Point(20, 158);
            this._numCost.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this._numCost.Name = "_numCost";
            this._numCost.Size = new System.Drawing.Size(380, 28);
            this._numCost.TabIndex = 5;
            this._numCost.ThousandsSeparator = true;
            //
            // _lblNote
            //
            this._lblNote.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblNote.Location = new System.Drawing.Point(20, 196);
            this._lblNote.Name = "_lblNote";
            this._lblNote.Size = new System.Drawing.Size(380, 20);
            this._lblNote.TabIndex = 6;
            this._lblNote.Text = "Ghi chú / Nhà cung cấp";
            //
            // _txtNote
            //
            this._txtNote.Location = new System.Drawing.Point(20, 218);
            this._txtNote.Name = "_txtNote";
            this._txtNote.Size = new System.Drawing.Size(380, 28);
            this._txtNote.TabIndex = 7;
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
            this._btnCancel.Location = new System.Drawing.Point(188, 268);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(100, 36);
            this._btnCancel.TabIndex = 8;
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
            this._btnSave.Location = new System.Drawing.Point(296, 268);
            this._btnSave.Name = "_btnSave";
            this._btnSave.Size = new System.Drawing.Size(120, 36);
            this._btnSave.TabIndex = 9;
            this._btnSave.Text = "Xác nhận nhập";
            this._btnSave.UseMnemonic = false;
            this._btnSave.UseVisualStyleBackColor = false;
            //
            // ImportStockDialog
            //
            this.AcceptButton = this._btnSave;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(420, 320);
            this.Controls.Add(this._lblIng);
            this.Controls.Add(this._cboIng);
            this.Controls.Add(this._lblQty);
            this.Controls.Add(this._numQty);
            this.Controls.Add(this._lblCost);
            this.Controls.Add(this._numCost);
            this.Controls.Add(this._lblNote);
            this.Controls.Add(this._txtNote);
            this.Controls.Add(this._btnCancel);
            this.Controls.Add(this._btnSave);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ImportStockDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nhập kho nguyên liệu";
            ((System.ComponentModel.ISupportInitialize)(this._numQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._numCost)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label _lblIng;
        private System.Windows.Forms.ComboBox _cboIng;
        private System.Windows.Forms.Label _lblQty;
        private System.Windows.Forms.NumericUpDown _numQty;
        private System.Windows.Forms.Label _lblCost;
        private System.Windows.Forms.NumericUpDown _numCost;
        private System.Windows.Forms.Label _lblNote;
        private System.Windows.Forms.TextBox _txtNote;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.Button _btnSave;
    }
}

#nullable restore
