using CoffeeShop.Application.Common;
using CoffeeShop.Application.Interfaces;
using CoffeeShop.Domain.Enums;
using CoffeeShop.WinForms.Helpers;
using CoffeeShop.WinForms.Theme;

namespace CoffeeShop.WinForms.Controls;

public class DashboardControl : UserControl
{
    private readonly IReportService _reportService;
    private readonly IShiftService _shiftService;
    private readonly AppSession _appSession;
    private int _loadVersion;
    private long _loadedProfileVersion = -1;
    private readonly Action<string> _navigateTo;
    private readonly Action? _openQrSettings;

    private readonly Label _lblRevenueVal;
    private readonly Label _lblOrdersVal;
    private readonly Label _lblLowStockVal;
    private readonly Label _lblShiftVal;
    private readonly DataGridView _gridLowStock = new();
    private readonly DataGridView _gridRecentOrders = new();

    public DashboardControl(
        IReportService reportService,
        IShiftService shiftService,
        AppSession appSession,
        Action<string> navigateTo,
        Action? openQrSettings = null)
    {
        _reportService = reportService;
        _shiftService = shiftService;
        _appSession = appSession;
        _navigateTo = navigateTo;
        _openQrSettings = openQrSettings;

        Dock = DockStyle.Fill;
        BackColor = CoffeeTheme.Cream;
        Padding = new Padding(16);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // Top KPI Row
        var kpiPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1
        };
        for (int i = 0; i < 4; i++)
            kpiPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        kpiPanel.Controls.Add(CoffeeTheme.CreateKpiCard("Doanh thu hôm nay", "0 đ", CoffeeTheme.TextPrimary, out _lblRevenueVal), 0, 0);
        kpiPanel.Controls.Add(CoffeeTheme.CreateKpiCard("Đơn đã thanh toán", "0", CoffeeTheme.TextPrimary, out _lblOrdersVal), 1, 0);
        kpiPanel.Controls.Add(CoffeeTheme.CreateKpiCard("Nguyên liệu sắp hết", "0", CoffeeTheme.TextPrimary, out _lblLowStockVal), 2, 0);
        kpiPanel.Controls.Add(CoffeeTheme.CreateKpiCard("Trạng thái ca", "Chưa vào ca", CoffeeTheme.TextPrimary, out _lblShiftVal), 3, 0);

