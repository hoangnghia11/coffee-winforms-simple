#nullable disable

namespace CoffeeShop.WinForms.Controls
{
    partial class DashboardControl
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
            System.Windows.Forms.DataGridViewCellStyle recentHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle recentDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle recentAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle stockHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle stockDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle stockAltStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this._root = new System.Windows.Forms.TableLayoutPanel();
            this._kpiPanel = new System.Windows.Forms.TableLayoutPanel();
            this._cardRevenue = new System.Windows.Forms.Panel();
            this._lblRevenueVal = new System.Windows.Forms.Label();
            this._lblRevenueTitle = new System.Windows.Forms.Label();
            this._cardOrders = new System.Windows.Forms.Panel();
            this._lblOrdersVal = new System.Windows.Forms.Label();
            this._lblOrdersTitle = new System.Windows.Forms.Label();
            this._cardLowStock = new System.Windows.Forms.Panel();
            this._lblLowStockVal = new System.Windows.Forms.Label();
            this._lblLowStockTitle = new System.Windows.Forms.Label();
            this._cardShift = new System.Windows.Forms.Panel();
            this._lblShiftVal = new System.Windows.Forms.Label();
            this._lblShiftTitle = new System.Windows.Forms.Label();
            this._actionBar = new System.Windows.Forms.FlowLayoutPanel();
            this._btnOpenPos = new System.Windows.Forms.Button();
            this._btnReports = new System.Windows.Forms.Button();
            this._btnWarehouse = new System.Windows.Forms.Button();
            this._btnWithdrawCash = new System.Windows.Forms.Button();
            this._btnQrSettings = new System.Windows.Forms.Button();
            this._btnRefresh = new System.Windows.Forms.Button();
            this._bottomSplit = new System.Windows.Forms.TableLayoutPanel();
            this._recentCard = new System.Windows.Forms.Panel();
            this._gridRecentOrders = new System.Windows.Forms.DataGridView();
            this._colRecentOrderCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colRecentTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colRecentStaff = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colRecentAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colRecentStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._lblRecent = new System.Windows.Forms.Label();
            this._stockCard = new System.Windows.Forms.Panel();
            this._gridLowStock = new System.Windows.Forms.DataGridView();
            this._colStockName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colStockQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colStockMin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._lblStock = new System.Windows.Forms.Label();

