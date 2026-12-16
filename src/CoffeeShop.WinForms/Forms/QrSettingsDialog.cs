using CoffeeShop.Application.Common;
using CoffeeShop.WinForms.Helpers;
using CoffeeShop.WinForms.Theme;

namespace CoffeeShop.WinForms.Forms;

public class QrSettingsDialog : Form
{
    private readonly AppSettings _settings;
    private readonly string? _configPath;

    private readonly ComboBox _cboBankCode = new();
    private readonly TextBox _txtAccountNo = new();
    private readonly TextBox _txtAccountName = new();
    private readonly TextBox _txtCustomQrPath = new();
    private readonly PictureBox _picPreview = new();
    private readonly Label _lblStatus = new();
    private CancellationTokenSource? _previewCts;

    private static readonly string[] CommonBanks =
    [
        "MB", "VCB", "TCB", "ACB", "BIDV", "ICB", "VPB", "TPB", "VIB", "MSB", "OCB", "SHB", "AGRIBANK", "SACOMBANK"
    ];

    public QrSettingsDialog(AppSettings settings, string? configPath = null)
    {
        _settings = settings;
        _configPath = configPath;

        Text = "Cài đặt mã QR chuyển khoản";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(640, 390);
        BackColor = CoffeeTheme.Surface;
        Font = CoffeeTheme.BodyFont;

        var lblBank = new Label
        {
            Text = "Ngân hàng (mã VietQR):",
            Font = CoffeeTheme.BodyBoldFont,
            Location = new Point(24, 22),
            Size = new Size(340, 20)
        };
        _cboBankCode.Location = new Point(24, 46);
        _cboBankCode.Size = new Size(340, 28);
        _cboBankCode.DropDownStyle = ComboBoxStyle.DropDown;
        _cboBankCode.Items.AddRange(CommonBanks);
        _cboBankCode.Text = _settings.BankCode;

        var lblAccNo = new Label
        {
            Text = "Số tài khoản:",
            Font = CoffeeTheme.BodyBoldFont,
            Location = new Point(24, 86),
            Size = new Size(340, 20)
        };
        _txtAccountNo.Location = new Point(24, 110);
        _txtAccountNo.Size = new Size(340, 28);
        _txtAccountNo.Text = _settings.BankAccountNo;

        var lblAccName = new Label
        {
            Text = "Tên chủ tài khoản:",
            Font = CoffeeTheme.BodyBoldFont,
            Location = new Point(24, 150),
            Size = new Size(340, 20)
        };
        _txtAccountName.Location = new Point(24, 174);
        _txtAccountName.Size = new Size(340, 28);
        _txtAccountName.Text = _settings.BankAccountName;

        var lblCustomQr = new Label
        {
            Text = "Ảnh QR riêng (tùy chọn — trống = dùng VietQR):",
            Font = CoffeeTheme.BodyBoldFont,
            Location = new Point(24, 214),
            Size = new Size(340, 20)
        };
        _txtCustomQrPath.Location = new Point(24, 238);
        _txtCustomQrPath.Size = new Size(340, 28);
        _txtCustomQrPath.ReadOnly = true;
        _txtCustomQrPath.Text = _settings.CustomQrImagePath ?? string.Empty;

        var btnChooseImg = CoffeeTheme.CreateSecondaryButton("Chọn ảnh QR...", 128, 32);
        btnChooseImg.Location = new Point(24, 274);
        btnChooseImg.Click += async (_, _) =>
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

        var btnClearImg = CoffeeTheme.CreateSecondaryButton("Dùng VietQR", 112, 32);
        btnClearImg.Location = new Point(160, 274);
        btnClearImg.Click += async (_, _) =>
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

        var btnRefreshPreview = CoffeeTheme.CreateSecondaryButton("Xem trước", 86, 32);
        btnRefreshPreview.Location = new Point(278, 274);
        btnRefreshPreview.Click += async (_, _) =>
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

        // Right preview panel
        var previewFrame = new Panel
        {
            Location = new Point(392, 24),
            Size = new Size(224, 248),
            BackColor = CoffeeTheme.Cream,
            Padding = new Padding(8)
        };
        CoffeeTheme.ApplySubtleBorder(previewFrame);

        _picPreview.Dock = DockStyle.Fill;
        _picPreview.SizeMode = PictureBoxSizeMode.Zoom;
        _picPreview.BackColor = CoffeeTheme.Cream;
        previewFrame.Controls.Add(_picPreview);

        _lblStatus.Location = new Point(392, 278);
        _lblStatus.Size = new Size(224, 44);
        _lblStatus.Font = CoffeeTheme.SmallFont;
        _lblStatus.ForeColor = CoffeeTheme.TextMuted;
        _lblStatus.TextAlign = ContentAlignment.TopCenter;

        // Bottom actions
        var btnCancel = CoffeeTheme.CreateSecondaryButton("Hủy", 100, 38);
        btnCancel.Location = new Point(392, 330);
        btnCancel.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        var btnSave = CoffeeTheme.CreatePrimaryButton("Lưu cấu hình", 116, 38);
        btnSave.Location = new Point(500, 330);
        btnSave.Click += (_, _) => SaveSettings();

        Controls.AddRange(new Control[]
        {
            lblBank, _cboBankCode,
            lblAccNo, _txtAccountNo,
            lblAccName, _txtAccountName,
            lblCustomQr, _txtCustomQrPath,
            btnChooseImg, btnClearImg, btnRefreshPreview,
            previewFrame, _lblStatus,
            btnCancel, btnSave
        });

        AcceptButton = btnSave;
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

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            CancelPreview();
            var old = _picPreview.Image;
            _picPreview.Image = null;
            old?.Dispose();
        }
        base.Dispose(disposing);
    }
}