        // Quick actions bar
        var actionBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(4, 8, 4, 4)
        };
        var btnOpenPos = CoffeeTheme.CreatePrimaryButton("Mở bán hàng", 150, 38);
        btnOpenPos.Click += (_, _) => _navigateTo("pos");
        actionBar.Controls.Add(btnOpenPos);

        if (_appSession.IsAdmin)
        {
            var btnReports = CoffeeTheme.CreateSecondaryButton("Xem báo cáo", 130, 38);
            btnReports.Click += (_, _) => _navigateTo("reports");
            actionBar.Controls.Add(btnReports);

            var btnWarehouse = CoffeeTheme.CreateSecondaryButton("Kiểm tra kho", 130, 38);
            btnWarehouse.Click += (_, _) => _navigateTo("warehouse");
            actionBar.Controls.Add(btnWarehouse);

            var btnWithdrawCash = CoffeeTheme.CreateSecondaryButton("Rút tiền két", 125, 38);
            btnWithdrawCash.Click += (_, _) => _navigateTo("reports");
            actionBar.Controls.Add(btnWithdrawCash);

            if (_openQrSettings is not null)
            {
                var btnQrSettings = CoffeeTheme.CreateSecondaryButton("Cài đặt QR", 115, 38);
                btnQrSettings.Click += (_, _) => _openQrSettings();
                actionBar.Controls.Add(btnQrSettings);
            }
        }

        var btnRefresh = CoffeeTheme.CreateSecondaryButton("Làm mới", 100, 38);
        btnRefresh.Click += async (_, _) => await LoadAsync();
        actionBar.Controls.Add(btnRefresh);

        // Bottom split: Recent Orders & Low Stock Alerts
        var bottomSplit = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        bottomSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        bottomSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));

        var recentCard = CoffeeTheme.CreateCardPanel();
        recentCard.Dock = DockStyle.Fill;
        recentCard.Margin = new Padding(6);
        var lblRecent = new Label { Text = "Đơn hàng gần đây", Font = CoffeeTheme.SectionFont, Dock = DockStyle.Top, Height = 30 };
        _gridRecentOrders.Dock = DockStyle.Fill;
        _gridRecentOrders.ReadOnly = true;
        CoffeeTheme.StyleDataGridView(_gridRecentOrders);
        _gridRecentOrders.Columns.Add("OrderCode", "Mã đơn");
        _gridRecentOrders.Columns.Add("Time", "Giờ");
        _gridRecentOrders.Columns.Add("Staff", "Nhân viên");
        _gridRecentOrders.Columns.Add("Amount", "Thực thu");
        _gridRecentOrders.Columns.Add("Status", "Trạng thái");
        recentCard.Controls.Add(_gridRecentOrders);
        recentCard.Controls.Add(lblRecent);

        var stockCard = CoffeeTheme.CreateCardPanel();
        stockCard.Dock = DockStyle.Fill;
        stockCard.Margin = new Padding(6);
        var lblStock = new Label { Text = "Cảnh báo kho sắp hết", Font = CoffeeTheme.SectionFont, ForeColor = CoffeeTheme.WarningOrange, Dock = DockStyle.Top, Height = 30 };
        _gridLowStock.Dock = DockStyle.Fill;
        _gridLowStock.ReadOnly = true;
        CoffeeTheme.StyleDataGridView(_gridLowStock);
        _gridLowStock.Columns.Add("Name", "Nguyên liệu");
        _gridLowStock.Columns.Add("Qty", "Tồn hiện tại");
        _gridLowStock.Columns.Add("Min", "Ngưỡng");
        stockCard.Controls.Add(_gridLowStock);
        stockCard.Controls.Add(lblStock);

        bottomSplit.Controls.Add(recentCard, 0, 0);
        bottomSplit.Controls.Add(stockCard, 1, 0);

        root.Controls.Add(kpiPanel, 0, 0);
        root.Controls.Add(actionBar, 0, 1);
        root.Controls.Add(bottomSplit, 0, 2);
        Controls.Add(root);
    }

    public async Task LoadAsync()
    {
        var user = _appSession.CurrentUser;
        if (user is null || IsDisposed) return;

        var loadVersion = ++_loadVersion;
        var profileVersion = _appSession.ProfileVersion;
        if (_loadedProfileVersion != profileVersion)
        {
            _loadedProfileVersion = profileVersion;
            _lblRevenueVal.Text = "—";
            _lblOrdersVal.Text = "—";
            _gridRecentOrders.Rows.Clear();
        }

        int? filterStaffId = user.Role == UserRole.Staff ? user.Id : null;
        var summary = await _reportService.GetDashboardSummaryAsync(filterStaffId);
        var activeShift = await _shiftService.GetActiveSessionAsync(user.Id);
        if (IsDisposed || loadVersion != _loadVersion || profileVersion != _appSession.ProfileVersion) return;

        _lblRevenueVal.Text = FormatHelper.Currency(summary.TodayRevenue);
        _lblOrdersVal.Text = summary.TodayOrderCount.ToString();
        _lblLowStockVal.Text = summary.LowStockCount.ToString();
        _lblShiftVal.Text = activeShift is null ? "Chưa mở ca" : $"Ca #{activeShift.Id} ({activeShift.StartTime:HH:mm})";

        _gridRecentOrders.Rows.Clear();
        foreach (var o in summary.RecentOrders)
        {
            var idx = _gridRecentOrders.Rows.Add(
                o.OrderCode,
                o.OrderDate.ToString("HH:mm dd/MM"),
                o.StaffName,
                FormatHelper.Currency(o.FinalAmount),
                FormatHelper.OrderStatusLabel(o.Status));
            if (o.Status == OrderStatus.Cancelled)
                _gridRecentOrders.Rows[idx].DefaultCellStyle.ForeColor = CoffeeTheme.DangerRed;
        }

        _gridLowStock.Rows.Clear();
        foreach (var i in summary.LowStockIngredients)
        {
            _gridLowStock.Rows.Add(
                i.Name,
                $"{i.Quantity:0.##} {i.Unit}",
                $"{i.MinQuantity:0.##} {i.Unit}");
        }
    }
}
