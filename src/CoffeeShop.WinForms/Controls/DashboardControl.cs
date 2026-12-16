using CoffeeShop.Application.Common;
using CoffeeShop.Application.Interfaces;
using CoffeeShop.Domain.Enums;
using CoffeeShop.WinForms.Helpers;
using CoffeeShop.WinForms.Theme;

namespace CoffeeShop.WinForms.Controls;

public partial class DashboardControl : UserControl
{
    private readonly IReportService _reportService = null!;
    private readonly IShiftService _shiftService = null!;
    private readonly AppSession _appSession = null!;
    private int _loadVersion;
    private long _loadedProfileVersion = -1;
    private readonly Action<string> _navigateTo = null!;
    private readonly Action? _openQrSettings;

    public DashboardControl()
    {
        InitializeComponent();
    }

    public DashboardControl(
        IReportService reportService,
        IShiftService shiftService,
        AppSession appSession,
        Action<string> navigateTo,
        Action? openQrSettings = null)
        : this()
    {
        _reportService = reportService;
        _shiftService = shiftService;
        _appSession = appSession;
        _navigateTo = navigateTo;
        _openQrSettings = openQrSettings;

        CoffeeTheme.ApplySubtleBorder(_cardRevenue);
        CoffeeTheme.ApplySubtleBorder(_cardOrders);
        CoffeeTheme.ApplySubtleBorder(_cardLowStock);
        CoffeeTheme.ApplySubtleBorder(_cardShift);
        CoffeeTheme.ApplySubtleBorder(_recentCard);
        CoffeeTheme.ApplySubtleBorder(_stockCard);
        CoffeeTheme.EnableDoubleBuffering(_gridRecentOrders);
        CoffeeTheme.EnableDoubleBuffering(_gridLowStock);

        _btnReports.Visible = _appSession.IsAdmin;
        _btnWarehouse.Visible = _appSession.IsAdmin;
        _btnWithdrawCash.Visible = _appSession.IsAdmin;
        _btnQrSettings.Visible = _appSession.IsAdmin && _openQrSettings is not null;

        _btnOpenPos.Click += (_, _) => _navigateTo("pos");
        _btnReports.Click += (_, _) => _navigateTo("reports");
        _btnWarehouse.Click += (_, _) => _navigateTo("warehouse");
        _btnWithdrawCash.Click += (_, _) => _navigateTo("reports");
        _btnQrSettings.Click += (_, _) => _openQrSettings?.Invoke();
        _btnRefresh.Click += async (_, _) => await LoadAsync();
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
