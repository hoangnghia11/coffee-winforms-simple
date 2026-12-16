#nullable disable

namespace CoffeeShop.WinForms.Controls
{
    partial class ReportsControl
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
            System.Windows.Forms.DataGridViewCellStyle orderProfitHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle orderProfitDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle orderProfitAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle topProdHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle topProdDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle topProdAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cashFlowHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cashFlowDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cashFlowAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle withdrawalHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle withdrawalDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle withdrawalAltStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this._tabs = new System.Windows.Forms.TabControl();
            this._tabFinancial = new System.Windows.Forms.TabPage();
            this._finRoot = new System.Windows.Forms.TableLayoutPanel();
            this._finBar = new System.Windows.Forms.Panel();
            this._flowFinBar = new System.Windows.Forms.FlowLayoutPanel();
            this._lblRepFrom = new System.Windows.Forms.Label();
            this._dtRepStart = new System.Windows.Forms.DateTimePicker();
            this._lblRepTo = new System.Windows.Forms.Label();
            this._dtRepEnd = new System.Windows.Forms.DateTimePicker();
            this._btnFinFilter = new System.Windows.Forms.Button();
            this._btnFinExport = new System.Windows.Forms.Button();
            this._finKpis = new System.Windows.Forms.TableLayoutPanel();
            this._cardRev = new System.Windows.Forms.Panel();
            this._lblRev = new System.Windows.Forms.Label();
            this._lblRevTitle = new System.Windows.Forms.Label();
            this._cardCogs = new System.Windows.Forms.Panel();
            this._lblCogs = new System.Windows.Forms.Label();
            this._lblCogsTitle = new System.Windows.Forms.Label();
            this._cardProfit = new System.Windows.Forms.Panel();
            this._lblProfit = new System.Windows.Forms.Label();
            this._lblProfitTitle = new System.Windows.Forms.Label();
            this._cardMargin = new System.Windows.Forms.Panel();
            this._lblMargin = new System.Windows.Forms.Label();
            this._lblMarginTitle = new System.Windows.Forms.Label();
            this._finSplit = new System.Windows.Forms.TableLayoutPanel();
            this._leftCard = new System.Windows.Forms.Panel();
            this._orderProfitGrid = new System.Windows.Forms.DataGridView();
            this._colOpOrderCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colOpDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colOpStaff = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colOpRev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colOpCogs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colOpProfit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._lblOrderProfitTitle = new System.Windows.Forms.Label();
            this._rightCard = new System.Windows.Forms.Panel();
            this._topProductGrid = new System.Windows.Forms.DataGridView();
            this._colTpProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colTpQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colTpRev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colTpProfit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._lblTopProductTitle = new System.Windows.Forms.Label();
            this._tabCashFlow = new System.Windows.Forms.TabPage();
            this._cfBar = new System.Windows.Forms.Panel();
            this._flowCfBar = new System.Windows.Forms.FlowLayoutPanel();
            this._lblCfFrom = new System.Windows.Forms.Label();
            this._dtCfStart = new System.Windows.Forms.DateTimePicker();
            this._lblCfTo = new System.Windows.Forms.Label();
            this._dtCfEnd = new System.Windows.Forms.DateTimePicker();
            this._chkDiffOnly = new System.Windows.Forms.CheckBox();
            this._btnCfFilter = new System.Windows.Forms.Button();
            this._btnCfExport = new System.Windows.Forms.Button();
            this._btnWithdraw = new System.Windows.Forms.Button();
            this._cfSplitLayout = new System.Windows.Forms.TableLayoutPanel();
            this._cfGridCard = new System.Windows.Forms.Panel();
            this._cashFlowGrid = new System.Windows.Forms.DataGridView();
            this._colCfSessionId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colCfRegister = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colCfStaff = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colCfStart = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colCfEnd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colCfStartCash = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colCfHandoverDiff = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colCfCashSales = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colCfTransferSales = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colCfCashWithdrawn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colCfExpected = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colCfEndCash = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colCfVariance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colCfNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._auditCard = new System.Windows.Forms.Panel();
            this._withdrawalGrid = new System.Windows.Forms.DataGridView();
            this._colWdCreatedAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colWdAdmin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colWdRegister = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colWdSessionRef = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colWdAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colWdReason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._lblAuditHeader = new System.Windows.Forms.Label();

