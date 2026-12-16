using CoffeeShop.Application.Common;
using CoffeeShop.WinForms.Helpers;
using CoffeeShop.WinForms.Theme;

namespace CoffeeShop.WinForms.Forms;

public partial class QrSettingsDialog : Form
{
    private readonly AppSettings _settings = null!;
    private readonly string? _configPath;
    private CancellationTokenSource? _previewCts;

    private static readonly string[] CommonBanks =
    [
        "MB", "VCB", "TCB", "ACB", "BIDV", "ICB", "VPB", "TPB", "VIB", "MSB", "OCB", "SHB", "AGRIBANK", "SACOMBANK"
    ];

    public QrSettingsDialog()
    {
        InitializeComponent();
    }

    public QrSettingsDialog(AppSettings settings, string? configPath = null)
        : this()
    {
        _settings = settings;
        _configPath = configPath;

        CoffeeTheme.ApplySubtleBorder(_previewFrame);

        _cboBankCode.Items.AddRange(CommonBanks);
        _cboBankCode.Text = _settings.BankCode;
        _txtAccountNo.Text = _settings.BankAccountNo;
        _txtAccountName.Text = _settings.BankAccountName;
        _txtCustomQrPath.Text = _settings.CustomQrImagePath ?? string.Empty;

        _btnChooseImg.Click += async (_, _) =>
        {
            try
            {
                await ChooseCustomQrImageAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Không thể chọn ảnh QR: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };

        _btnClearImg.Click += async (_, _) =>
        {
            try
            {
                _txtCustomQrPath.Text = string.Empty;
                await LoadPreviewAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Không thể tải xem trước VietQR: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };

        _btnRefreshPreview.Click += async (_, _) =>
        {
            try
            {
                await LoadPreviewAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Không thể tải xem trước mã QR: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };

        _btnCancel.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        _btnSave.Click += (_, _) => SaveSettings();

        Shown += async (_, _) =>
        {
            try
            {
                await LoadPreviewAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Không thể tải xem trước mã QR: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };
    }

    private AppSettings BuildDraftSettings() => new()
    {
        RegisterId = _settings.RegisterId,
        EnforceStaffSchedule = _settings.EnforceStaffSchedule,
        StoreName = _settings.StoreName,
        StoreAddress = _settings.StoreAddress,
        WifiInfo = _settings.WifiInfo,
        BankCode = _cboBankCode.Text.Trim().ToUpperInvariant(),
        BankAccountNo = _txtAccountNo.Text.Trim(),
        BankAccountName = _txtAccountName.Text.Trim(),
        CustomQrImagePath = string.IsNullOrWhiteSpace(_txtCustomQrPath.Text) ? null : _txtCustomQrPath.Text.Trim()
    };

    private async Task ChooseCustomQrImageAsync()
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Chọn ảnh mã QR chuyển khoản",
            Filter = "Ảnh (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp"
        };
        if (ofd.ShowDialog(this) != DialogResult.OK)
            return;

        var copied = ImageHelper.CopyQrImageToAssets(ofd.FileName);
        if (string.IsNullOrEmpty(copied))
        {
            MessageBox.Show("Không thể đọc tệp ảnh đã chọn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _txtCustomQrPath.Text = copied;
        await LoadPreviewAsync();
    }

    private async Task LoadPreviewAsync()
    {
        CancelPreview();
        _previewCts = new CancellationTokenSource();
        var ct = _previewCts.Token;

        var draft = BuildDraftSettings();
        var useCustom = !string.IsNullOrWhiteSpace(draft.CustomQrImagePath);
        _lblStatus.Text = useCustom
            ? "Đang tải ảnh QR tùy chỉnh..."
            : "Đang tải mã VietQR...";

        Image? img;
        try
        {
            img = useCustom
                ? await Task.Run(() => ImageHelper.LoadCustomQrImage(draft.CustomQrImagePath), ct)
                : await ImageHelper.LoadVietQrAsync(draft, 50000m, "TEST QR", ct);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (ct.IsCancellationRequested || IsDisposed || Disposing)
        {
            img?.Dispose();
            return;
        }

        var old = _picPreview.Image;
        _picPreview.Image = img;
        old?.Dispose();

        _lblStatus.Text = img is not null
            ? (useCustom ? "Đang dùng ảnh QR riêng" : "VietQR động (mẫu 50,000 đ)")
            : (useCustom
                ? "Không thể tải ảnh QR riêng. Vui lòng chọn lại tệp ảnh hợp lệ."
                : "Không tải được mã QR. Kiểm tra mã ngân hàng / số TK.");
    }

    private void SaveSettings()
    {
        var draft = BuildDraftSettings();

        if (draft.CustomQrImagePath is null &&
            (string.IsNullOrWhiteSpace(draft.BankCode) || string.IsNullOrWhiteSpace(draft.BankAccountNo)))
        {
            MessageBox.Show(
                "Vui lòng nhập mã ngân hàng và số tài khoản, hoặc chọn ảnh QR riêng.",
                "Thiếu thông tin",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        try
        {
            AppSettingsStore.SaveQrSettings(draft, _configPath);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể lưu cấu hình vào appsettings.json: {ex.Message}", "Lỗi lưu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _settings.BankCode = draft.BankCode;
        _settings.BankAccountNo = draft.BankAccountNo;
        _settings.BankAccountName = draft.BankAccountName;
        _settings.CustomQrImagePath = draft.CustomQrImagePath;

        DialogResult = DialogResult.OK;
        Close();
    }

    private void CancelPreview()
    {
        _previewCts?.Cancel();
        _previewCts?.Dispose();
        _previewCts = null;
    }

    partial void DisposeCustomResources()
    {
        CancelPreview();
        var old = _picPreview.Image;
        _picPreview.Image = null;
        old?.Dispose();
    }
}
