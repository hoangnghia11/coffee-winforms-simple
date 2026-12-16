#nullable disable
namespace CoffeeShop.WinForms.Forms
{
    partial class ProductEditorDialog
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this._lblName = new System.Windows.Forms.Label();
            this._txtName = new System.Windows.Forms.TextBox();
            this._lblPrice = new System.Windows.Forms.Label();
            this._numPrice = new System.Windows.Forms.NumericUpDown();
            this._lblCat = new System.Windows.Forms.Label();
            this._cboCategory = new System.Windows.Forms.ComboBox();
            this._chkAvailable = new System.Windows.Forms.CheckBox();
            this._picPreview = new System.Windows.Forms.PictureBox();
            this._btnChooseImg = new System.Windows.Forms.Button();
            this._lblRecipe = new System.Windows.Forms.Label();
            this._cboIngredient = new System.Windows.Forms.ComboBox();
            this._numReqQty = new System.Windows.Forms.NumericUpDown();
            this._btnAddIng = new System.Windows.Forms.Button();
            this._recipeGrid = new System.Windows.Forms.DataGridView();
            this._colIngredientName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colIngredientQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colIngredientCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._btnRemoveIng = new System.Windows.Forms.Button();
            this._lblCostPreview = new System.Windows.Forms.Label();
            this._btnCancel = new System.Windows.Forms.Button();
            this._btnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this._numPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._picPreview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._numReqQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._recipeGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // _lblName
            // 
            this._lblName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblName.Location = new System.Drawing.Point(20, 16);
            this._lblName.Name = "_lblName";
            this._lblName.Size = new System.Drawing.Size(280, 20);
            this._lblName.TabIndex = 0;
            this._lblName.Text = "Tên món *";
            // 
            // _txtName
            // 
            this._txtName.Location = new System.Drawing.Point(20, 38);
            this._txtName.Name = "_txtName";
            this._txtName.Size = new System.Drawing.Size(280, 28);
            this._txtName.TabIndex = 1;
            // 
            // _lblPrice
            // 
            this._lblPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblPrice.Location = new System.Drawing.Point(20, 76);
            this._lblPrice.Name = "_lblPrice";
            this._lblPrice.Size = new System.Drawing.Size(280, 20);
            this._lblPrice.TabIndex = 2;
            this._lblPrice.Text = "Giá bán (VNĐ) *";
            // 
            // _numPrice
            // 
            this._numPrice.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            this._numPrice.Location = new System.Drawing.Point(20, 98);
            this._numPrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            this._numPrice.Name = "_numPrice";
            this._numPrice.Size = new System.Drawing.Size(280, 28);
            this._numPrice.TabIndex = 3;
            this._numPrice.ThousandsSeparator = true;
            this._numPrice.Value = new decimal(new int[] { 30000, 0, 0, 0 });
            // 
            // _lblCat
            // 
            this._lblCat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblCat.Location = new System.Drawing.Point(20, 136);
            this._lblCat.Name = "_lblCat";
            this._lblCat.Size = new System.Drawing.Size(280, 20);
            this._lblCat.TabIndex = 4;
            this._lblCat.Text = "Danh mục *";
            // 
            // _cboCategory
            // 
            this._cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboCategory.FormattingEnabled = true;
            this._cboCategory.Location = new System.Drawing.Point(20, 158);
            this._cboCategory.Name = "_cboCategory";
            this._cboCategory.Size = new System.Drawing.Size(280, 28);
            this._cboCategory.TabIndex = 5;
            // 
            // _chkAvailable
            // 
            this._chkAvailable.Checked = true;
            this._chkAvailable.CheckState = System.Windows.Forms.CheckState.Checked;
            this._chkAvailable.Location = new System.Drawing.Point(20, 198);
            this._chkAvailable.Name = "_chkAvailable";
            this._chkAvailable.Size = new System.Drawing.Size(280, 24);
            this._chkAvailable.TabIndex = 6;
            this._chkAvailable.Text = "Đang kinh doanh (Hiển thị trên POS)";
            // 
            // _picPreview
            // 
            this._picPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._picPreview.Location = new System.Drawing.Point(20, 232);
            this._picPreview.Name = "_picPreview";
            this._picPreview.Size = new System.Drawing.Size(280, 190);
            this._picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._picPreview.TabIndex = 7;
            this._picPreview.TabStop = false;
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
            this._btnChooseImg.Location = new System.Drawing.Point(20, 430);
            this._btnChooseImg.Name = "_btnChooseImg";
            this._btnChooseImg.Size = new System.Drawing.Size(280, 34);
            this._btnChooseImg.TabIndex = 8;
            this._btnChooseImg.Text = "Chọn ảnh món (.jpg/.png)";
            this._btnChooseImg.UseMnemonic = false;
            this._btnChooseImg.UseVisualStyleBackColor = false;
            // 
            // _lblRecipe
            // 
            this._lblRecipe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblRecipe.Location = new System.Drawing.Point(324, 16);
            this._lblRecipe.Name = "_lblRecipe";
            this._lblRecipe.Size = new System.Drawing.Size(376, 20);
            this._lblRecipe.TabIndex = 9;
            this._lblRecipe.Text = "Công thức định lượng (Trừ kho tự động khi bán)";
            // 
            // _cboIngredient
            // 
            this._cboIngredient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboIngredient.FormattingEnabled = true;
            this._cboIngredient.Location = new System.Drawing.Point(324, 42);
            this._cboIngredient.Name = "_cboIngredient";
            this._cboIngredient.Size = new System.Drawing.Size(200, 28);
            this._cboIngredient.TabIndex = 10;
            // 
            // _numReqQty
            // 
            this._numReqQty.DecimalPlaces = 2;
            this._numReqQty.Location = new System.Drawing.Point(530, 42);
            this._numReqQty.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this._numReqQty.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            this._numReqQty.Name = "_numReqQty";
            this._numReqQty.Size = new System.Drawing.Size(86, 28);
            this._numReqQty.TabIndex = 11;
            this._numReqQty.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // _btnAddIng
            // 
            this._btnAddIng.BackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this._btnAddIng.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnAddIng.FlatAppearance.BorderSize = 0;
            this._btnAddIng.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(90, 62, 43);
            this._btnAddIng.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAddIng.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnAddIng.ForeColor = System.Drawing.Color.White;
            this._btnAddIng.Location = new System.Drawing.Point(622, 42);
            this._btnAddIng.Name = "_btnAddIng";
            this._btnAddIng.Size = new System.Drawing.Size(78, 28);
            this._btnAddIng.TabIndex = 12;
            this._btnAddIng.Text = "+ Thêm";
            this._btnAddIng.UseMnemonic = false;
            this._btnAddIng.UseVisualStyleBackColor = false;
            // 
            // _recipeGrid
            // 
            this._recipeGrid.AllowUserToAddRows = false;
            this._recipeGrid.AllowUserToDeleteRows = false;
            this._recipeGrid.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._recipeGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this._recipeGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._recipeGrid.BackgroundColor = System.Drawing.Color.White;
            this._recipeGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._recipeGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this._recipeGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._recipeGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this._recipeGrid.ColumnHeadersHeight = 38;
            this._recipeGrid.Columns.Add(this._colIngredientName);
            this._recipeGrid.Columns.Add(this._colIngredientQty);
            this._recipeGrid.Columns.Add(this._colIngredientCost);
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._recipeGrid.DefaultCellStyle = dataGridViewCellStyle3;
            this._recipeGrid.EnableHeadersVisualStyles = false;
            this._recipeGrid.GridColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._recipeGrid.Location = new System.Drawing.Point(324, 80);
            this._recipeGrid.MultiSelect = false;
            this._recipeGrid.Name = "_recipeGrid";
            this._recipeGrid.ReadOnly = true;
            this._recipeGrid.RowHeadersVisible = false;
            this._recipeGrid.RowTemplate.Height = 36;
            this._recipeGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._recipeGrid.Size = new System.Drawing.Size(376, 310);
            this._recipeGrid.TabIndex = 13;
            // 
            // _colIngredientName
            // 
            this._colIngredientName.HeaderText = "Nguyên liệu";
            this._colIngredientName.Name = "Name";
            this._colIngredientName.ReadOnly = true;
            // 
            // _colIngredientQty
            // 
            this._colIngredientQty.FillWeight = 60F;
            this._colIngredientQty.HeaderText = "Định lượng";
            this._colIngredientQty.Name = "Qty";
            this._colIngredientQty.ReadOnly = true;
            // 
            // _colIngredientCost
            // 
            this._colIngredientCost.FillWeight = 65F;
            this._colIngredientCost.HeaderText = "Giá vốn";
            this._colIngredientCost.Name = "Cost";
            this._colIngredientCost.ReadOnly = true;
            // 
            // _btnRemoveIng
            // 
            this._btnRemoveIng.BackColor = System.Drawing.Color.White;
            this._btnRemoveIng.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnRemoveIng.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnRemoveIng.FlatAppearance.BorderSize = 1;
            this._btnRemoveIng.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnRemoveIng.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnRemoveIng.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnRemoveIng.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnRemoveIng.Location = new System.Drawing.Point(324, 398);
            this._btnRemoveIng.Name = "_btnRemoveIng";
            this._btnRemoveIng.Size = new System.Drawing.Size(200, 32);
            this._btnRemoveIng.TabIndex = 14;
            this._btnRemoveIng.Text = "Xóa nguyên liệu đã chọn";
            this._btnRemoveIng.UseMnemonic = false;
            this._btnRemoveIng.UseVisualStyleBackColor = false;
            // 
            // _lblCostPreview
            // 
            this._lblCostPreview.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblCostPreview.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this._lblCostPreview.Location = new System.Drawing.Point(324, 438);
            this._lblCostPreview.Name = "_lblCostPreview";
            this._lblCostPreview.Size = new System.Drawing.Size(376, 26);
            this._lblCostPreview.TabIndex = 15;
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
            this._btnCancel.Location = new System.Drawing.Point(448, 502);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(120, 40);
            this._btnCancel.TabIndex = 16;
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
            this._btnSave.Location = new System.Drawing.Point(576, 502);
            this._btnSave.Name = "_btnSave";
            this._btnSave.Size = new System.Drawing.Size(132, 40);
            this._btnSave.TabIndex = 17;
            this._btnSave.Text = "Lưu sản phẩm";
            this._btnSave.UseMnemonic = false;
            this._btnSave.UseVisualStyleBackColor = false;
            // 
            // ProductEditorDialog
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(720, 560);
            this.Controls.Add(this._lblName);
            this.Controls.Add(this._txtName);
            this.Controls.Add(this._lblPrice);
            this.Controls.Add(this._numPrice);
            this.Controls.Add(this._lblCat);
            this.Controls.Add(this._cboCategory);
            this.Controls.Add(this._chkAvailable);
            this.Controls.Add(this._picPreview);
            this.Controls.Add(this._btnChooseImg);
            this.Controls.Add(this._lblRecipe);
            this.Controls.Add(this._cboIngredient);
            this.Controls.Add(this._numReqQty);
            this.Controls.Add(this._btnAddIng);
            this.Controls.Add(this._recipeGrid);
            this.Controls.Add(this._btnRemoveIng);
            this.Controls.Add(this._lblCostPreview);
            this.Controls.Add(this._btnCancel);
            this.Controls.Add(this._btnSave);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProductEditorDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm món mới";
            ((System.ComponentModel.ISupportInitialize)(this._numPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._picPreview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._numReqQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._recipeGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label _lblName;
        private System.Windows.Forms.TextBox _txtName;
        private System.Windows.Forms.Label _lblPrice;
        private System.Windows.Forms.NumericUpDown _numPrice;
        private System.Windows.Forms.Label _lblCat;
        private System.Windows.Forms.ComboBox _cboCategory;
        private System.Windows.Forms.CheckBox _chkAvailable;
        private System.Windows.Forms.PictureBox _picPreview;
        private System.Windows.Forms.Button _btnChooseImg;
        private System.Windows.Forms.Label _lblRecipe;
        private System.Windows.Forms.ComboBox _cboIngredient;
        private System.Windows.Forms.NumericUpDown _numReqQty;
        private System.Windows.Forms.Button _btnAddIng;
        private System.Windows.Forms.DataGridView _recipeGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colIngredientName;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colIngredientQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colIngredientCost;
        private System.Windows.Forms.Button _btnRemoveIng;
        private System.Windows.Forms.Label _lblCostPreview;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.Button _btnSave;
    }
}
#nullable restore