            this._root.SuspendLayout();
            this._kpiPanel.SuspendLayout();
            this._cardRevenue.SuspendLayout();
            this._cardOrders.SuspendLayout();
            this._cardLowStock.SuspendLayout();
            this._cardShift.SuspendLayout();
            this._actionBar.SuspendLayout();
            this._bottomSplit.SuspendLayout();
            this._recentCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridRecentOrders)).BeginInit();
            this._stockCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridLowStock)).BeginInit();
            this.SuspendLayout();

            // _root
            this._root.ColumnCount = 1;
            this._root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._root.Controls.Add(this._kpiPanel, 0, 0);
            this._root.Controls.Add(this._actionBar, 0, 1);
            this._root.Controls.Add(this._bottomSplit, 0, 2);
            this._root.Dock = System.Windows.Forms.DockStyle.Fill;
            this._root.Location = new System.Drawing.Point(16, 16);
            this._root.Name = "_root";
            this._root.RowCount = 3;
            this._root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this._root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this._root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._root.Size = new System.Drawing.Size(1088, 648);
            this._root.TabIndex = 0;

            // _kpiPanel
            this._kpiPanel.ColumnCount = 4;
            this._kpiPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._kpiPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._kpiPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._kpiPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._kpiPanel.Controls.Add(this._cardRevenue, 0, 0);
            this._kpiPanel.Controls.Add(this._cardOrders, 1, 0);
            this._kpiPanel.Controls.Add(this._cardLowStock, 2, 0);
            this._kpiPanel.Controls.Add(this._cardShift, 3, 0);
            this._kpiPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiPanel.Location = new System.Drawing.Point(3, 3);
            this._kpiPanel.Name = "_kpiPanel";
            this._kpiPanel.RowCount = 1;
            this._kpiPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._kpiPanel.Size = new System.Drawing.Size(1082, 104);
            this._kpiPanel.TabIndex = 0;

            // _cardRevenue
            this._cardRevenue.BackColor = System.Drawing.Color.White;
            this._cardRevenue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._cardRevenue.Controls.Add(this._lblRevenueVal);
            this._cardRevenue.Controls.Add(this._lblRevenueTitle);
            this._cardRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardRevenue.Location = new System.Drawing.Point(6, 6);
            this._cardRevenue.Margin = new System.Windows.Forms.Padding(6);
            this._cardRevenue.Name = "_cardRevenue";
            this._cardRevenue.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this._cardRevenue.Size = new System.Drawing.Size(258, 92);
            this._cardRevenue.TabIndex = 0;

            // _lblRevenueVal
            this._lblRevenueVal.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblRevenueVal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this._lblRevenueVal.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._lblRevenueVal.Location = new System.Drawing.Point(16, 32);
            this._lblRevenueVal.Name = "_lblRevenueVal";
            this._lblRevenueVal.Size = new System.Drawing.Size(226, 48);
            this._lblRevenueVal.TabIndex = 1;
            this._lblRevenueVal.Text = "0 đ";
            this._lblRevenueVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblRevenueVal.UseMnemonic = false;

            // _lblRevenueTitle
            this._lblRevenueTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this._lblRevenueTitle.ForeColor = System.Drawing.Color.FromArgb(122, 106, 99);
            this._lblRevenueTitle.Location = new System.Drawing.Point(16, 12);
            this._lblRevenueTitle.Name = "_lblRevenueTitle";
            this._lblRevenueTitle.Size = new System.Drawing.Size(226, 20);
            this._lblRevenueTitle.TabIndex = 0;
            this._lblRevenueTitle.Text = "Doanh thu hôm nay";
            this._lblRevenueTitle.UseMnemonic = false;

            // _cardOrders
            this._cardOrders.BackColor = System.Drawing.Color.White;
            this._cardOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._cardOrders.Controls.Add(this._lblOrdersVal);
            this._cardOrders.Controls.Add(this._lblOrdersTitle);
            this._cardOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardOrders.Location = new System.Drawing.Point(276, 6);
            this._cardOrders.Margin = new System.Windows.Forms.Padding(6);
            this._cardOrders.Name = "_cardOrders";
            this._cardOrders.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this._cardOrders.Size = new System.Drawing.Size(258, 92);
            this._cardOrders.TabIndex = 1;

            // _lblOrdersVal
            this._lblOrdersVal.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblOrdersVal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this._lblOrdersVal.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._lblOrdersVal.Location = new System.Drawing.Point(16, 32);
            this._lblOrdersVal.Name = "_lblOrdersVal";
            this._lblOrdersVal.Size = new System.Drawing.Size(226, 48);
            this._lblOrdersVal.TabIndex = 1;
            this._lblOrdersVal.Text = "0";
            this._lblOrdersVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblOrdersVal.UseMnemonic = false;

            // _lblOrdersTitle
            this._lblOrdersTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this._lblOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(122, 106, 99);
            this._lblOrdersTitle.Location = new System.Drawing.Point(16, 12);
            this._lblOrdersTitle.Name = "_lblOrdersTitle";
            this._lblOrdersTitle.Size = new System.Drawing.Size(226, 20);
            this._lblOrdersTitle.TabIndex = 0;
            this._lblOrdersTitle.Text = "Đơn đã thanh toán";
            this._lblOrdersTitle.UseMnemonic = false;

            // _cardLowStock
            this._cardLowStock.BackColor = System.Drawing.Color.White;
            this._cardLowStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._cardLowStock.Controls.Add(this._lblLowStockVal);
            this._cardLowStock.Controls.Add(this._lblLowStockTitle);
            this._cardLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardLowStock.Location = new System.Drawing.Point(546, 6);
            this._cardLowStock.Margin = new System.Windows.Forms.Padding(6);
            this._cardLowStock.Name = "_cardLowStock";
            this._cardLowStock.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this._cardLowStock.Size = new System.Drawing.Size(258, 92);
            this._cardLowStock.TabIndex = 2;

            // _lblLowStockVal
            this._lblLowStockVal.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblLowStockVal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this._lblLowStockVal.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._lblLowStockVal.Location = new System.Drawing.Point(16, 32);
            this._lblLowStockVal.Name = "_lblLowStockVal";
            this._lblLowStockVal.Size = new System.Drawing.Size(226, 48);
            this._lblLowStockVal.TabIndex = 1;
            this._lblLowStockVal.Text = "0";
            this._lblLowStockVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblLowStockVal.UseMnemonic = false;

            // _lblLowStockTitle
            this._lblLowStockTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblLowStockTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this._lblLowStockTitle.ForeColor = System.Drawing.Color.FromArgb(122, 106, 99);
            this._lblLowStockTitle.Location = new System.Drawing.Point(16, 12);
            this._lblLowStockTitle.Name = "_lblLowStockTitle";
            this._lblLowStockTitle.Size = new System.Drawing.Size(226, 20);
            this._lblLowStockTitle.TabIndex = 0;
            this._lblLowStockTitle.Text = "Nguyên liệu sắp hết";
            this._lblLowStockTitle.UseMnemonic = false;

            // _cardShift
            this._cardShift.BackColor = System.Drawing.Color.White;
            this._cardShift.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._cardShift.Controls.Add(this._lblShiftVal);
            this._cardShift.Controls.Add(this._lblShiftTitle);
            this._cardShift.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardShift.Location = new System.Drawing.Point(816, 6);
            this._cardShift.Margin = new System.Windows.Forms.Padding(6);
            this._cardShift.Name = "_cardShift";
            this._cardShift.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this._cardShift.Size = new System.Drawing.Size(260, 92);
            this._cardShift.TabIndex = 3;

            // _lblShiftVal
            this._lblShiftVal.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblShiftVal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this._lblShiftVal.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._lblShiftVal.Location = new System.Drawing.Point(16, 32);
            this._lblShiftVal.Name = "_lblShiftVal";
            this._lblShiftVal.Size = new System.Drawing.Size(228, 48);
            this._lblShiftVal.TabIndex = 1;
            this._lblShiftVal.Text = "Chưa vào ca";
            this._lblShiftVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblShiftVal.UseMnemonic = false;

            // _lblShiftTitle
            this._lblShiftTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblShiftTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this._lblShiftTitle.ForeColor = System.Drawing.Color.FromArgb(122, 106, 99);
            this._lblShiftTitle.Location = new System.Drawing.Point(16, 12);
            this._lblShiftTitle.Name = "_lblShiftTitle";
            this._lblShiftTitle.Size = new System.Drawing.Size(228, 20);
            this._lblShiftTitle.TabIndex = 0;
            this._lblShiftTitle.Text = "Trạng thái ca";
            this._lblShiftTitle.UseMnemonic = false;

            // _actionBar
            this._actionBar.Controls.Add(this._btnOpenPos);
            this._actionBar.Controls.Add(this._btnReports);
            this._actionBar.Controls.Add(this._btnWarehouse);
            this._actionBar.Controls.Add(this._btnWithdrawCash);
            this._actionBar.Controls.Add(this._btnQrSettings);
            this._actionBar.Controls.Add(this._btnRefresh);
            this._actionBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this._actionBar.Location = new System.Drawing.Point(3, 113);
            this._actionBar.Name = "_actionBar";
            this._actionBar.Padding = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this._actionBar.Size = new System.Drawing.Size(1082, 52);
            this._actionBar.TabIndex = 1;

            // _btnOpenPos
            this._btnOpenPos.BackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this._btnOpenPos.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnOpenPos.FlatAppearance.BorderSize = 0;
            this._btnOpenPos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(90, 62, 43);
            this._btnOpenPos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnOpenPos.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnOpenPos.ForeColor = System.Drawing.Color.White;
            this._btnOpenPos.Location = new System.Drawing.Point(7, 11);
            this._btnOpenPos.Name = "_btnOpenPos";
            this._btnOpenPos.Size = new System.Drawing.Size(150, 38);
            this._btnOpenPos.TabIndex = 0;
            this._btnOpenPos.Text = "Mở bán hàng";
            this._btnOpenPos.UseMnemonic = false;
            this._btnOpenPos.UseVisualStyleBackColor = false;

            // _btnReports
            this._btnReports.BackColor = System.Drawing.Color.White;
            this._btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnReports.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnReports.FlatAppearance.BorderSize = 1;
            this._btnReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnReports.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnReports.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnReports.Location = new System.Drawing.Point(163, 11);
            this._btnReports.Name = "_btnReports";
            this._btnReports.Size = new System.Drawing.Size(130, 38);
            this._btnReports.TabIndex = 1;
            this._btnReports.Text = "Xem báo cáo";
            this._btnReports.UseMnemonic = false;
            this._btnReports.UseVisualStyleBackColor = false;

            // _btnWarehouse
            this._btnWarehouse.BackColor = System.Drawing.Color.White;
            this._btnWarehouse.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnWarehouse.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnWarehouse.FlatAppearance.BorderSize = 1;
            this._btnWarehouse.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnWarehouse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnWarehouse.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnWarehouse.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnWarehouse.Location = new System.Drawing.Point(299, 11);
            this._btnWarehouse.Name = "_btnWarehouse";
            this._btnWarehouse.Size = new System.Drawing.Size(130, 38);
            this._btnWarehouse.TabIndex = 2;
            this._btnWarehouse.Text = "Kiểm tra kho";
            this._btnWarehouse.UseMnemonic = false;
            this._btnWarehouse.UseVisualStyleBackColor = false;

            // _btnWithdrawCash
            this._btnWithdrawCash.BackColor = System.Drawing.Color.White;
            this._btnWithdrawCash.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnWithdrawCash.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnWithdrawCash.FlatAppearance.BorderSize = 1;
            this._btnWithdrawCash.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnWithdrawCash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnWithdrawCash.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnWithdrawCash.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnWithdrawCash.Location = new System.Drawing.Point(435, 11);
            this._btnWithdrawCash.Name = "_btnWithdrawCash";
            this._btnWithdrawCash.Size = new System.Drawing.Size(125, 38);
            this._btnWithdrawCash.TabIndex = 3;
            this._btnWithdrawCash.Text = "Rút tiền két";
            this._btnWithdrawCash.UseMnemonic = false;
            this._btnWithdrawCash.UseVisualStyleBackColor = false;

            // _btnQrSettings
            this._btnQrSettings.BackColor = System.Drawing.Color.White;
            this._btnQrSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnQrSettings.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnQrSettings.FlatAppearance.BorderSize = 1;
            this._btnQrSettings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnQrSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnQrSettings.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnQrSettings.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnQrSettings.Location = new System.Drawing.Point(566, 11);
            this._btnQrSettings.Name = "_btnQrSettings";
            this._btnQrSettings.Size = new System.Drawing.Size(115, 38);
            this._btnQrSettings.TabIndex = 4;
            this._btnQrSettings.Text = "Cài đặt QR";
            this._btnQrSettings.UseMnemonic = false;
            this._btnQrSettings.UseVisualStyleBackColor = false;

            // _btnRefresh
            this._btnRefresh.BackColor = System.Drawing.Color.White;
            this._btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnRefresh.FlatAppearance.BorderSize = 1;
            this._btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnRefresh.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnRefresh.Location = new System.Drawing.Point(687, 11);
            this._btnRefresh.Name = "_btnRefresh";
            this._btnRefresh.Size = new System.Drawing.Size(100, 38);
            this._btnRefresh.TabIndex = 5;
            this._btnRefresh.Text = "Làm mới";
            this._btnRefresh.UseMnemonic = false;
            this._btnRefresh.UseVisualStyleBackColor = false;

            // _bottomSplit
            this._bottomSplit.ColumnCount = 2;
            this._bottomSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this._bottomSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this._bottomSplit.Controls.Add(this._recentCard, 0, 0);
            this._bottomSplit.Controls.Add(this._stockCard, 1, 0);
            this._bottomSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this._bottomSplit.Location = new System.Drawing.Point(3, 171);
            this._bottomSplit.Name = "_bottomSplit";
            this._bottomSplit.RowCount = 1;
            this._bottomSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._bottomSplit.Size = new System.Drawing.Size(1082, 474);
            this._bottomSplit.TabIndex = 2;

            // _recentCard
            this._recentCard.BackColor = System.Drawing.Color.White;
            this._recentCard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._recentCard.Controls.Add(this._gridRecentOrders);
            this._recentCard.Controls.Add(this._lblRecent);
            this._recentCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._recentCard.Location = new System.Drawing.Point(6, 6);
            this._recentCard.Margin = new System.Windows.Forms.Padding(6);
            this._recentCard.Name = "_recentCard";
            this._recentCard.Padding = new System.Windows.Forms.Padding(14);
            this._recentCard.Size = new System.Drawing.Size(637, 462);
            this._recentCard.TabIndex = 0;

            // _gridRecentOrders
            recentAltStyle.BackColor = System.Drawing.Color.White;
            recentAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            recentAltStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            recentAltStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            recentAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            recentAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            recentHeaderStyle.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            recentHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            recentHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            recentHeaderStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            recentHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            recentHeaderStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            recentDefaultStyle.BackColor = System.Drawing.Color.White;
            recentDefaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            recentDefaultStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            recentDefaultStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            recentDefaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            recentDefaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            this._gridRecentOrders.AllowUserToAddRows = false;
            this._gridRecentOrders.AllowUserToDeleteRows = false;
            this._gridRecentOrders.AllowUserToResizeRows = false;
            this._gridRecentOrders.AlternatingRowsDefaultCellStyle = recentAltStyle;
            this._gridRecentOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._gridRecentOrders.BackgroundColor = System.Drawing.Color.White;
            this._gridRecentOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._gridRecentOrders.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this._gridRecentOrders.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this._gridRecentOrders.ColumnHeadersDefaultCellStyle = recentHeaderStyle;
            this._gridRecentOrders.ColumnHeadersHeight = 38;
            this._gridRecentOrders.Columns.Add(this._colRecentOrderCode);
            this._gridRecentOrders.Columns.Add(this._colRecentTime);
            this._gridRecentOrders.Columns.Add(this._colRecentStaff);
            this._gridRecentOrders.Columns.Add(this._colRecentAmount);
            this._gridRecentOrders.Columns.Add(this._colRecentStatus);
            this._gridRecentOrders.DefaultCellStyle = recentDefaultStyle;
            this._gridRecentOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridRecentOrders.EnableHeadersVisualStyles = false;
            this._gridRecentOrders.GridColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._gridRecentOrders.Location = new System.Drawing.Point(14, 44);
            this._gridRecentOrders.MultiSelect = false;
            this._gridRecentOrders.Name = "_gridRecentOrders";
            this._gridRecentOrders.ReadOnly = true;
            this._gridRecentOrders.RowHeadersVisible = false;
            this._gridRecentOrders.RowTemplate.Height = 36;
            this._gridRecentOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._gridRecentOrders.Size = new System.Drawing.Size(609, 404);
            this._gridRecentOrders.TabIndex = 1;

            // _colRecentOrderCode
            this._colRecentOrderCode.HeaderText = "Mã đơn";
            this._colRecentOrderCode.Name = "OrderCode";
            this._colRecentOrderCode.ReadOnly = true;

            // _colRecentTime
            this._colRecentTime.HeaderText = "Giờ";
            this._colRecentTime.Name = "Time";
            this._colRecentTime.ReadOnly = true;

            // _colRecentStaff
            this._colRecentStaff.HeaderText = "Nhân viên";
            this._colRecentStaff.Name = "Staff";
            this._colRecentStaff.ReadOnly = true;

            // _colRecentAmount
            this._colRecentAmount.HeaderText = "Thực thu";
            this._colRecentAmount.Name = "Amount";
            this._colRecentAmount.ReadOnly = true;

            // _colRecentStatus
            this._colRecentStatus.HeaderText = "Trạng thái";
            this._colRecentStatus.Name = "Status";
            this._colRecentStatus.ReadOnly = true;

            // _lblRecent
            this._lblRecent.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblRecent.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this._lblRecent.Location = new System.Drawing.Point(14, 14);
            this._lblRecent.Name = "_lblRecent";
            this._lblRecent.Size = new System.Drawing.Size(609, 30);
            this._lblRecent.TabIndex = 0;
            this._lblRecent.Text = "Đơn hàng gần đây";

            // _stockCard
            this._stockCard.BackColor = System.Drawing.Color.White;
            this._stockCard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._stockCard.Controls.Add(this._gridLowStock);
            this._stockCard.Controls.Add(this._lblStock);
            this._stockCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._stockCard.Location = new System.Drawing.Point(655, 6);
            this._stockCard.Margin = new System.Windows.Forms.Padding(6);
            this._stockCard.Name = "_stockCard";
            this._stockCard.Padding = new System.Windows.Forms.Padding(14);
            this._stockCard.Size = new System.Drawing.Size(421, 462);
            this._stockCard.TabIndex = 1;

            // _gridLowStock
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

            this._gridLowStock.AllowUserToAddRows = false;
            this._gridLowStock.AllowUserToDeleteRows = false;
            this._gridLowStock.AllowUserToResizeRows = false;
            this._gridLowStock.AlternatingRowsDefaultCellStyle = stockAltStyle;
            this._gridLowStock.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._gridLowStock.BackgroundColor = System.Drawing.Color.White;
            this._gridLowStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._gridLowStock.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this._gridLowStock.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this._gridLowStock.ColumnHeadersDefaultCellStyle = stockHeaderStyle;
            this._gridLowStock.ColumnHeadersHeight = 38;
            this._gridLowStock.Columns.Add(this._colStockName);
            this._gridLowStock.Columns.Add(this._colStockQty);
            this._gridLowStock.Columns.Add(this._colStockMin);
            this._gridLowStock.DefaultCellStyle = stockDefaultStyle;
            this._gridLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridLowStock.EnableHeadersVisualStyles = false;
            this._gridLowStock.GridColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._gridLowStock.Location = new System.Drawing.Point(14, 44);
            this._gridLowStock.MultiSelect = false;
            this._gridLowStock.Name = "_gridLowStock";
            this._gridLowStock.ReadOnly = true;
            this._gridLowStock.RowHeadersVisible = false;
            this._gridLowStock.RowTemplate.Height = 36;
            this._gridLowStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._gridLowStock.Size = new System.Drawing.Size(393, 404);
            this._gridLowStock.TabIndex = 1;

            // _colStockName
            this._colStockName.HeaderText = "Nguyên liệu";
            this._colStockName.Name = "Name";
            this._colStockName.ReadOnly = true;

            // _colStockQty
            this._colStockQty.HeaderText = "Tồn hiện tại";
            this._colStockQty.Name = "Qty";
            this._colStockQty.ReadOnly = true;

            // _colStockMin
            this._colStockMin.HeaderText = "Ngưỡng";
            this._colStockMin.Name = "Min";
            this._colStockMin.ReadOnly = true;

            // _lblStock
            this._lblStock.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblStock.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this._lblStock.ForeColor = System.Drawing.Color.FromArgb(239, 108, 0);
            this._lblStock.Location = new System.Drawing.Point(14, 14);
            this._lblStock.Name = "_lblStock";
            this._lblStock.Size = new System.Drawing.Size(393, 30);
            this._lblStock.TabIndex = 0;
            this._lblStock.Text = "Cảnh báo kho sắp hết";

            // DashboardControl
            this.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this.Controls.Add(this._root);
            this.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Name = "DashboardControl";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1120, 680);

            this._root.ResumeLayout(false);
            this._kpiPanel.ResumeLayout(false);
            this._cardRevenue.ResumeLayout(false);
            this._cardOrders.ResumeLayout(false);
            this._cardLowStock.ResumeLayout(false);
            this._cardShift.ResumeLayout(false);
            this._actionBar.ResumeLayout(false);
            this._bottomSplit.ResumeLayout(false);
            this._recentCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._gridRecentOrders)).EndInit();
            this._stockCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._gridLowStock)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _root;
        private System.Windows.Forms.TableLayoutPanel _kpiPanel;
        private System.Windows.Forms.Panel _cardRevenue;
        private System.Windows.Forms.Label _lblRevenueVal;
        private System.Windows.Forms.Label _lblRevenueTitle;
        private System.Windows.Forms.Panel _cardOrders;
        private System.Windows.Forms.Label _lblOrdersVal;
        private System.Windows.Forms.Label _lblOrdersTitle;
        private System.Windows.Forms.Panel _cardLowStock;
        private System.Windows.Forms.Label _lblLowStockVal;
        private System.Windows.Forms.Label _lblLowStockTitle;
        private System.Windows.Forms.Panel _cardShift;
        private System.Windows.Forms.Label _lblShiftVal;
        private System.Windows.Forms.Label _lblShiftTitle;
        private System.Windows.Forms.FlowLayoutPanel _actionBar;
        private System.Windows.Forms.Button _btnOpenPos;
        private System.Windows.Forms.Button _btnReports;
        private System.Windows.Forms.Button _btnWarehouse;
        private System.Windows.Forms.Button _btnWithdrawCash;
        private System.Windows.Forms.Button _btnQrSettings;
        private System.Windows.Forms.Button _btnRefresh;
        private System.Windows.Forms.TableLayoutPanel _bottomSplit;
        private System.Windows.Forms.Panel _recentCard;
        private System.Windows.Forms.DataGridView _gridRecentOrders;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colRecentOrderCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colRecentTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colRecentStaff;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colRecentAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colRecentStatus;
        private System.Windows.Forms.Label _lblRecent;
        private System.Windows.Forms.Panel _stockCard;
        private System.Windows.Forms.DataGridView _gridLowStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colStockName;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colStockQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colStockMin;
        private System.Windows.Forms.Label _lblStock;
    }
}

#nullable restore
