using System.Globalization;
using CoffeeShop.Application.Common;
using CoffeeShop.Domain.Enums;
using CoffeeShop.WinForms.Helpers;
using CoffeeShop.WinForms.Theme;

namespace CoffeeShop.WinForms.Forms;

public partial class PaymentDialog : Form
{
    private readonly decimal _finalAmount;
    private readonly AppSettings _settings = null!;
    private CancellationTokenSource? _qrCts;

    public PaymentMethod SelectedMethod { get; private set; } = PaymentMethod.Cash;

    public PaymentDialog()
    {
        InitializeComponent();
    }

    public PaymentDialog(decimal finalAmount, AppSettings settings, Action<PaymentMethod>? onMethodChanged = null)
        : this()
    {
        _finalAmount = finalAmount;
        _settings = settings;

        _lblTotal.Text = $"TỔNG CẦN THANH TOÁN: {FormatHelper.Currency(_finalAmount)}";

        CoffeeTheme.ApplySubtleBorder(_cashPanel);
        CoffeeTheme.ApplySubtleBorder(_transferPanel);
        CoffeeTheme.ApplySubtleBorder(_picQr);

        _rbCash.CheckedChanged += (_, _) =>
        {
            if (!_rbCash.Checked) return;
            SelectedMethod = PaymentMethod.Cash;
            _cashPanel.Visible = true;
            _transferPanel.Visible = false;
            CancelQrLoad();
            onMethodChanged?.Invoke(PaymentMethod.Cash);
        };
        _rbTransfer.CheckedChanged += async (_, _) =>
        {
            if (!_rbTransfer.Checked) return;
            SelectedMethod = PaymentMethod.Transfer;
            _cashPanel.Visible = false;
            _transferPanel.Visible = true;
            onMethodChanged?.Invoke(PaymentMethod.Transfer);
            try
            {
                await EnsureQrLoadedAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                    _lblTransferInfo.Text = FormatTransferDetails($"Không tải được QR: {ex.Message}");
            }
        };

        _numReceived.Value = Math.Clamp(_finalAmount, _numReceived.Minimum, _numReceived.Maximum);
        _numReceived.ValueChanged += (_, _) => UpdateChange();
        _numReceived.TextChanged += (_, _) => UpdateChange();
        _numReceived.KeyUp += (_, _) => UpdateChange();

        foreach (var amt in new[] { _finalAmount, 50000m, 100000m, 200000m, 500000m }.Distinct())
        {
            var btnQ = CoffeeTheme.CreateSecondaryButton(amt == _finalAmount ? "Vừa đủ" : $"{amt / 1000:N0}k", 74, 32);
            btnQ.Margin = new Padding(2);
            btnQ.Click += (_, _) => _numReceived.Value = Math.Clamp(amt, _numReceived.Minimum, _numReceived.Maximum);
            _quickFlow.Controls.Add(btnQ);
        }

        UpdateChange();
        _lblTransferInfo.Text = FormatTransferDetails("Đang tải mã VietQR...");

        _btnCancel.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        _btnPay.Click += (_, _) =>
        {
            if (SelectedMethod == PaymentMethod.Cash &&
                (!TryParseLiveNumericText(_numReceived.Text, out var received) || received < _finalAmount))
            {
                MessageBox.Show("Số tiền khách đưa không hợp lệ hoặc chưa đủ!", "Thiếu tiền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        };
    }

    private string FormatTransferDetails(string statusLine) =>
        $"THÔNG TIN CHUYỂN KHOẢN\n\n" +
        $"Ngân hàng: {_settings.BankCode}\n" +
        $"Số TK: {_settings.BankAccountNo}\n" +
        $"Chủ TK: {_settings.BankAccountName}\n" +
        $"Số tiền: {FormatHelper.Currency(_finalAmount)}\n\n" +
        $"{statusLine}";

    private async Task EnsureQrLoadedAsync()
    {
        if (_qrCts is not null || _picQr.Image is not null)
            return;

        _lblTransferInfo.Text = FormatTransferDetails("Đang tải mã VietQR...");
        var cts = new CancellationTokenSource();
        _qrCts = cts;
        var ct = cts.Token;

        Image? img = null;
        try
        {
            img = await ImageHelper.LoadVietQrAsync(_settings, _finalAmount, $"POS {DateTime.Now:HH}h{DateTime.Now:mm}", ct);
        }
        catch (OperationCanceledException)
        {
            img?.Dispose();
            return;
        }
        catch
        {
            img?.Dispose();
            img = null;
        }

        void ApplyResult()
        {
            if (ct.IsCancellationRequested || IsDisposed || Disposing)
            {
                img?.Dispose();
                return;
            }

            if (ReferenceEquals(_qrCts, cts))
            {
                _qrCts.Dispose();
                _qrCts = null;
            }

            var old = _picQr.Image;
            _picQr.Image = img;
            old?.Dispose();

            _lblTransferInfo.Text = FormatTransferDetails(img is not null
                ? "Quét QR và kiểm tra đã nhận tiền trước khi xác nhận."
                : "Không tải được QR. Vui lòng kiểm tra chuyển khoản theo số tài khoản.");
        }

        if (ct.IsCancellationRequested || IsDisposed || Disposing)
        {
            img?.Dispose();
            return;
        }

        if (InvokeRequired)
        {
            try
            {
                BeginInvoke(ApplyResult);
            }
            catch
            {
                img?.Dispose();
            }
        }
        else
        {
            ApplyResult();
        }
    }

    private void CancelQrLoad()
    {
        _qrCts?.Cancel();
        _qrCts?.Dispose();
        _qrCts = null;
    }

    internal static bool TryParseLiveNumericText(string? text, out decimal value)
    {
        value = 0m;
        if (string.IsNullOrWhiteSpace(text))
            return false;

        var cleaned = new string(text.Where(c => !char.IsWhiteSpace(c) && c is not ('đ' or 'Đ' or '₫')).ToArray());
        if (cleaned.Length == 0 ||
            cleaned.Contains('-') ||
            cleaned.Contains(CultureInfo.CurrentCulture.NumberFormat.NegativeSign, StringComparison.Ordinal))
        {
            return false;
        }

        if (!decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.CurrentCulture, out var parsed) || parsed < 0m)
            return false;

        value = parsed;
        return true;
    }

    internal static decimal ParseLiveNumericText(string? text) =>
        TryParseLiveNumericText(text, out var value) ? value : 0m;

    private decimal GetLiveReceivedAmount() => ParseLiveNumericText(_numReceived.Text);

    private void UpdateChange()
    {
        var change = GetLiveReceivedAmount() - _finalAmount;
        if (change >= 0)
        {
            _lblChange.ForeColor = CoffeeTheme.AccentGreen;
            _lblChange.Text = $"Tiền thối lại khách: {FormatHelper.Currency(change)}";
        }
        else
        {
            _lblChange.ForeColor = CoffeeTheme.DangerRed;
            _lblChange.Text = $"Còn thiếu: {FormatHelper.Currency(Math.Abs(change))}";
        }
    }

    partial void DisposeCustomResources()
    {
        CancelQrLoad();
        if (_picQr.Image is not null)
        {
            var img = _picQr.Image;
            _picQr.Image = null;
            img.Dispose();
        }
    }
}
