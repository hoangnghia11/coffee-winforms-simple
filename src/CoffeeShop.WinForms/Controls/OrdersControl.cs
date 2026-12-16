using CoffeeShop.Application.Common;
using CoffeeShop.Application.DTOs;
using CoffeeShop.Application.Interfaces;
using CoffeeShop.Domain.Enums;
using CoffeeShop.WinForms.Forms;
using CoffeeShop.WinForms.Helpers;
using CoffeeShop.WinForms.Theme;

namespace CoffeeShop.WinForms.Controls;

public partial class OrdersControl : UserControl
{
    private readonly IOrderService _orderService = null!;
    private readonly ICsvExportService _csvExportService = null!;
    private readonly AppSession _appSession = null!;
    private int _loadVersion;
    private long _loadedProfileVersion = -1;
    private readonly AppSettings _settings = null!;

    private List<OrderDto> _currentOrders = new();

    public OrdersControl()
    {
        InitializeComponent();
    }

    public OrdersControl(
        IOrderService orderService,
        ICsvExportService csvExportService,
        AppSession appSession,
        AppSettings? settings = null)
        : this()
    {
        _orderService = orderService;
        _csvExportService = csvExportService;
        _appSession = appSession;
        _settings = settings ?? new AppSettings();

        CoffeeTheme.ApplySubtleBorder(_filterPanel);
        CoffeeTheme.ApplySubtleBorder(_gridCard);
        CoffeeTheme.EnableDoubleBuffering(_grid);

        _dtStart.Value = DateTime.Today.AddDays(-7);
        _dtEnd.Value = DateTime.Today;
        _btnCancelOrder.Visible = _appSession.IsAdmin;

        _btnFilter.Click += async (_, _) => await LoadAsync();
        _btnDetail.Click += (_, _) => ShowSelectedOrderDetail();
        _btnCancelOrder.Click += async (_, _) => await CancelSelectedOrderAsync();
        _btnExport.Click += (_, _) => ExportCsv();
        _grid.CellDoubleClick += (_, _) => ShowSelectedOrderDetail();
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
            _currentOrders.Clear();
            _grid.Rows.Clear();
        }

        _btnCancelOrder.Visible = user.Role == UserRole.Admin;

        var filter = new OrderFilterRequest(
            DateOnly.FromDateTime(_dtStart.Value),
            DateOnly.FromDateTime(_dtEnd.Value),
            _txtSearch.Text,
            user.Role == UserRole.Staff ? user.Id : null);

        var orders = await _orderService.GetOrdersAsync(filter);
        if (IsDisposed || loadVersion != _loadVersion || profileVersion != _appSession.ProfileVersion) return;

        _currentOrders = orders.ToList();

        _grid.Rows.Clear();
        foreach (var o in _currentOrders)
        {
            var idx = _grid.Rows.Add(
                o.OrderCode,
                o.OrderDate.ToString("dd/MM/yyyy HH:mm"),
                o.StaffName,
                FormatHelper.PaymentLabel(o.PaymentMethod),
                string.IsNullOrEmpty(o.VoucherCode) ? "-" : $"{o.VoucherCode} (-{o.DiscountPercent:0.##}%)",
                FormatHelper.Currency(o.FinalAmount),
                FormatHelper.OrderStatusLabel(o.Status),
                o.CancelReason ?? string.Empty);

            if (o.Status == OrderStatus.Cancelled)
                _grid.Rows[idx].DefaultCellStyle.ForeColor = CoffeeTheme.DangerRed;
        }
    }

    private OrderDto? GetSelectedOrder()
    {
        if (_grid.CurrentRow is null) return null;
        var idx = _grid.CurrentRow.Index;
        return idx >= 0 && idx < _currentOrders.Count ? _currentOrders[idx] : null;
    }

    private void ShowSelectedOrderDetail()
    {
        var order = GetSelectedOrder();
        if (order is null) return;

        using var dlg = new OrderDetailDialog(order, _settings);
        dlg.ShowDialog(FindForm());
    }

    private async Task CancelSelectedOrderAsync()
    {
        var user = _appSession.CurrentUser;
        var order = GetSelectedOrder();
        if (user is null || order is null) return;

        if (order.Status == OrderStatus.Cancelled)
        {
            MessageBox.Show("Đơn hàng này đã bị hủy trước đó.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var reason = PromptHelper.ShowTextInput(
            FindForm()!,
            $"Hủy đơn {order.OrderCode}",
            "Nhập lý do hủy đơn (sẽ hoàn kho nguyên liệu tự động):",
            required: true);
        if (string.IsNullOrWhiteSpace(reason)) return;

        var res = await _orderService.CancelOrderAsync(order.Id, user.Id, reason);
        MessageBox.Show(res.Message, res.Success ? "Thành công" : "Lỗi", MessageBoxButtons.OK,
            res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

        if (res.Success)
            await LoadAsync();
    }

    private void ExportCsv()
    {
        using var sfd = new SaveFileDialog
        {
            Filter = "CSV file (*.csv)|*.csv",
            FileName = $"DonHang_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };
        if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;

        _csvExportService.ExportOrders(sfd.FileName, _currentOrders);
        MessageBox.Show("Xuất file CSV thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
