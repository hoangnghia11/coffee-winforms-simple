using System.Text;
using CoffeeShop.Application.Common;
using CoffeeShop.Application.DTOs;
using CoffeeShop.WinForms.Helpers;

namespace CoffeeShop.WinForms.Forms;

public partial class ReceiptDialog : Form
{
    private readonly OrderDto _order = null!;
    private readonly AppSettings _settings = null!;

    public ReceiptDialog()
    {
        InitializeComponent();
    }

    public ReceiptDialog(OrderDto order, AppSettings settings) : this()
    {
        _order = order;
        _settings = settings;

        Text = $"Hóa đơn {order.OrderCode}";

        var sb = new StringBuilder();
        sb.AppendLine($"         {settings.StoreName.ToUpperInvariant()}");
        sb.AppendLine($"      {settings.StoreAddress}");
        sb.AppendLine("==========================================");
        sb.AppendLine($"Mã hóa đơn : {order.OrderCode}");
        sb.AppendLine($"Thời gian  : {order.OrderDate:dd/MM/yyyy HH:mm:ss}");
        sb.AppendLine($"Thu ngân   : {order.StaffName}");
        sb.AppendLine($"Thanh toán : {FormatHelper.PaymentLabel(order.PaymentMethod)}");
        sb.AppendLine("------------------------------------------");
        foreach (var item in order.Items)
        {
            sb.AppendLine($"{item.ProductName}");
            sb.AppendLine($"  {item.Quantity} x {item.UnitPrice:N0}đ = {item.LineTotal:N0}đ");
            if (!string.IsNullOrWhiteSpace(item.Note))
                sb.AppendLine($"  Ghi chú: {item.Note}");
        }
        sb.AppendLine("------------------------------------------");
        sb.AppendLine($"Tạm tính   : {FormatHelper.Currency(order.Subtotal)}");
        if (order.DiscountPercent > 0)
            sb.AppendLine($"Giảm ({order.VoucherCode} {order.DiscountPercent:0.##}%): -{FormatHelper.Currency(order.DiscountAmount)}");
        sb.AppendLine($"THÀNH TIỀN : {FormatHelper.Currency(order.FinalAmount)}");
        sb.AppendLine("==========================================");
        sb.AppendLine($"   {settings.WifiInfo}");
        sb.AppendLine("     Cảm ơn quý khách & Hẹn gặp lại!");

        _txtReceipt.Text = sb.ToString();

        _btnPrint.Click += (_, _) => ReceiptPrintHelper.PrintReceipt(this, _order, _settings);
        _btnPreview.Click += (_, _) => ReceiptPrintHelper.ShowReceiptPreview(this, _order, _settings);
        _btnSticker.Click += (_, _) => ReceiptPrintHelper.PrintStickers(this, _order);
        _btnClose.Click += (_, _) => Close();
    }
}
