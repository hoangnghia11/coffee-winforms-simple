#nullable disable

namespace CoffeeShop.WinForms.Controls
{
    partial class WarehouseControl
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
            System.Windows.Forms.DataGridViewCellStyle stockHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle stockDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle stockAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle logHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle logDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle logAltStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this._tabs = new System.Windows.Forms.TabControl();
            this._tabStock = new System.Windows.Forms.TabPage();
            this._stockBar = new System.Windows.Forms.Panel();
            this._flowStockBar = new System.Windows.Forms.FlowLayoutPanel();
            this._txtSearch = new System.Windows.Forms.TextBox();
            this._chkLowStockOnly = new System.Windows.Forms.CheckBox();
            this._btnAddIngredient = new System.Windows.Forms.Button();
            this._btnImport = new System.Windows.Forms.Button();
            this._btnExport = new System.Windows.Forms.Button();
            this._btnSaveMin = new System.Windows.Forms.Button();
            this._stockGridCard = new System.Windows.Forms.Panel();
            this._stockGrid = new System.Windows.Forms.DataGridView();
            this._colStockId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colStockName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colStockUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colStockQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colStockMinQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colStockAvgCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colStockStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._tabLogs = new System.Windows.Forms.TabPage();
            this._logBar = new System.Windows.Forms.Panel();
            this._flowLogBar = new System.Windows.Forms.FlowLayoutPanel();
            this._lblLogFrom = new System.Windows.Forms.Label();
            this._dtStart = new System.Windows.Forms.DateTimePicker();
            this._lblLogTo = new System.Windows.Forms.Label();
            this._dtEnd = new System.Windows.Forms.DateTimePicker();
            this._cboFilterIng = new System.Windows.Forms.ComboBox();
            this._cboFilterType = new System.Windows.Forms.ComboBox();
            this._btnSearchLogs = new System.Windows.Forms.Button();
            this._btnExportLogsCsv = new System.Windows.Forms.Button();
            this._logGridCard = new System.Windows.Forms.Panel();
            this._logGrid = new System.Windows.Forms.DataGridView();
            this._colLogCreatedAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colLogIngredient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colLogType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colLogQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colLogTotalCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colLogUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colLogNote = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this._tabs.SuspendLayout();
            this._tabStock.SuspendLayout();
            this._stockBar.SuspendLayout();
            this._flowStockBar.SuspendLayout();
            this._stockGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._stockGrid)).BeginInit();
            this._tabLogs.SuspendLayout();
            this._logBar.SuspendLayout();
            this._flowLogBar.SuspendLayout();
            this._logGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._logGrid)).BeginInit();
            this.SuspendLayout();

            // _tabs
            this._tabs.Controls.Add(this._tabStock);
            this._tabs.Controls.Add(this._tabLogs);
            this._tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tabs.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._tabs.Location = new System.Drawing.Point(16, 16);
            this._tabs.Name = "_tabs";
            this._tabs.SelectedIndex = 0;
            this._tabs.Size = new System.Drawing.Size(1088, 648);
            this._tabs.TabIndex = 0;

            // _tabStock
            this._tabStock.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._tabStock.Controls.Add(this._stockGridCard);
            this._tabStock.Controls.Add(this._stockBar);
            this._tabStock.Location = new System.Drawing.Point(4, 25);
            this._tabStock.Name = "_tabStock";
            this._tabStock.Padding = new System.Windows.Forms.Padding(8);
            this._tabStock.Size = new System.Drawing.Size(1080, 619);
            this._tabStock.TabIndex = 0;
            this._tabStock.Text = "Tồn kho";

            // _stockBar
            this._stockBar.BackColor = System.Drawing.Color.White;
            this._stockBar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._stockBar.Controls.Add(this._flowStockBar);
            this._stockBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._stockBar.Location = new System.Drawing.Point(8, 8);
            this._stockBar.Name = "_stockBar";
            this._stockBar.Padding = new System.Windows.Forms.Padding(10);
            this._stockBar.Size = new System.Drawing.Size(1064, 60);
            this._stockBar.TabIndex = 0;

            // _flowStockBar
            this._flowStockBar.Controls.Add(this._txtSearch);
            this._flowStockBar.Controls.Add(this._chkLowStockOnly);
            this._flowStockBar.Controls.Add(this._btnAddIngredient);
            this._flowStockBar.Controls.Add(this._btnImport);
            this._flowStockBar.Controls.Add(this._btnExport);
            this._flowStockBar.Controls.Add(this._btnSaveMin);
            this._flowStockBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowStockBar.Location = new System.Drawing.Point(10, 10);
            this._flowStockBar.Name = "_flowStockBar";
            this._flowStockBar.Size = new System.Drawing.Size(1044, 40);
            this._flowStockBar.TabIndex = 0;
            this._flowStockBar.WrapContents = false;

            // _txtSearch
            this._txtSearch.Location = new System.Drawing.Point(3, 3);
            this._txtSearch.Name = "_txtSearch";
            this._txtSearch.PlaceholderText = "Tìm nguyên liệu...";
            this._txtSearch.Size = new System.Drawing.Size(200, 23);
            this._txtSearch.TabIndex = 0;

            // _chkLowStockOnly
            this._chkLowStockOnly.AutoSize = true;
            this._chkLowStockOnly.Location = new System.Drawing.Point(209, 3);
            this._chkLowStockOnly.Name = "_chkLowStockOnly";
            this._chkLowStockOnly.Padding = new System.Windows.Forms.Padding(6, 6, 10, 0);
            this._chkLowStockOnly.Size = new System.Drawing.Size(145, 27);
            this._chkLowStockOnly.TabIndex = 1;
            this._chkLowStockOnly.Text = "Chỉ hiện sắp hết";
            this._chkLowStockOnly.UseVisualStyleBackColor = true;

            // _btnAddIngredient
            this._btnAddIngredient.BackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this._btnAddIngredient.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnAddIngredient.FlatAppearance.BorderSize = 0;
            this._btnAddIngredient.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(90, 62, 43);
            this._btnAddIngredient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAddIngredient.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnAddIngredient.ForeColor = System.Drawing.Color.White;
            this._btnAddIngredient.Location = new System.Drawing.Point(360, 3);
            this._btnAddIngredient.Name = "_btnAddIngredient";
            this._btnAddIngredient.Size = new System.Drawing.Size(150, 32);
            this._btnAddIngredient.TabIndex = 2;
            this._btnAddIngredient.Text = "+ Thêm nguyên liệu";
            this._btnAddIngredient.UseMnemonic = false;
            this._btnAddIngredient.UseVisualStyleBackColor = false;

            // _btnImport
            this._btnImport.BackColor = System.Drawing.Color.White;
            this._btnImport.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnImport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnImport.FlatAppearance.BorderSize = 1;
            this._btnImport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnImport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnImport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnImport.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnImport.Location = new System.Drawing.Point(516, 3);
            this._btnImport.Name = "_btnImport";
            this._btnImport.Size = new System.Drawing.Size(100, 32);
            this._btnImport.TabIndex = 3;
            this._btnImport.Text = "Nhập kho";
            this._btnImport.UseMnemonic = false;
            this._btnImport.UseVisualStyleBackColor = false;

            // _btnExport
            this._btnExport.BackColor = System.Drawing.Color.White;
            this._btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnExport.FlatAppearance.BorderSize = 1;
            this._btnExport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnExport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnExport.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnExport.Location = new System.Drawing.Point(622, 3);
            this._btnExport.Name = "_btnExport";
            this._btnExport.Size = new System.Drawing.Size(100, 32);
            this._btnExport.TabIndex = 4;
            this._btnExport.Text = "Xuất kho";
            this._btnExport.UseMnemonic = false;
            this._btnExport.UseVisualStyleBackColor = false;

            // _btnSaveMin
            this._btnSaveMin.BackColor = System.Drawing.Color.White;
            this._btnSaveMin.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnSaveMin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnSaveMin.FlatAppearance.BorderSize = 1;
            this._btnSaveMin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnSaveMin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSaveMin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnSaveMin.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnSaveMin.Location = new System.Drawing.Point(728, 3);
            this._btnSaveMin.Name = "_btnSaveMin";
            this._btnSaveMin.Size = new System.Drawing.Size(115, 32);
            this._btnSaveMin.TabIndex = 5;
            this._btnSaveMin.Text = "Lưu ngưỡng";
            this._btnSaveMin.UseMnemonic = false;
            this._btnSaveMin.UseVisualStyleBackColor = false;

            // _stockGridCard
            this._stockGridCard.BackColor = System.Drawing.Color.White;
            this._stockGridCard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._stockGridCard.Controls.Add(this._stockGrid);
            this._stockGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._stockGridCard.Location = new System.Drawing.Point(8, 68);
            this._stockGridCard.Name = "_stockGridCard";
            this._stockGridCard.Padding = new System.Windows.Forms.Padding(14);
            this._stockGridCard.Size = new System.Drawing.Size(1064, 543);
            this._stockGridCard.TabIndex = 1;

            // _stockGrid
            stockAltStyle.BackColor = System.Drawing.Color.White;
            stockAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            stockAltStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            stockAltStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            stockAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            stockAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            stockHeaderStyle.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            stockHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            stockHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            stockHeaderStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            stockHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            stockHeaderStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            stockDefaultStyle.BackColor = System.Drawing.Color.White;
            stockDefaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            stockDefaultStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            stockDefaultStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            stockDefaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            stockDefaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            this._stockGrid.AllowUserToAddRows = false;
            this._stockGrid.AllowUserToDeleteRows = false;
            this._stockGrid.AllowUserToResizeRows = false;
            this._stockGrid.AlternatingRowsDefaultCellStyle = stockAltStyle;
            this._stockGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._stockGrid.BackgroundColor = System.Drawing.Color.White;
            this._stockGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._stockGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this._stockGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this._stockGrid.ColumnHeadersDefaultCellStyle = stockHeaderStyle;
            this._stockGrid.ColumnHeadersHeight = 38;
            this._stockGrid.Columns.Add(this._colStockId);
            this._stockGrid.Columns.Add(this._colStockName);
            this._stockGrid.Columns.Add(this._colStockUnit);
            this._stockGrid.Columns.Add(this._colStockQuantity);
            this._stockGrid.Columns.Add(this._colStockMinQuantity);
            this._stockGrid.Columns.Add(this._colStockAvgCost);
            this._stockGrid.Columns.Add(this._colStockStatus);
            this._stockGrid.DefaultCellStyle = stockDefaultStyle;
            this._stockGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._stockGrid.EnableHeadersVisualStyles = false;
            this._stockGrid.GridColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._stockGrid.Location = new System.Drawing.Point(14, 14);
            this._stockGrid.MultiSelect = false;
            this._stockGrid.Name = "_stockGrid";
            this._stockGrid.ReadOnly = false;
            this._stockGrid.RowHeadersVisible = false;
            this._stockGrid.RowTemplate.Height = 36;
            this._stockGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._stockGrid.Size = new System.Drawing.Size(1036, 515);
            this._stockGrid.TabIndex = 0;

            // _colStockId
            this._colStockId.FillWeight = 35F;
            this._colStockId.HeaderText = "ID";
            this._colStockId.Name = "Id";
            this._colStockId.ReadOnly = true;

            // _colStockName
            this._colStockName.HeaderText = "Tên nguyên liệu";
            this._colStockName.Name = "Name";
            this._colStockName.ReadOnly = true;

            // _colStockUnit
            this._colStockUnit.FillWeight = 50F;
            this._colStockUnit.HeaderText = "ĐVT";
            this._colStockUnit.Name = "Unit";
            this._colStockUnit.ReadOnly = true;

            // _colStockQuantity
            this._colStockQuantity.FillWeight = 75F;
            this._colStockQuantity.HeaderText = "Tồn hiện tại";
            this._colStockQuantity.Name = "Quantity";
            this._colStockQuantity.ReadOnly = true;

            // _colStockMinQuantity
            this._colStockMinQuantity.FillWeight = 85F;
            this._colStockMinQuantity.HeaderText = "Ngưỡng cảnh báo (Sửa được)";
            this._colStockMinQuantity.Name = "MinQuantity";
            this._colStockMinQuantity.ReadOnly = false;

            // _colStockAvgCost
            this._colStockAvgCost.FillWeight = 75F;
            this._colStockAvgCost.HeaderText = "Giá vốn BQ";
            this._colStockAvgCost.Name = "AvgCost";
            this._colStockAvgCost.ReadOnly = true;

            // _colStockStatus
            this._colStockStatus.FillWeight = 75F;
            this._colStockStatus.HeaderText = "Trạng thái";
            this._colStockStatus.Name = "Status";
            this._colStockStatus.ReadOnly = true;

            // _tabLogs
            this._tabLogs.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._tabLogs.Controls.Add(this._logGridCard);
            this._tabLogs.Controls.Add(this._logBar);
            this._tabLogs.Location = new System.Drawing.Point(4, 25);
            this._tabLogs.Name = "_tabLogs";
            this._tabLogs.Padding = new System.Windows.Forms.Padding(8);
            this._tabLogs.Size = new System.Drawing.Size(1080, 619);
            this._tabLogs.TabIndex = 1;
            this._tabLogs.Text = "Lịch sử kho";

            // _logBar
            this._logBar.BackColor = System.Drawing.Color.White;
            this._logBar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._logBar.Controls.Add(this._flowLogBar);
            this._logBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._logBar.Location = new System.Drawing.Point(8, 8);
            this._logBar.Name = "_logBar";
            this._logBar.Padding = new System.Windows.Forms.Padding(10);
            this._logBar.Size = new System.Drawing.Size(1064, 60);
            this._logBar.TabIndex = 0;

            // _flowLogBar
            this._flowLogBar.Controls.Add(this._lblLogFrom);
            this._flowLogBar.Controls.Add(this._dtStart);
            this._flowLogBar.Controls.Add(this._lblLogTo);
            this._flowLogBar.Controls.Add(this._dtEnd);
            this._flowLogBar.Controls.Add(this._cboFilterIng);
            this._flowLogBar.Controls.Add(this._cboFilterType);
            this._flowLogBar.Controls.Add(this._btnSearchLogs);
            this._flowLogBar.Controls.Add(this._btnExportLogsCsv);
            this._flowLogBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowLogBar.Location = new System.Drawing.Point(10, 10);
            this._flowLogBar.Name = "_flowLogBar";
            this._flowLogBar.Size = new System.Drawing.Size(1044, 40);
            this._flowLogBar.TabIndex = 0;
            this._flowLogBar.WrapContents = false;

            // _lblLogFrom
            this._lblLogFrom.AutoSize = true;
            this._lblLogFrom.Location = new System.Drawing.Point(3, 0);
            this._lblLogFrom.Name = "_lblLogFrom";
            this._lblLogFrom.Padding = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this._lblLogFrom.Size = new System.Drawing.Size(28, 23);
            this._lblLogFrom.TabIndex = 0;
            this._lblLogFrom.Text = "Từ:";

            // _dtStart
            this._dtStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtStart.Location = new System.Drawing.Point(37, 3);
            this._dtStart.Name = "_dtStart";
            this._dtStart.Size = new System.Drawing.Size(110, 23);
            this._dtStart.TabIndex = 1;

            // _lblLogTo
            this._lblLogTo.AutoSize = true;
            this._lblLogTo.Location = new System.Drawing.Point(153, 0);
            this._lblLogTo.Name = "_lblLogTo";
            this._lblLogTo.Padding = new System.Windows.Forms.Padding(6, 8, 4, 0);
            this._lblLogTo.Size = new System.Drawing.Size(41, 23);
            this._lblLogTo.TabIndex = 2;
            this._lblLogTo.Text = "Đến:";

            // _dtEnd
            this._dtEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtEnd.Location = new System.Drawing.Point(200, 3);
            this._dtEnd.Name = "_dtEnd";
            this._dtEnd.Size = new System.Drawing.Size(110, 23);
            this._dtEnd.TabIndex = 3;

            // _cboFilterIng
            this._cboFilterIng.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboFilterIng.Location = new System.Drawing.Point(316, 3);
            this._cboFilterIng.Name = "_cboFilterIng";
            this._cboFilterIng.Size = new System.Drawing.Size(165, 23);
            this._cboFilterIng.TabIndex = 4;

            // _cboFilterType
            this._cboFilterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboFilterType.Location = new System.Drawing.Point(487, 3);
            this._cboFilterType.Name = "_cboFilterType";
            this._cboFilterType.Size = new System.Drawing.Size(150, 23);
            this._cboFilterType.TabIndex = 5;

            // _btnSearchLogs
            this._btnSearchLogs.BackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this._btnSearchLogs.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnSearchLogs.FlatAppearance.BorderSize = 0;
            this._btnSearchLogs.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(90, 62, 43);
            this._btnSearchLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSearchLogs.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnSearchLogs.ForeColor = System.Drawing.Color.White;
            this._btnSearchLogs.Location = new System.Drawing.Point(643, 3);
            this._btnSearchLogs.Name = "_btnSearchLogs";
            this._btnSearchLogs.Size = new System.Drawing.Size(105, 32);
            this._btnSearchLogs.TabIndex = 6;
            this._btnSearchLogs.Text = "Lọc lịch sử";
            this._btnSearchLogs.UseMnemonic = false;
            this._btnSearchLogs.UseVisualStyleBackColor = false;

            // _btnExportLogsCsv
            this._btnExportLogsCsv.BackColor = System.Drawing.Color.White;
            this._btnExportLogsCsv.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnExportLogsCsv.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnExportLogsCsv.FlatAppearance.BorderSize = 1;
            this._btnExportLogsCsv.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnExportLogsCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnExportLogsCsv.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnExportLogsCsv.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnExportLogsCsv.Location = new System.Drawing.Point(754, 3);
            this._btnExportLogsCsv.Name = "_btnExportLogsCsv";
            this._btnExportLogsCsv.Size = new System.Drawing.Size(100, 32);
            this._btnExportLogsCsv.TabIndex = 7;
            this._btnExportLogsCsv.Text = "Xuất CSV";
            this._btnExportLogsCsv.UseMnemonic = false;
            this._btnExportLogsCsv.UseVisualStyleBackColor = false;

            // _logGridCard
            this._logGridCard.BackColor = System.Drawing.Color.White;
            this._logGridCard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._logGridCard.Controls.Add(this._logGrid);
            this._logGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._logGridCard.Location = new System.Drawing.Point(8, 68);
            this._logGridCard.Name = "_logGridCard";
            this._logGridCard.Padding = new System.Windows.Forms.Padding(14);
            this._logGridCard.Size = new System.Drawing.Size(1064, 543);
            this._logGridCard.TabIndex = 1;

            // _logGrid
            logAltStyle.BackColor = System.Drawing.Color.White;
            logAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            logAltStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            logAltStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            logAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            logAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            logHeaderStyle.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            logHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            logHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            logHeaderStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            logHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            logHeaderStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            logDefaultStyle.BackColor = System.Drawing.Color.White;
            logDefaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            logDefaultStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            logDefaultStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            logDefaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            logDefaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            this._logGrid.AllowUserToAddRows = false;
            this._logGrid.AllowUserToDeleteRows = false;
            this._logGrid.AllowUserToResizeRows = false;
            this._logGrid.AlternatingRowsDefaultCellStyle = logAltStyle;
            this._logGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._logGrid.BackgroundColor = System.Drawing.Color.White;
            this._logGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._logGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this._logGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this._logGrid.ColumnHeadersDefaultCellStyle = logHeaderStyle;
            this._logGrid.ColumnHeadersHeight = 38;
            this._logGrid.Columns.Add(this._colLogCreatedAt);
            this._logGrid.Columns.Add(this._colLogIngredient);
            this._logGrid.Columns.Add(this._colLogType);
            this._logGrid.Columns.Add(this._colLogQty);
            this._logGrid.Columns.Add(this._colLogTotalCost);
            this._logGrid.Columns.Add(this._colLogUser);
            this._logGrid.Columns.Add(this._colLogNote);
            this._logGrid.DefaultCellStyle = logDefaultStyle;
            this._logGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._logGrid.EnableHeadersVisualStyles = false;
            this._logGrid.GridColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._logGrid.Location = new System.Drawing.Point(14, 14);
            this._logGrid.MultiSelect = false;
            this._logGrid.Name = "_logGrid";
            this._logGrid.ReadOnly = true;
            this._logGrid.RowHeadersVisible = false;
            this._logGrid.RowTemplate.Height = 36;
            this._logGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._logGrid.Size = new System.Drawing.Size(1036, 515);
            this._logGrid.TabIndex = 0;

            // _colLogCreatedAt
            this._colLogCreatedAt.HeaderText = "Thời gian";
            this._colLogCreatedAt.Name = "CreatedAt";
            this._colLogCreatedAt.ReadOnly = true;

            // _colLogIngredient
            this._colLogIngredient.HeaderText = "Nguyên liệu";
            this._colLogIngredient.Name = "Ingredient";
            this._colLogIngredient.ReadOnly = true;

            // _colLogType
            this._colLogType.HeaderText = "Loại giao dịch";
            this._colLogType.Name = "Type";
            this._colLogType.ReadOnly = true;

            // _colLogQty
            this._colLogQty.HeaderText = "Số lượng";
            this._colLogQty.Name = "Qty";
            this._colLogQty.ReadOnly = true;

            // _colLogTotalCost
            this._colLogTotalCost.HeaderText = "Chi phí / Giá trị";
            this._colLogTotalCost.Name = "TotalCost";
            this._colLogTotalCost.ReadOnly = true;

            // _colLogUser
            this._colLogUser.HeaderText = "Người thực hiện";
            this._colLogUser.Name = "User";
            this._colLogUser.ReadOnly = true;

            // _colLogNote
            this._colLogNote.HeaderText = "Ghi chú";
            this._colLogNote.Name = "Note";
            this._colLogNote.ReadOnly = true;

            // WarehouseControl
            this.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this.Controls.Add(this._tabs);
            this.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Name = "WarehouseControl";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1120, 680);

            this._tabs.ResumeLayout(false);
            this._tabStock.ResumeLayout(false);
            this._stockBar.ResumeLayout(false);
            this._flowStockBar.ResumeLayout(false);
            this._flowStockBar.PerformLayout();
            this._stockGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._stockGrid)).EndInit();
            this._tabLogs.ResumeLayout(false);
            this._logBar.ResumeLayout(false);
            this._flowLogBar.ResumeLayout(false);
            this._flowLogBar.PerformLayout();
            this._logGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._logGrid)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl _tabs;
        private System.Windows.Forms.TabPage _tabStock;
        private System.Windows.Forms.Panel _stockBar;
        private System.Windows.Forms.FlowLayoutPanel _flowStockBar;
        private System.Windows.Forms.TextBox _txtSearch;
        private System.Windows.Forms.CheckBox _chkLowStockOnly;
        private System.Windows.Forms.Button _btnAddIngredient;
        private System.Windows.Forms.Button _btnImport;
        private System.Windows.Forms.Button _btnExport;
        private System.Windows.Forms.Button _btnSaveMin;
        private System.Windows.Forms.Panel _stockGridCard;
        private System.Windows.Forms.DataGridView _stockGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colStockId;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colStockName;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colStockUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colStockQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colStockMinQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colStockAvgCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colStockStatus;
        private System.Windows.Forms.TabPage _tabLogs;
        private System.Windows.Forms.Panel _logBar;
        private System.Windows.Forms.FlowLayoutPanel _flowLogBar;
        private System.Windows.Forms.Label _lblLogFrom;
        private System.Windows.Forms.DateTimePicker _dtStart;
        private System.Windows.Forms.Label _lblLogTo;
        private System.Windows.Forms.DateTimePicker _dtEnd;
        private System.Windows.Forms.ComboBox _cboFilterIng;
        private System.Windows.Forms.ComboBox _cboFilterType;
        private System.Windows.Forms.Button _btnSearchLogs;
        private System.Windows.Forms.Button _btnExportLogsCsv;
        private System.Windows.Forms.Panel _logGridCard;
        private System.Windows.Forms.DataGridView _logGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colLogCreatedAt;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colLogIngredient;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colLogType;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colLogQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colLogTotalCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colLogUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colLogNote;
    }
}

#nullable restore
