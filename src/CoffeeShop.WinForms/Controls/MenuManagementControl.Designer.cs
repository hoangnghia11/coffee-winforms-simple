#nullable disable

namespace CoffeeShop.WinForms.Controls
{
    partial class MenuManagementControl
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
            System.Windows.Forms.DataGridViewCellStyle gridHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle gridDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle gridAltStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this._topPanel = new System.Windows.Forms.Panel();
            this._flowTop = new System.Windows.Forms.FlowLayoutPanel();
            this._cboCategory = new System.Windows.Forms.ComboBox();
            this._txtSearch = new System.Windows.Forms.TextBox();
            this._btnAdd = new System.Windows.Forms.Button();
            this._btnEdit = new System.Windows.Forms.Button();
            this._btnDelete = new System.Windows.Forms.Button();
            this._gridCard = new System.Windows.Forms.Panel();
            this._grid = new System.Windows.Forms.DataGridView();
            this._colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colMargin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colRecipe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this._topPanel.SuspendLayout();
            this._flowTop.SuspendLayout();
            this._gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.SuspendLayout();

            // _topPanel
            this._topPanel.BackColor = System.Drawing.Color.White;
            this._topPanel.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._topPanel.Controls.Add(this._flowTop);
            this._topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._topPanel.Location = new System.Drawing.Point(16, 16);
            this._topPanel.Name = "_topPanel";
            this._topPanel.Padding = new System.Windows.Forms.Padding(12);
            this._topPanel.Size = new System.Drawing.Size(1088, 62);
            this._topPanel.TabIndex = 0;

            // _flowTop
            this._flowTop.Controls.Add(this._cboCategory);
            this._flowTop.Controls.Add(this._txtSearch);
            this._flowTop.Controls.Add(this._btnAdd);
            this._flowTop.Controls.Add(this._btnEdit);
            this._flowTop.Controls.Add(this._btnDelete);
            this._flowTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowTop.Location = new System.Drawing.Point(12, 12);
            this._flowTop.Name = "_flowTop";
            this._flowTop.Size = new System.Drawing.Size(1064, 38);
            this._flowTop.TabIndex = 0;
            this._flowTop.WrapContents = false;

            // _cboCategory
            this._cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboCategory.Location = new System.Drawing.Point(3, 3);
            this._cboCategory.Name = "_cboCategory";
            this._cboCategory.Size = new System.Drawing.Size(170, 23);
            this._cboCategory.TabIndex = 0;

            // _txtSearch
            this._txtSearch.Location = new System.Drawing.Point(179, 3);
            this._txtSearch.Name = "_txtSearch";
            this._txtSearch.PlaceholderText = "Tìm tên món...";
            this._txtSearch.Size = new System.Drawing.Size(220, 23);
            this._txtSearch.TabIndex = 1;

            // _btnAdd
            this._btnAdd.BackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this._btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnAdd.FlatAppearance.BorderSize = 0;
            this._btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(90, 62, 43);
            this._btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnAdd.ForeColor = System.Drawing.Color.White;
            this._btnAdd.Location = new System.Drawing.Point(405, 3);
            this._btnAdd.Name = "_btnAdd";
            this._btnAdd.Size = new System.Drawing.Size(125, 32);
            this._btnAdd.TabIndex = 2;
            this._btnAdd.Text = "+ Thêm món";
            this._btnAdd.UseMnemonic = false;
            this._btnAdd.UseVisualStyleBackColor = false;

            // _btnEdit
            this._btnEdit.BackColor = System.Drawing.Color.White;
            this._btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnEdit.FlatAppearance.BorderSize = 1;
            this._btnEdit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnEdit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnEdit.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnEdit.Location = new System.Drawing.Point(536, 3);
            this._btnEdit.Name = "_btnEdit";
            this._btnEdit.Size = new System.Drawing.Size(100, 32);
            this._btnEdit.TabIndex = 3;
            this._btnEdit.Text = "Sửa món";
            this._btnEdit.UseMnemonic = false;
            this._btnEdit.UseVisualStyleBackColor = false;

            // _btnDelete
            this._btnDelete.BackColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this._btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnDelete.FlatAppearance.BorderSize = 0;
            this._btnDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(142, 0, 0);
            this._btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnDelete.ForeColor = System.Drawing.Color.White;
            this._btnDelete.Location = new System.Drawing.Point(642, 3);
            this._btnDelete.Name = "_btnDelete";
            this._btnDelete.Size = new System.Drawing.Size(96, 32);
            this._btnDelete.TabIndex = 4;
            this._btnDelete.Text = "Xóa món";
            this._btnDelete.UseMnemonic = false;
            this._btnDelete.UseVisualStyleBackColor = false;

