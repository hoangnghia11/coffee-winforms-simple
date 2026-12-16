using CoffeeShop.Application.DTOs;
using CoffeeShop.Application.Interfaces;
using CoffeeShop.WinForms.Helpers;
using CoffeeShop.WinForms.Theme;

namespace CoffeeShop.WinForms.Forms;

public partial class EndShiftDialog : Form
{
    private readonly IShiftService _shiftService = null!;
    private readonly int _userId;
    private readonly EndShiftSummaryDto _summary = null!;

    public EndShiftDialog()
    {
        InitializeComponent();
    }

    public EndShiftDialog(IShiftService shiftService, int userId, EndShiftSummaryDto summary)
        : this()
    {
        _shiftService = shiftService;
        _userId = userId;
        _summary = summary;

        Text = $"Chốt ca #{summary.SessionId}";
        CoffeeTheme.ApplySubtleBorder(_infoBox);

        _lblSummary.Text =
            $"Giờ vào ca: {summary.StartTime:dd/MM/yyyy HH:mm} ({summary.OrderCount} đơn)\n" +
            $"Tiền đầu ca: {FormatHelper.Currency(summary.StartCash)}\n" +
            $"Doanh thu tiền mặt: {FormatHelper.Currency(summary.CashSales)}\n" +
            $"Doanh thu chuyển khoản: {FormatHelper.Currency(summary.TransferSales)}\n" +
            $"Admin đã rút trong ca: {FormatHelper.Currency(summary.CashWithdrawn)}\n" +
            $"Tiền mặt kỳ vọng trong két: {FormatHelper.Currency(summary.ExpectedCash)}";

        _numEndCash.Value = Math.Clamp(summary.ExpectedCash, _numEndCash.Minimum, _numEndCash.Maximum);
        _numEndCash.ValueChanged += (_, _) => UpdateVarianceLabel();
        _numEndCash.TextChanged += (_, _) => UpdateVarianceLabel();
        _numEndCash.KeyUp += (_, _) => UpdateVarianceLabel();
        UpdateVarianceLabel();

        _btnCancel.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };
        _btnConfirm.Click += async (_, _) => await ConfirmEndAsync();
    }

    private void UpdateVarianceLabel()
    {
        var diff = PaymentDialog.ParseLiveNumericText(_numEndCash.Text) - _summary.ExpectedCash;
        if (diff == 0)
        {
            _lblVariance.ForeColor = CoffeeTheme.AccentGreen;
            _lblVariance.Text = "Chênh lệch két: Khớp (0 đ)";
        }
        else if (diff > 0)
        {
            _lblVariance.ForeColor = CoffeeTheme.AccentBlue;
            _lblVariance.Text = $"Chênh lệch két: Dư +{FormatHelper.Currency(diff)}";
        }
        else
        {
            _lblVariance.ForeColor = CoffeeTheme.DangerRed;
            _lblVariance.Text = $"Chênh lệch két: Thiếu {FormatHelper.Currency(diff)}";
        }
    }

    private async Task ConfirmEndAsync()
    {
        if (!PaymentDialog.TryParseLiveNumericText(_numEndCash.Text, out var endCash))
        {
            MessageBox.Show(
                "Vui lòng nhập số tiền mặt thực tế hợp lệ.",
                "Dữ liệu không hợp lệ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            _numEndCash.Focus();
            return;
        }

        if (endCash >= _numEndCash.Minimum && endCash <= _numEndCash.Maximum && _numEndCash.Value != endCash)
            _numEndCash.Value = endCash;

        _btnConfirm.Enabled = false;
        try
        {
            var res = await _shiftService.EndShiftAsync(_userId, endCash, _txtNote.Text, _summary.SessionId);
            if (IsDisposed) return;
            if (!res.Success)
            {
                MessageBox.Show(res.Message, "Lỗi chốt ca", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(res.Message, "Chốt ca thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                MessageBox.Show(ex.Message, "Lỗi chốt ca", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed) _btnConfirm.Enabled = true;
        }
    }
}
