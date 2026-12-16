using CoffeeShop.Application.Common;
using CoffeeShop.Application.DTOs;
using CoffeeShop.Domain.Enums;
using CoffeeShop.WinForms.Helpers;
using CoffeeShop.WinForms.Theme;

namespace CoffeeShop.WinForms.Forms;

public partial class OrderDetailDialog : Form
{
    public OrderDetailDialog()
    {
        InitializeComponent();
    }

    public OrderDetailDialog(OrderDto order, AppSettings? settings = null) : this()
    {
        var effectiveSettings = settings ?? new AppSettings();
        CoffeeTheme.EnableDoubleBuffering(_grid);

        Text = $"Chi tiết đơn hàng {order.OrderCode}";

        var statusLine = order.Status == OrderStatus.Cancelled
            ? $"Trạng thái: ĐÃ HỦY ({order.CancelledAt:dd/MM/yyyy HH:mm} bởi {order.CancelledByName}) - Lý do: {order.CancelReason}"
            : "Trạng thái: ĐÃ THANH TOÁN";

        _lblInfo.Text =
            $"Mã đơn: {order.OrderCode}   |   Thời gian: {order.OrderDate:dd/MM/yyyy HH:mm:ss}\n" +
            $"Thu ngân: {order.StaffName}   |   Phương thức: {FormatHelper.PaymentLabel(order.PaymentMethod)}\n" +
            $"Voucher: {(string.IsNullOrEmpty(order.VoucherCode) ? "Không" : $"{order.VoucherCode} ({order.DiscountPercent:0.##}%)")}\n" +
            statusLine;

        foreach (var item in order.Items)
        {
            _grid.Rows.Add(
                item.ProductName,
                item.Quantity,
                FormatHelper.Currency(item.UnitPrice),
                FormatHelper.Currency(item.LineTotal),
                item.Note ?? string.Empty);
        }

        _lblTotals.Text = $"Tạm tính: {FormatHelper.Currency(order.Subtotal)}  |  Giảm: -{FormatHelper.Currency(order.DiscountAmount)}  |  THỰC THU: {FormatHelper.Currency(order.FinalAmount)}";

        _btnPrint.Click += (_, _) => ReceiptPrintHelper.PrintReceipt(this, order, effectiveSettings);
        _btnClose.Click += (_, _) => Close();
    }
}