            // _gridCard
            this._gridCard.BackColor = System.Drawing.Color.White;
            this._gridCard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._gridCard.Controls.Add(this._grid);
            this._gridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridCard.Location = new System.Drawing.Point(16, 78);
            this._gridCard.Name = "_gridCard";
            this._gridCard.Padding = new System.Windows.Forms.Padding(14);
            this._gridCard.Size = new System.Drawing.Size(1088, 586);
            this._gridCard.TabIndex = 1;

            // _grid
            gridAltStyle.BackColor = System.Drawing.Color.White;
            gridAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            gridAltStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            gridAltStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            gridAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            gridAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            gridHeaderStyle.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            gridHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            gridHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            gridHeaderStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            gridHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            gridHeaderStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            gridDefaultStyle.BackColor = System.Drawing.Color.White;
            gridDefaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            gridDefaultStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            gridDefaultStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            gridDefaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            gridDefaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            this._grid.AllowUserToResizeRows = false;
            this._grid.AlternatingRowsDefaultCellStyle = gridAltStyle;
            this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this._grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this._grid.ColumnHeadersDefaultCellStyle = gridHeaderStyle;
            this._grid.ColumnHeadersHeight = 38;
            this._grid.Columns.Add(this._colId);
            this._grid.Columns.Add(this._colName);
            this._grid.Columns.Add(this._colCategory);
            this._grid.Columns.Add(this._colPrice);
            this._grid.Columns.Add(this._colCost);
            this._grid.Columns.Add(this._colMargin);
            this._grid.Columns.Add(this._colRecipe);
            this._grid.Columns.Add(this._colStatus);
            this._grid.DefaultCellStyle = gridDefaultStyle;
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.EnableHeadersVisualStyles = false;
            this._grid.GridColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._grid.Location = new System.Drawing.Point(14, 14);
            this._grid.MultiSelect = false;
            this._grid.Name = "_grid";
            this._grid.ReadOnly = true;
            this._grid.RowHeadersVisible = false;
            this._grid.RowTemplate.Height = 36;
            this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._grid.Size = new System.Drawing.Size(1060, 558);
            this._grid.TabIndex = 0;

            // _colId
            this._colId.FillWeight = 35F;
            this._colId.HeaderText = "ID";
            this._colId.Name = "Id";
            this._colId.ReadOnly = true;

            // _colName
            this._colName.HeaderText = "Tên món";
            this._colName.Name = "Name";
            this._colName.ReadOnly = true;

            // _colCategory
            this._colCategory.HeaderText = "Danh mục";
            this._colCategory.Name = "Category";
            this._colCategory.ReadOnly = true;

            // _colPrice
            this._colPrice.HeaderText = "Giá bán";
            this._colPrice.Name = "Price";
            this._colPrice.ReadOnly = true;

            // _colCost
            this._colCost.HeaderText = "Giá vốn";
            this._colCost.Name = "Cost";
            this._colCost.ReadOnly = true;

            // _colMargin
            this._colMargin.HeaderText = "Lãi gộp";
            this._colMargin.Name = "Margin";
            this._colMargin.ReadOnly = true;

            // _colRecipe
            this._colRecipe.HeaderText = "Công thức";
            this._colRecipe.Name = "Recipe";
            this._colRecipe.ReadOnly = true;

            // _colStatus
            this._colStatus.HeaderText = "Trạng thái";
            this._colStatus.Name = "Status";
            this._colStatus.ReadOnly = true;

            // MenuManagementControl
            this.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this.Controls.Add(this._gridCard);
            this.Controls.Add(this._topPanel);
            this.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Name = "MenuManagementControl";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1120, 680);

            this._topPanel.ResumeLayout(false);
            this._flowTop.ResumeLayout(false);
            this._flowTop.PerformLayout();
            this._gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel _topPanel;
        private System.Windows.Forms.FlowLayoutPanel _flowTop;
        private System.Windows.Forms.ComboBox _cboCategory;
        private System.Windows.Forms.TextBox _txtSearch;
        private System.Windows.Forms.Button _btnAdd;
        private System.Windows.Forms.Button _btnEdit;
        private System.Windows.Forms.Button _btnDelete;
        private System.Windows.Forms.Panel _gridCard;
        private System.Windows.Forms.DataGridView _grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colMargin;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colRecipe;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colStatus;
    }
}

#nullable restore