            this._tabs.SuspendLayout();
            this._tabFinancial.SuspendLayout();
            this._finRoot.SuspendLayout();
            this._finBar.SuspendLayout();
            this._flowFinBar.SuspendLayout();
            this._finKpis.SuspendLayout();
            this._cardRev.SuspendLayout();
            this._cardCogs.SuspendLayout();
            this._cardProfit.SuspendLayout();
            this._cardMargin.SuspendLayout();
            this._finSplit.SuspendLayout();
            this._leftCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._orderProfitGrid)).BeginInit();
            this._rightCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._topProductGrid)).BeginInit();
            this._tabCashFlow.SuspendLayout();
            this._cfBar.SuspendLayout();
            this._flowCfBar.SuspendLayout();
            this._cfSplitLayout.SuspendLayout();
            this._cfGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._cashFlowGrid)).BeginInit();
            this._auditCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._withdrawalGrid)).BeginInit();
            this.SuspendLayout();

            // _tabs
            this._tabs.Controls.Add(this._tabFinancial);
            this._tabs.Controls.Add(this._tabCashFlow);
            this._tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tabs.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._tabs.Location = new System.Drawing.Point(16, 16);
            this._tabs.Name = "_tabs";
            this._tabs.SelectedIndex = 0;
            this._tabs.Size = new System.Drawing.Size(1088, 648);
            this._tabs.TabIndex = 0;

            // _tabFinancial
            this._tabFinancial.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._tabFinancial.Controls.Add(this._finRoot);
            this._tabFinancial.Location = new System.Drawing.Point(4, 25);
            this._tabFinancial.Name = "_tabFinancial";
            this._tabFinancial.Padding = new System.Windows.Forms.Padding(8);
            this._tabFinancial.Size = new System.Drawing.Size(1080, 619);
            this._tabFinancial.TabIndex = 0;
            this._tabFinancial.Text = "Doanh thu";

            // _finRoot
            this._finRoot.ColumnCount = 1;
            this._finRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._finRoot.Controls.Add(this._finBar, 0, 0);
            this._finRoot.Controls.Add(this._finKpis, 0, 1);
            this._finRoot.Controls.Add(this._finSplit, 0, 2);
            this._finRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this._finRoot.Location = new System.Drawing.Point(8, 8);
            this._finRoot.Name = "_finRoot";
            this._finRoot.RowCount = 3;
            this._finRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this._finRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 106F));
            this._finRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._finRoot.Size = new System.Drawing.Size(1064, 603);
            this._finRoot.TabIndex = 0;

            // _finBar
            this._finBar.BackColor = System.Drawing.Color.White;
            this._finBar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._finBar.Controls.Add(this._flowFinBar);
            this._finBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this._finBar.Location = new System.Drawing.Point(3, 3);
            this._finBar.Name = "_finBar";
            this._finBar.Padding = new System.Windows.Forms.Padding(10);
            this._finBar.Size = new System.Drawing.Size(1058, 52);
            this._finBar.TabIndex = 0;

            // _flowFinBar
            this._flowFinBar.Controls.Add(this._lblRepFrom);
            this._flowFinBar.Controls.Add(this._dtRepStart);
            this._flowFinBar.Controls.Add(this._lblRepTo);
            this._flowFinBar.Controls.Add(this._dtRepEnd);
            this._flowFinBar.Controls.Add(this._btnFinFilter);
            this._flowFinBar.Controls.Add(this._btnFinExport);
            this._flowFinBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowFinBar.Location = new System.Drawing.Point(10, 10);
            this._flowFinBar.Name = "_flowFinBar";
            this._flowFinBar.Size = new System.Drawing.Size(1038, 32);
            this._flowFinBar.TabIndex = 0;
            this._flowFinBar.WrapContents = false;

            // _lblRepFrom
            this._lblRepFrom.AutoSize = true;
            this._lblRepFrom.Location = new System.Drawing.Point(3, 0);
            this._lblRepFrom.Name = "_lblRepFrom";
            this._lblRepFrom.Padding = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this._lblRepFrom.Size = new System.Drawing.Size(60, 23);
            this._lblRepFrom.TabIndex = 0;
            this._lblRepFrom.Text = "Từ ngày:";

            // _dtRepStart
            this._dtRepStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtRepStart.Location = new System.Drawing.Point(69, 3);
            this._dtRepStart.Name = "_dtRepStart";
            this._dtRepStart.Size = new System.Drawing.Size(115, 23);
            this._dtRepStart.TabIndex = 1;

            // _lblRepTo
            this._lblRepTo.AutoSize = true;
            this._lblRepTo.Location = new System.Drawing.Point(190, 0);
            this._lblRepTo.Name = "_lblRepTo";
            this._lblRepTo.Padding = new System.Windows.Forms.Padding(8, 8, 4, 0);
            this._lblRepTo.Size = new System.Drawing.Size(75, 23);
            this._lblRepTo.TabIndex = 2;
            this._lblRepTo.Text = "Đến ngày:";

            // _dtRepEnd
            this._dtRepEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtRepEnd.Location = new System.Drawing.Point(271, 3);
            this._dtRepEnd.Name = "_dtRepEnd";
            this._dtRepEnd.Size = new System.Drawing.Size(115, 23);
            this._dtRepEnd.TabIndex = 3;

            // _btnFinFilter
            this._btnFinFilter.BackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this._btnFinFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnFinFilter.FlatAppearance.BorderSize = 0;
            this._btnFinFilter.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(90, 62, 43);
            this._btnFinFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnFinFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnFinFilter.ForeColor = System.Drawing.Color.White;
            this._btnFinFilter.Location = new System.Drawing.Point(392, 3);
            this._btnFinFilter.Name = "_btnFinFilter";
            this._btnFinFilter.Size = new System.Drawing.Size(120, 32);
            this._btnFinFilter.TabIndex = 4;
            this._btnFinFilter.Text = "Xem báo cáo";
            this._btnFinFilter.UseMnemonic = false;
            this._btnFinFilter.UseVisualStyleBackColor = false;

            // _btnFinExport
            this._btnFinExport.BackColor = System.Drawing.Color.White;
            this._btnFinExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnFinExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnFinExport.FlatAppearance.BorderSize = 1;
            this._btnFinExport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnFinExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnFinExport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnFinExport.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnFinExport.Location = new System.Drawing.Point(518, 3);
            this._btnFinExport.Name = "_btnFinExport";
            this._btnFinExport.Size = new System.Drawing.Size(100, 32);
            this._btnFinExport.TabIndex = 5;
            this._btnFinExport.Text = "Xuất CSV";
            this._btnFinExport.UseMnemonic = false;
            this._btnFinExport.UseVisualStyleBackColor = false;

            // _finKpis
            this._finKpis.ColumnCount = 4;
            this._finKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._finKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._finKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._finKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._finKpis.Controls.Add(this._cardRev, 0, 0);
            this._finKpis.Controls.Add(this._cardCogs, 1, 0);
            this._finKpis.Controls.Add(this._cardProfit, 2, 0);
            this._finKpis.Controls.Add(this._cardMargin, 3, 0);
            this._finKpis.Dock = System.Windows.Forms.DockStyle.Fill;
            this._finKpis.Location = new System.Drawing.Point(3, 61);
            this._finKpis.Name = "_finKpis";
            this._finKpis.RowCount = 1;
            this._finKpis.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._finKpis.Size = new System.Drawing.Size(1058, 100);
            this._finKpis.TabIndex = 1;

            // _cardRev
            this._cardRev.BackColor = System.Drawing.Color.White;
            this._cardRev.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._cardRev.Controls.Add(this._lblRev);
            this._cardRev.Controls.Add(this._lblRevTitle);
            this._cardRev.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardRev.Location = new System.Drawing.Point(6, 6);
            this._cardRev.Margin = new System.Windows.Forms.Padding(6);
            this._cardRev.Name = "_cardRev";
            this._cardRev.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this._cardRev.Size = new System.Drawing.Size(252, 88);
            this._cardRev.TabIndex = 0;

            // _lblRev
            this._lblRev.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblRev.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this._lblRev.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._lblRev.Location = new System.Drawing.Point(16, 32);
            this._lblRev.Name = "_lblRev";
            this._lblRev.Size = new System.Drawing.Size(220, 44);
            this._lblRev.TabIndex = 1;
            this._lblRev.Text = "0 đ";
            this._lblRev.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblRev.UseMnemonic = false;

            // _lblRevTitle
            this._lblRevTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblRevTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this._lblRevTitle.ForeColor = System.Drawing.Color.FromArgb(122, 106, 99);
            this._lblRevTitle.Location = new System.Drawing.Point(16, 12);
            this._lblRevTitle.Name = "_lblRevTitle";
            this._lblRevTitle.Size = new System.Drawing.Size(220, 20);
            this._lblRevTitle.TabIndex = 0;
            this._lblRevTitle.Text = "Tổng doanh thu";
            this._lblRevTitle.UseMnemonic = false;

            // _cardCogs
            this._cardCogs.BackColor = System.Drawing.Color.White;
            this._cardCogs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._cardCogs.Controls.Add(this._lblCogs);
            this._cardCogs.Controls.Add(this._lblCogsTitle);
            this._cardCogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardCogs.Location = new System.Drawing.Point(270, 6);
            this._cardCogs.Margin = new System.Windows.Forms.Padding(6);
            this._cardCogs.Name = "_cardCogs";
            this._cardCogs.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this._cardCogs.Size = new System.Drawing.Size(252, 88);
            this._cardCogs.TabIndex = 1;

            // _lblCogs
            this._lblCogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblCogs.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this._lblCogs.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._lblCogs.Location = new System.Drawing.Point(16, 32);
            this._lblCogs.Name = "_lblCogs";
            this._lblCogs.Size = new System.Drawing.Size(220, 44);
            this._lblCogs.TabIndex = 1;
            this._lblCogs.Text = "0 đ";
            this._lblCogs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblCogs.UseMnemonic = false;

            // _lblCogsTitle
            this._lblCogsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblCogsTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this._lblCogsTitle.ForeColor = System.Drawing.Color.FromArgb(122, 106, 99);
            this._lblCogsTitle.Location = new System.Drawing.Point(16, 12);
            this._lblCogsTitle.Name = "_lblCogsTitle";
            this._lblCogsTitle.Size = new System.Drawing.Size(220, 20);
            this._lblCogsTitle.TabIndex = 0;
            this._lblCogsTitle.Text = "Tổng giá vốn";
            this._lblCogsTitle.UseMnemonic = false;

            // _cardProfit
            this._cardProfit.BackColor = System.Drawing.Color.White;
            this._cardProfit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._cardProfit.Controls.Add(this._lblProfit);
            this._cardProfit.Controls.Add(this._lblProfitTitle);
            this._cardProfit.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardProfit.Location = new System.Drawing.Point(534, 6);
            this._cardProfit.Margin = new System.Windows.Forms.Padding(6);
            this._cardProfit.Name = "_cardProfit";
            this._cardProfit.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this._cardProfit.Size = new System.Drawing.Size(252, 88);
            this._cardProfit.TabIndex = 2;

            // _lblProfit
            this._lblProfit.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblProfit.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this._lblProfit.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this._lblProfit.Location = new System.Drawing.Point(16, 32);
            this._lblProfit.Name = "_lblProfit";
            this._lblProfit.Size = new System.Drawing.Size(220, 44);
            this._lblProfit.TabIndex = 1;
            this._lblProfit.Text = "0 đ";
            this._lblProfit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblProfit.UseMnemonic = false;

            // _lblProfitTitle
            this._lblProfitTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblProfitTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this._lblProfitTitle.ForeColor = System.Drawing.Color.FromArgb(122, 106, 99);
            this._lblProfitTitle.Location = new System.Drawing.Point(16, 12);
            this._lblProfitTitle.Name = "_lblProfitTitle";
            this._lblProfitTitle.Size = new System.Drawing.Size(220, 20);
            this._lblProfitTitle.TabIndex = 0;
            this._lblProfitTitle.Text = "Lợi nhuận gộp";
            this._lblProfitTitle.UseMnemonic = false;

            // _cardMargin
            this._cardMargin.BackColor = System.Drawing.Color.White;
            this._cardMargin.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._cardMargin.Controls.Add(this._lblMargin);
            this._cardMargin.Controls.Add(this._lblMarginTitle);
            this._cardMargin.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardMargin.Location = new System.Drawing.Point(798, 6);
            this._cardMargin.Margin = new System.Windows.Forms.Padding(6);
            this._cardMargin.Name = "_cardMargin";
            this._cardMargin.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this._cardMargin.Size = new System.Drawing.Size(254, 88);
            this._cardMargin.TabIndex = 3;

            // _lblMargin
            this._lblMargin.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblMargin.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this._lblMargin.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._lblMargin.Location = new System.Drawing.Point(16, 32);
            this._lblMargin.Name = "_lblMargin";
            this._lblMargin.Size = new System.Drawing.Size(222, 44);
            this._lblMargin.TabIndex = 1;
            this._lblMargin.Text = "0 %";
            this._lblMargin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblMargin.UseMnemonic = false;

            // _lblMarginTitle
            this._lblMarginTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblMarginTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this._lblMarginTitle.ForeColor = System.Drawing.Color.FromArgb(122, 106, 99);
            this._lblMarginTitle.Location = new System.Drawing.Point(16, 12);
            this._lblMarginTitle.Name = "_lblMarginTitle";
            this._lblMarginTitle.Size = new System.Drawing.Size(222, 20);
            this._lblMarginTitle.TabIndex = 0;
            this._lblMarginTitle.Text = "Biên lợi nhuận";
            this._lblMarginTitle.UseMnemonic = false;

            // _finSplit
            this._finSplit.ColumnCount = 2;
            this._finSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this._finSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this._finSplit.Controls.Add(this._leftCard, 0, 0);
            this._finSplit.Controls.Add(this._rightCard, 1, 0);
            this._finSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this._finSplit.Location = new System.Drawing.Point(3, 167);
            this._finSplit.Name = "_finSplit";
            this._finSplit.RowCount = 1;
            this._finSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._finSplit.Size = new System.Drawing.Size(1058, 433);
            this._finSplit.TabIndex = 2;

            // _leftCard
            this._leftCard.BackColor = System.Drawing.Color.White;
            this._leftCard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._leftCard.Controls.Add(this._orderProfitGrid);
            this._leftCard.Controls.Add(this._lblOrderProfitTitle);
            this._leftCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._leftCard.Location = new System.Drawing.Point(4, 4);
            this._leftCard.Margin = new System.Windows.Forms.Padding(4);
            this._leftCard.Name = "_leftCard";
            this._leftCard.Padding = new System.Windows.Forms.Padding(14);
            this._leftCard.Size = new System.Drawing.Size(647, 425);
            this._leftCard.TabIndex = 0;

            // _orderProfitGrid
            orderProfitAltStyle.BackColor = System.Drawing.Color.White;
            orderProfitAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            orderProfitAltStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            orderProfitAltStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            orderProfitAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            orderProfitAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            orderProfitHeaderStyle.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            orderProfitHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            orderProfitHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            orderProfitHeaderStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            orderProfitHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            orderProfitHeaderStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            orderProfitDefaultStyle.BackColor = System.Drawing.Color.White;
            orderProfitDefaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            orderProfitDefaultStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            orderProfitDefaultStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            orderProfitDefaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            orderProfitDefaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            this._orderProfitGrid.AllowUserToAddRows = false;
            this._orderProfitGrid.AllowUserToDeleteRows = false;
            this._orderProfitGrid.AllowUserToResizeRows = false;
            this._orderProfitGrid.AlternatingRowsDefaultCellStyle = orderProfitAltStyle;
            this._orderProfitGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._orderProfitGrid.BackgroundColor = System.Drawing.Color.White;
            this._orderProfitGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._orderProfitGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this._orderProfitGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this._orderProfitGrid.ColumnHeadersDefaultCellStyle = orderProfitHeaderStyle;
            this._orderProfitGrid.ColumnHeadersHeight = 38;
            this._orderProfitGrid.Columns.Add(this._colOpOrderCode);
            this._orderProfitGrid.Columns.Add(this._colOpDate);
            this._orderProfitGrid.Columns.Add(this._colOpStaff);
            this._orderProfitGrid.Columns.Add(this._colOpRev);
            this._orderProfitGrid.Columns.Add(this._colOpCogs);
            this._orderProfitGrid.Columns.Add(this._colOpProfit);
            this._orderProfitGrid.DefaultCellStyle = orderProfitDefaultStyle;
            this._orderProfitGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._orderProfitGrid.EnableHeadersVisualStyles = false;
            this._orderProfitGrid.GridColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._orderProfitGrid.Location = new System.Drawing.Point(14, 42);
            this._orderProfitGrid.MultiSelect = false;
            this._orderProfitGrid.Name = "_orderProfitGrid";
            this._orderProfitGrid.ReadOnly = true;
            this._orderProfitGrid.RowHeadersVisible = false;
            this._orderProfitGrid.RowTemplate.Height = 36;
            this._orderProfitGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._orderProfitGrid.Size = new System.Drawing.Size(619, 369);
            this._orderProfitGrid.TabIndex = 1;

            // _colOpOrderCode
            this._colOpOrderCode.HeaderText = "Mã đơn";
            this._colOpOrderCode.Name = "OrderCode";
            this._colOpOrderCode.ReadOnly = true;

            // _colOpDate
            this._colOpDate.HeaderText = "Thời gian";
            this._colOpDate.Name = "Date";
            this._colOpDate.ReadOnly = true;

            // _colOpStaff
            this._colOpStaff.HeaderText = "Thu ngân";
            this._colOpStaff.Name = "Staff";
            this._colOpStaff.ReadOnly = true;

            // _colOpRev
            this._colOpRev.HeaderText = "Doanh thu";
            this._colOpRev.Name = "Rev";
            this._colOpRev.ReadOnly = true;

            // _colOpCogs
            this._colOpCogs.HeaderText = "Giá vốn";
            this._colOpCogs.Name = "Cogs";
            this._colOpCogs.ReadOnly = true;

            // _colOpProfit
            this._colOpProfit.HeaderText = "Lợi nhuận";
            this._colOpProfit.Name = "Profit";
            this._colOpProfit.ReadOnly = true;

            // _lblOrderProfitTitle
            this._lblOrderProfitTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblOrderProfitTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this._lblOrderProfitTitle.Location = new System.Drawing.Point(14, 14);
            this._lblOrderProfitTitle.Name = "_lblOrderProfitTitle";
            this._lblOrderProfitTitle.Size = new System.Drawing.Size(619, 28);
            this._lblOrderProfitTitle.TabIndex = 0;
            this._lblOrderProfitTitle.Text = "Chi tiết Lợi nhuận theo Đơn hàng";

            // _rightCard
            this._rightCard.BackColor = System.Drawing.Color.White;
            this._rightCard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._rightCard.Controls.Add(this._topProductGrid);
            this._rightCard.Controls.Add(this._lblTopProductTitle);
            this._rightCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._rightCard.Location = new System.Drawing.Point(659, 4);
            this._rightCard.Margin = new System.Windows.Forms.Padding(4);
            this._rightCard.Name = "_rightCard";
            this._rightCard.Padding = new System.Windows.Forms.Padding(14);
            this._rightCard.Size = new System.Drawing.Size(395, 425);
            this._rightCard.TabIndex = 1;

            // _topProductGrid
            topProdAltStyle.BackColor = System.Drawing.Color.White;
            topProdAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            topProdAltStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            topProdAltStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            topProdAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            topProdAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            topProdHeaderStyle.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            topProdHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            topProdHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            topProdHeaderStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            topProdHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            topProdHeaderStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            topProdDefaultStyle.BackColor = System.Drawing.Color.White;
            topProdDefaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            topProdDefaultStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            topProdDefaultStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            topProdDefaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            topProdDefaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            this._topProductGrid.AllowUserToAddRows = false;
            this._topProductGrid.AllowUserToDeleteRows = false;
            this._topProductGrid.AllowUserToResizeRows = false;
            this._topProductGrid.AlternatingRowsDefaultCellStyle = topProdAltStyle;
            this._topProductGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._topProductGrid.BackgroundColor = System.Drawing.Color.White;
            this._topProductGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._topProductGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this._topProductGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this._topProductGrid.ColumnHeadersDefaultCellStyle = topProdHeaderStyle;
            this._topProductGrid.ColumnHeadersHeight = 38;
            this._topProductGrid.Columns.Add(this._colTpProduct);
            this._topProductGrid.Columns.Add(this._colTpQty);
            this._topProductGrid.Columns.Add(this._colTpRev);
            this._topProductGrid.Columns.Add(this._colTpProfit);
            this._topProductGrid.DefaultCellStyle = topProdDefaultStyle;
            this._topProductGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._topProductGrid.EnableHeadersVisualStyles = false;
            this._topProductGrid.GridColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._topProductGrid.Location = new System.Drawing.Point(14, 42);
            this._topProductGrid.MultiSelect = false;
            this._topProductGrid.Name = "_topProductGrid";
            this._topProductGrid.ReadOnly = true;
            this._topProductGrid.RowHeadersVisible = false;
            this._topProductGrid.RowTemplate.Height = 36;
            this._topProductGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._topProductGrid.Size = new System.Drawing.Size(367, 369);
            this._topProductGrid.TabIndex = 1;

            // _colTpProduct
            this._colTpProduct.HeaderText = "Tên món";
            this._colTpProduct.Name = "Product";
            this._colTpProduct.ReadOnly = true;

            // _colTpQty
            this._colTpQty.FillWeight = 45F;
            this._colTpQty.HeaderText = "SL bán";
            this._colTpQty.Name = "Qty";
            this._colTpQty.ReadOnly = true;

            // _colTpRev
            this._colTpRev.HeaderText = "Doanh thu";
            this._colTpRev.Name = "Rev";
            this._colTpRev.ReadOnly = true;

            // _colTpProfit
            this._colTpProfit.HeaderText = "Lãi gộp";
            this._colTpProfit.Name = "Profit";
            this._colTpProfit.ReadOnly = true;

            // _lblTopProductTitle
            this._lblTopProductTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblTopProductTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this._lblTopProductTitle.Location = new System.Drawing.Point(14, 14);
            this._lblTopProductTitle.Name = "_lblTopProductTitle";
            this._lblTopProductTitle.Size = new System.Drawing.Size(367, 28);
            this._lblTopProductTitle.TabIndex = 0;
            this._lblTopProductTitle.Text = "Top món bán chạy";

            // _tabCashFlow
            this._tabCashFlow.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._tabCashFlow.Controls.Add(this._cfSplitLayout);
            this._tabCashFlow.Controls.Add(this._cfBar);
            this._tabCashFlow.Location = new System.Drawing.Point(4, 25);
            this._tabCashFlow.Name = "_tabCashFlow";
            this._tabCashFlow.Padding = new System.Windows.Forms.Padding(8);
            this._tabCashFlow.Size = new System.Drawing.Size(1080, 619);
            this._tabCashFlow.TabIndex = 1;
            this._tabCashFlow.Text = "Đối soát ca";

            // _cfBar
            this._cfBar.BackColor = System.Drawing.Color.White;
            this._cfBar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._cfBar.Controls.Add(this._flowCfBar);
            this._cfBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._cfBar.Location = new System.Drawing.Point(8, 8);
            this._cfBar.Name = "_cfBar";
            this._cfBar.Padding = new System.Windows.Forms.Padding(10);
            this._cfBar.Size = new System.Drawing.Size(1064, 58);
            this._cfBar.TabIndex = 0;

            // _flowCfBar
            this._flowCfBar.Controls.Add(this._lblCfFrom);
            this._flowCfBar.Controls.Add(this._dtCfStart);
            this._flowCfBar.Controls.Add(this._lblCfTo);
            this._flowCfBar.Controls.Add(this._dtCfEnd);
            this._flowCfBar.Controls.Add(this._chkDiffOnly);
            this._flowCfBar.Controls.Add(this._btnCfFilter);
            this._flowCfBar.Controls.Add(this._btnCfExport);
            this._flowCfBar.Controls.Add(this._btnWithdraw);
            this._flowCfBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowCfBar.Location = new System.Drawing.Point(10, 10);
            this._flowCfBar.Name = "_flowCfBar";
            this._flowCfBar.Size = new System.Drawing.Size(1044, 38);
            this._flowCfBar.TabIndex = 0;
            this._flowCfBar.WrapContents = false;

            // _lblCfFrom
            this._lblCfFrom.AutoSize = true;
            this._lblCfFrom.Location = new System.Drawing.Point(3, 0);
            this._lblCfFrom.Name = "_lblCfFrom";
            this._lblCfFrom.Padding = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this._lblCfFrom.Size = new System.Drawing.Size(28, 23);
            this._lblCfFrom.TabIndex = 0;
            this._lblCfFrom.Text = "Từ:";

            // _dtCfStart
            this._dtCfStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtCfStart.Location = new System.Drawing.Point(37, 3);
            this._dtCfStart.Name = "_dtCfStart";
            this._dtCfStart.Size = new System.Drawing.Size(115, 23);
            this._dtCfStart.TabIndex = 1;

            // _lblCfTo
            this._lblCfTo.AutoSize = true;
            this._lblCfTo.Location = new System.Drawing.Point(158, 0);
            this._lblCfTo.Name = "_lblCfTo";
            this._lblCfTo.Padding = new System.Windows.Forms.Padding(6, 8, 4, 0);
            this._lblCfTo.Size = new System.Drawing.Size(41, 23);
            this._lblCfTo.TabIndex = 2;
            this._lblCfTo.Text = "Đến:";

            // _dtCfEnd
            this._dtCfEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtCfEnd.Location = new System.Drawing.Point(205, 3);
            this._dtCfEnd.Name = "_dtCfEnd";
            this._dtCfEnd.Size = new System.Drawing.Size(115, 23);
            this._dtCfEnd.TabIndex = 3;

            // _chkDiffOnly
            this._chkDiffOnly.AutoSize = true;
            this._chkDiffOnly.Location = new System.Drawing.Point(326, 3);
            this._chkDiffOnly.Name = "_chkDiffOnly";
            this._chkDiffOnly.Padding = new System.Windows.Forms.Padding(8, 6, 10, 0);
            this._chkDiffOnly.Size = new System.Drawing.Size(185, 27);
            this._chkDiffOnly.TabIndex = 4;
            this._chkDiffOnly.Text = "Chỉ hiện ca có lệch tiền";
            this._chkDiffOnly.UseVisualStyleBackColor = true;

            // _btnCfFilter
            this._btnCfFilter.BackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this._btnCfFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCfFilter.FlatAppearance.BorderSize = 0;
            this._btnCfFilter.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(90, 62, 43);
            this._btnCfFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCfFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnCfFilter.ForeColor = System.Drawing.Color.White;
            this._btnCfFilter.Location = new System.Drawing.Point(517, 3);
            this._btnCfFilter.Name = "_btnCfFilter";
            this._btnCfFilter.Size = new System.Drawing.Size(100, 32);
            this._btnCfFilter.TabIndex = 5;
            this._btnCfFilter.Text = "Đối soát";
            this._btnCfFilter.UseMnemonic = false;
            this._btnCfFilter.UseVisualStyleBackColor = false;

            // _btnCfExport
            this._btnCfExport.BackColor = System.Drawing.Color.White;
            this._btnCfExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCfExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnCfExport.FlatAppearance.BorderSize = 1;
            this._btnCfExport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnCfExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCfExport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnCfExport.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnCfExport.Location = new System.Drawing.Point(623, 3);
            this._btnCfExport.Name = "_btnCfExport";
            this._btnCfExport.Size = new System.Drawing.Size(100, 32);
            this._btnCfExport.TabIndex = 6;
            this._btnCfExport.Text = "Xuất CSV";
            this._btnCfExport.UseMnemonic = false;
            this._btnCfExport.UseVisualStyleBackColor = false;

            // _btnWithdraw
            this._btnWithdraw.BackColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this._btnWithdraw.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnWithdraw.FlatAppearance.BorderSize = 0;
            this._btnWithdraw.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(142, 0, 0);
            this._btnWithdraw.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnWithdraw.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnWithdraw.ForeColor = System.Drawing.Color.White;
            this._btnWithdraw.Location = new System.Drawing.Point(729, 3);
            this._btnWithdraw.Name = "_btnWithdraw";
            this._btnWithdraw.Size = new System.Drawing.Size(165, 34);
            this._btnWithdraw.TabIndex = 7;
            this._btnWithdraw.Text = "Admin rút tiền két";
            this._btnWithdraw.UseMnemonic = false;
            this._btnWithdraw.UseVisualStyleBackColor = false;

            // _cfSplitLayout
            this._cfSplitLayout.ColumnCount = 1;
            this._cfSplitLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._cfSplitLayout.Controls.Add(this._cfGridCard, 0, 0);
            this._cfSplitLayout.Controls.Add(this._auditCard, 0, 1);
            this._cfSplitLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cfSplitLayout.Location = new System.Drawing.Point(8, 66);
            this._cfSplitLayout.Name = "_cfSplitLayout";
            this._cfSplitLayout.RowCount = 2;
            this._cfSplitLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this._cfSplitLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this._cfSplitLayout.Size = new System.Drawing.Size(1064, 545);
            this._cfSplitLayout.TabIndex = 1;

            // _cfGridCard
            this._cfGridCard.BackColor = System.Drawing.Color.White;
            this._cfGridCard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._cfGridCard.Controls.Add(this._cashFlowGrid);
            this._cfGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cfGridCard.Location = new System.Drawing.Point(3, 3);
            this._cfGridCard.Name = "_cfGridCard";
            this._cfGridCard.Padding = new System.Windows.Forms.Padding(14);
            this._cfGridCard.Size = new System.Drawing.Size(1058, 331);
            this._cfGridCard.TabIndex = 0;

            // _cashFlowGrid
            cashFlowAltStyle.BackColor = System.Drawing.Color.White;
            cashFlowAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            cashFlowAltStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            cashFlowAltStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            cashFlowAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            cashFlowAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            cashFlowHeaderStyle.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            cashFlowHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            cashFlowHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            cashFlowHeaderStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            cashFlowHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            cashFlowHeaderStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            cashFlowDefaultStyle.BackColor = System.Drawing.Color.White;
            cashFlowDefaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            cashFlowDefaultStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            cashFlowDefaultStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            cashFlowDefaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            cashFlowDefaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            this._cashFlowGrid.AllowUserToAddRows = false;
            this._cashFlowGrid.AllowUserToDeleteRows = false;
            this._cashFlowGrid.AllowUserToResizeRows = false;
            this._cashFlowGrid.AlternatingRowsDefaultCellStyle = cashFlowAltStyle;
            this._cashFlowGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._cashFlowGrid.BackgroundColor = System.Drawing.Color.White;
            this._cashFlowGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._cashFlowGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this._cashFlowGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this._cashFlowGrid.ColumnHeadersDefaultCellStyle = cashFlowHeaderStyle;
            this._cashFlowGrid.ColumnHeadersHeight = 38;
            this._cashFlowGrid.Columns.Add(this._colCfSessionId);
            this._cashFlowGrid.Columns.Add(this._colCfRegister);
            this._cashFlowGrid.Columns.Add(this._colCfStaff);
            this._cashFlowGrid.Columns.Add(this._colCfStart);
            this._cashFlowGrid.Columns.Add(this._colCfEnd);
            this._cashFlowGrid.Columns.Add(this._colCfStartCash);
            this._cashFlowGrid.Columns.Add(this._colCfHandoverDiff);
            this._cashFlowGrid.Columns.Add(this._colCfCashSales);
            this._cashFlowGrid.Columns.Add(this._colCfTransferSales);
            this._cashFlowGrid.Columns.Add(this._colCfCashWithdrawn);
            this._cashFlowGrid.Columns.Add(this._colCfExpected);
            this._cashFlowGrid.Columns.Add(this._colCfEndCash);
            this._cashFlowGrid.Columns.Add(this._colCfVariance);
            this._cashFlowGrid.Columns.Add(this._colCfNote);
            this._cashFlowGrid.DefaultCellStyle = cashFlowDefaultStyle;
            this._cashFlowGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cashFlowGrid.EnableHeadersVisualStyles = false;
            this._cashFlowGrid.GridColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._cashFlowGrid.Location = new System.Drawing.Point(14, 14);
            this._cashFlowGrid.MultiSelect = false;
            this._cashFlowGrid.Name = "_cashFlowGrid";
            this._cashFlowGrid.ReadOnly = true;
            this._cashFlowGrid.RowHeadersVisible = false;
            this._cashFlowGrid.RowTemplate.Height = 36;
            this._cashFlowGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._cashFlowGrid.Size = new System.Drawing.Size(1030, 303);
            this._cashFlowGrid.TabIndex = 0;

            // _colCfSessionId
            this._colCfSessionId.FillWeight = 40F;
            this._colCfSessionId.HeaderText = "Ca #";
            this._colCfSessionId.Name = "SessionId";
            this._colCfSessionId.ReadOnly = true;

            // _colCfRegister
            this._colCfRegister.HeaderText = "Két";
            this._colCfRegister.Name = "Register";
            this._colCfRegister.ReadOnly = true;

            // _colCfStaff
            this._colCfStaff.HeaderText = "Người mở";
            this._colCfStaff.Name = "Staff";
            this._colCfStaff.ReadOnly = true;

            // _colCfStart
            this._colCfStart.HeaderText = "Vào ca";
            this._colCfStart.Name = "Start";
            this._colCfStart.ReadOnly = true;

            // _colCfEnd
            this._colCfEnd.HeaderText = "Chốt ca";
            this._colCfEnd.Name = "End";
            this._colCfEnd.ReadOnly = true;

            // _colCfStartCash
            this._colCfStartCash.HeaderText = "Đầu ca";
            this._colCfStartCash.Name = "StartCash";
            this._colCfStartCash.ReadOnly = true;

            // _colCfHandoverDiff
            this._colCfHandoverDiff.HeaderText = "Lệch bàn giao";
            this._colCfHandoverDiff.Name = "HandoverDiff";
            this._colCfHandoverDiff.ReadOnly = true;

            // _colCfCashSales
            this._colCfCashSales.HeaderText = "TM bán hàng";
            this._colCfCashSales.Name = "CashSales";
            this._colCfCashSales.ReadOnly = true;

            // _colCfTransferSales
            this._colCfTransferSales.HeaderText = "CK bán hàng";
            this._colCfTransferSales.Name = "TransferSales";
            this._colCfTransferSales.ReadOnly = true;

            // _colCfCashWithdrawn
            this._colCfCashWithdrawn.HeaderText = "Admin rút";
            this._colCfCashWithdrawn.Name = "CashWithdrawn";
            this._colCfCashWithdrawn.ReadOnly = true;

            // _colCfExpected
            this._colCfExpected.HeaderText = "Kỳ vọng két";
            this._colCfExpected.Name = "Expected";
            this._colCfExpected.ReadOnly = true;

            // _colCfEndCash
            this._colCfEndCash.HeaderText = "Thực đếm";
            this._colCfEndCash.Name = "EndCash";
            this._colCfEndCash.ReadOnly = true;

            // _colCfVariance
            this._colCfVariance.HeaderText = "Lệch kiểm kê";
            this._colCfVariance.Name = "Variance";
            this._colCfVariance.ReadOnly = true;

            // _colCfNote
            this._colCfNote.HeaderText = "Ghi chú";
            this._colCfNote.Name = "Note";
            this._colCfNote.ReadOnly = true;

            // _auditCard
            this._auditCard.BackColor = System.Drawing.Color.White;
            this._auditCard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._auditCard.Controls.Add(this._withdrawalGrid);
            this._auditCard.Controls.Add(this._lblAuditHeader);
            this._auditCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._auditCard.Location = new System.Drawing.Point(3, 340);
            this._auditCard.Name = "_auditCard";
            this._auditCard.Padding = new System.Windows.Forms.Padding(14);
            this._auditCard.Size = new System.Drawing.Size(1058, 202);
            this._auditCard.TabIndex = 1;

            // _withdrawalGrid
            withdrawalAltStyle.BackColor = System.Drawing.Color.White;
            withdrawalAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            withdrawalAltStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            withdrawalAltStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            withdrawalAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            withdrawalAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            withdrawalHeaderStyle.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            withdrawalHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            withdrawalHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            withdrawalHeaderStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            withdrawalHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            withdrawalHeaderStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            withdrawalDefaultStyle.BackColor = System.Drawing.Color.White;
            withdrawalDefaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            withdrawalDefaultStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            withdrawalDefaultStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            withdrawalDefaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            withdrawalDefaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            this._withdrawalGrid.AllowUserToAddRows = false;
            this._withdrawalGrid.AllowUserToDeleteRows = false;
            this._withdrawalGrid.AllowUserToResizeRows = false;
            this._withdrawalGrid.AlternatingRowsDefaultCellStyle = withdrawalAltStyle;
            this._withdrawalGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._withdrawalGrid.BackgroundColor = System.Drawing.Color.White;
            this._withdrawalGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._withdrawalGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this._withdrawalGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this._withdrawalGrid.ColumnHeadersDefaultCellStyle = withdrawalHeaderStyle;
            this._withdrawalGrid.ColumnHeadersHeight = 38;
            this._withdrawalGrid.Columns.Add(this._colWdCreatedAt);
            this._withdrawalGrid.Columns.Add(this._colWdAdmin);
            this._withdrawalGrid.Columns.Add(this._colWdRegister);
            this._withdrawalGrid.Columns.Add(this._colWdSessionRef);
            this._withdrawalGrid.Columns.Add(this._colWdAmount);
            this._withdrawalGrid.Columns.Add(this._colWdReason);
            this._withdrawalGrid.DefaultCellStyle = withdrawalDefaultStyle;
            this._withdrawalGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._withdrawalGrid.EnableHeadersVisualStyles = false;
            this._withdrawalGrid.GridColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._withdrawalGrid.Location = new System.Drawing.Point(14, 40);
            this._withdrawalGrid.MultiSelect = false;
            this._withdrawalGrid.Name = "_withdrawalGrid";
            this._withdrawalGrid.ReadOnly = true;
            this._withdrawalGrid.RowHeadersVisible = false;
            this._withdrawalGrid.RowTemplate.Height = 36;
            this._withdrawalGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._withdrawalGrid.Size = new System.Drawing.Size(1030, 148);
            this._withdrawalGrid.TabIndex = 1;

            // _colWdCreatedAt
            this._colWdCreatedAt.HeaderText = "Thời gian";
            this._colWdCreatedAt.Name = "CreatedAt";
            this._colWdCreatedAt.ReadOnly = true;

            // _colWdAdmin
            this._colWdAdmin.HeaderText = "Người rút";
            this._colWdAdmin.Name = "Admin";
            this._colWdAdmin.ReadOnly = true;

            // _colWdRegister
            this._colWdRegister.HeaderText = "Két";
            this._colWdRegister.Name = "Register";
            this._colWdRegister.ReadOnly = true;

            // _colWdSessionRef
            this._colWdSessionRef.FillWeight = 45F;
            this._colWdSessionRef.HeaderText = "Ca #";
            this._colWdSessionRef.Name = "SessionRef";
            this._colWdSessionRef.ReadOnly = true;

            // _colWdAmount
            this._colWdAmount.HeaderText = "Số tiền rút";
            this._colWdAmount.Name = "Amount";
            this._colWdAmount.ReadOnly = true;

            // _colWdReason
            this._colWdReason.FillWeight = 180F;
            this._colWdReason.HeaderText = "Lý do rút tiền";
            this._colWdReason.Name = "Reason";
            this._colWdReason.ReadOnly = true;

            // _lblAuditHeader
            this._lblAuditHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblAuditHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblAuditHeader.ForeColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this._lblAuditHeader.Location = new System.Drawing.Point(14, 14);
            this._lblAuditHeader.Name = "_lblAuditHeader";
            this._lblAuditHeader.Size = new System.Drawing.Size(1030, 26);
            this._lblAuditHeader.TabIndex = 0;
            this._lblAuditHeader.Text = "Lịch sử Admin rút tiền két (Audit Log)";

            // ReportsControl
            this.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this.Controls.Add(this._tabs);
            this.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Name = "ReportsControl";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1120, 680);

            this._tabs.ResumeLayout(false);
            this._tabFinancial.ResumeLayout(false);
            this._finRoot.ResumeLayout(false);
            this._finBar.ResumeLayout(false);
            this._flowFinBar.ResumeLayout(false);
            this._flowFinBar.PerformLayout();
            this._finKpis.ResumeLayout(false);
            this._cardRev.ResumeLayout(false);
            this._cardCogs.ResumeLayout(false);
            this._cardProfit.ResumeLayout(false);
            this._cardMargin.ResumeLayout(false);
            this._finSplit.ResumeLayout(false);
            this._leftCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._orderProfitGrid)).EndInit();
            this._rightCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._topProductGrid)).EndInit();
            this._tabCashFlow.ResumeLayout(false);
            this._cfBar.ResumeLayout(false);
            this._flowCfBar.ResumeLayout(false);
            this._flowCfBar.PerformLayout();
            this._cfSplitLayout.ResumeLayout(false);
            this._cfGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._cashFlowGrid)).EndInit();
            this._auditCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._withdrawalGrid)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl _tabs;
        private System.Windows.Forms.TabPage _tabFinancial;
        private System.Windows.Forms.TableLayoutPanel _finRoot;
        private System.Windows.Forms.Panel _finBar;
        private System.Windows.Forms.FlowLayoutPanel _flowFinBar;
        private System.Windows.Forms.Label _lblRepFrom;
        private System.Windows.Forms.DateTimePicker _dtRepStart;
        private System.Windows.Forms.Label _lblRepTo;
        private System.Windows.Forms.DateTimePicker _dtRepEnd;
        private System.Windows.Forms.Button _btnFinFilter;
        private System.Windows.Forms.Button _btnFinExport;
        private System.Windows.Forms.TableLayoutPanel _finKpis;
        private System.Windows.Forms.Panel _cardRev;
        private System.Windows.Forms.Label _lblRev;
        private System.Windows.Forms.Label _lblRevTitle;
        private System.Windows.Forms.Panel _cardCogs;
        private System.Windows.Forms.Label _lblCogs;
        private System.Windows.Forms.Label _lblCogsTitle;
        private System.Windows.Forms.Panel _cardProfit;
        private System.Windows.Forms.Label _lblProfit;
        private System.Windows.Forms.Label _lblProfitTitle;
        private System.Windows.Forms.Panel _cardMargin;
        private System.Windows.Forms.Label _lblMargin;
        private System.Windows.Forms.Label _lblMarginTitle;
        private System.Windows.Forms.TableLayoutPanel _finSplit;
        private System.Windows.Forms.Panel _leftCard;
        private System.Windows.Forms.DataGridView _orderProfitGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colOpOrderCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colOpDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colOpStaff;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colOpRev;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colOpCogs;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colOpProfit;
        private System.Windows.Forms.Label _lblOrderProfitTitle;
        private System.Windows.Forms.Panel _rightCard;
        private System.Windows.Forms.DataGridView _topProductGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colTpProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colTpQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colTpRev;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colTpProfit;
        private System.Windows.Forms.Label _lblTopProductTitle;
        private System.Windows.Forms.TabPage _tabCashFlow;
        private System.Windows.Forms.Panel _cfBar;
        private System.Windows.Forms.FlowLayoutPanel _flowCfBar;
        private System.Windows.Forms.Label _lblCfFrom;
        private System.Windows.Forms.DateTimePicker _dtCfStart;
        private System.Windows.Forms.Label _lblCfTo;
        private System.Windows.Forms.DateTimePicker _dtCfEnd;
        private System.Windows.Forms.CheckBox _chkDiffOnly;
        private System.Windows.Forms.Button _btnCfFilter;
        private System.Windows.Forms.Button _btnCfExport;
        private System.Windows.Forms.Button _btnWithdraw;
        private System.Windows.Forms.TableLayoutPanel _cfSplitLayout;
        private System.Windows.Forms.Panel _cfGridCard;
        private System.Windows.Forms.DataGridView _cashFlowGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCfSessionId;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCfRegister;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCfStaff;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCfStart;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCfEnd;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCfStartCash;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCfHandoverDiff;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCfCashSales;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCfTransferSales;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCfCashWithdrawn;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCfExpected;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCfEndCash;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCfVariance;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCfNote;
        private System.Windows.Forms.Panel _auditCard;
        private System.Windows.Forms.DataGridView _withdrawalGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colWdCreatedAt;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colWdAdmin;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colWdRegister;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colWdSessionRef;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colWdAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colWdReason;
        private System.Windows.Forms.Label _lblAuditHeader;
    }
}

#nullable restore
