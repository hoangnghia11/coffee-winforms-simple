using CoffeeShop.Application.Common;
using CoffeeShop.WinForms.Helpers;
using CoffeeShop.WinForms.Theme;

namespace CoffeeShop.WinForms.Forms;

public partial class CustomerDisplayForm : Form
{
    private readonly AppSettings _settings = null!;

    private CancellationTokenSource? _qrCts;
    private IReadOnlyList<CustomerDisplayItem> _currentItems = Array.Empty<CustomerDisplayItem>();
    private bool _isFullscreen;

    public CustomerDisplayForm()
    {
        InitializeComponent();
    }

    public CustomerDisplayForm(AppSettings settings)
        : this()
    {
        _settings = settings;

        Text = $"Màn hình Khách hàng | {_settings.StoreName}";
        Size = new Size(960, 620);
        CoffeeTheme.EnableDoubleBuffering(this);
        CoffeeTheme.EnableDoubleBuffering(_leftPanel);
        CoffeeTheme.EnableDoubleBuffering(_rightPanel);
        CoffeeTheme.EnableDoubleBuffering(_cartBody);
        CoffeeTheme.ConfigureSafeSplitContainer(_split, 0.55, 280, 280);

        _picLogo.Image = ImageHelper.LoadLogo(120);

        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.F11)
            {
                ToggleFullscreen(!_isFullscreen);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape && _isFullscreen)
            {
                ToggleFullscreen(false);
                e.Handled = true;
            }
        };

        _successResetTimer.Tick += (_, _) =>
        {
            _successResetTimer.Stop();
            if (!IsDisposed)
            {
                ShowWelcome();
                UpdateCart(Array.Empty<CustomerDisplayItem>(), 0m, 0m, 0m);
            }
        };

        _cartBody.SizeChanged += (_, _) => ResizeCartRowWidths();

        ShowWelcome();
        UpdateCart(Array.Empty<CustomerDisplayItem>(), 0m, 0m, 0m);
    }

    public void PositionOnSecondaryScreenIfAvailable()
    {
        // Preserve explicit Manual location (e.g., off-screen automated UI tests)
        if (StartPosition == FormStartPosition.Manual)
            return;

        var secondary = Screen.AllScreens.FirstOrDefault(s => !s.Primary);
        if (secondary is null)
            return;

        StartPosition = FormStartPosition.Manual;
        Bounds = secondary.Bounds;
        WindowState = FormWindowState.Maximized;
        _isFullscreen = true;
    }

    public void ToggleFullscreen(bool enable)
    {
        _isFullscreen = enable;
        if (enable)
        {
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
        }
        else
        {
            FormBorderStyle = FormBorderStyle.Sizable;
            WindowState = FormWindowState.Normal;
        }
    }

    public void ShowWelcome()
    {
        _successResetTimer.Stop();
        CancelQrLoad();
        ClearQrImage();
        _picQr.Visible = false;
        _picLogo.Visible = true;

        _lblStateTitle.ForeColor = CoffeeTheme.Espresso;
        _lblStateTitle.Text = _settings.StoreName;
        _lblStateDetail.Text = $"\nXin chào quý khách!\nMời quý khách gọi món tại quầy.\n\n{_settings.WifiInfo}";
    }

    public void ShowTransferPayment(decimal amount, string? memo = null)
    {
        _successResetTimer.Stop();
        CancelQrLoad();
        ClearQrImage();

        _picLogo.Visible = false;
        _picQr.Visible = true;
        _lblStateTitle.ForeColor = CoffeeTheme.AccentBlue;
        _lblStateTitle.Text = "QUÉT MÃ THANH TOÁN";
        var effectiveMemo = string.IsNullOrWhiteSpace(memo)
            ? $"POS {DateTime.Now:HH}h{DateTime.Now:mm}"
            : memo.Trim();

        _lblStateDetail.Text =
            $"Đang tải mã VietQR...\n" +
            $"Ngân hàng: {_settings.BankCode}  |  STK: {_settings.BankAccountNo}\n" +
            $"Chủ TK: {_settings.BankAccountName}\n" +
            $"SỐ TIỀN: {FormatHelper.Currency(amount)}";

        var cts = new CancellationTokenSource();
        _qrCts = cts;
        _ = LoadCustomerQrAsync(amount, effectiveMemo, cts.Token);
    }

    private async Task LoadCustomerQrAsync(decimal amount, string memo, CancellationToken ct)
    {
        Image? qrImg = null;
        try
        {
            qrImg = await ImageHelper.LoadVietQrAsync(_settings, amount, memo, ct);
        }
        catch (OperationCanceledException)
        {
            qrImg?.Dispose();
            return;
        }
        catch
        {
            qrImg?.Dispose();
            qrImg = null;
        }

        void ApplyResult()
        {
            if (ct.IsCancellationRequested || IsDisposed || Disposing)
            {
                qrImg?.Dispose();
                return;
            }

            ClearQrImage();
            _picQr.Image = qrImg;
            _picQr.Visible = qrImg is not null;
            _lblStateTitle.Text = qrImg is not null ? "QUÉT MÃ THANH TOÁN" : "CHUYỂN KHOẢN";
            _lblStateDetail.Text =
                $"Ngân hàng: {_settings.BankCode}\n" +
                $"Số tài khoản: {_settings.BankAccountNo}\n" +
                $"Chủ tài khoản: {_settings.BankAccountName}\n\n" +
                $"SỐ TIỀN: {FormatHelper.Currency(amount)}";
        }

        if (ct.IsCancellationRequested || IsDisposed || Disposing)
        {
            qrImg?.Dispose();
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
                qrImg?.Dispose();
            }
        }
        else
        {
            ApplyResult();
        }
    }

    public void ShowPaymentSuccess()
    {
        CancelQrLoad();
        ClearQrImage();
        _picQr.Visible = false;
        _picLogo.Visible = true;

        _lblStateTitle.ForeColor = CoffeeTheme.AccentGreen;
        _lblStateTitle.Text = "THANH TOÁN THÀNH CÔNG!";
        _lblStateDetail.Text = "\nCảm ơn quý khách và hẹn gặp lại!";

        _successResetTimer.Stop();
        _successResetTimer.Start();
    }

    public void UpdateCart(IReadOnlyList<CustomerDisplayItem> items, decimal subtotal, decimal discount, decimal finalAmount)
    {
        _currentItems = items;
        RenderCustomerCart(items);

        _lblSubtotal.Text = $"Tạm tính: {FormatHelper.Currency(subtotal)}";
        _lblDiscount.Text = $"Giảm giá: -{FormatHelper.Currency(discount)}";
        _lblTotal.Text = $"TỔNG CỘNG: {FormatHelper.Currency(finalAmount)}";
    }

    private void RenderCustomerCart(IReadOnlyList<CustomerDisplayItem> items)
    {
        var rowWidth = Math.Max(220, _cartBody.ClientSize.Width - 22);
        var built = new List<Control>(Math.Max(1, items.Count));

        if (items.Count == 0)
        {
            built.Add(new Label
            {
                Text = "\n\nChưa có món nào được chọn.\nMời quý khách gọi món.",
                Font = CoffeeTheme.BodyFont,
                ForeColor = CoffeeTheme.TextMuted,
                Size = new Size(rowWidth, 120),
                TextAlign = ContentAlignment.MiddleCenter
            });
        }
        else
        {
            foreach (var item in items)
            {
                var card = new Panel
                {
                    Size = new Size(rowWidth, 68),
                    BackColor = CoffeeTheme.Surface,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(0, 0, 0, 6),
                    Padding = new Padding(8, 6, 10, 6)
                };

                var pic = new PictureBox
                {
                    Size = new Size(48, 48),
                    Location = new Point(8, 9),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = ImageHelper.LoadProductImage(item.ImagePath, item.Name, 96),
                    BackColor = CoffeeTheme.Cream
                };

                var lblTotal = new Label
                {
                    Text = FormatHelper.Currency(item.LineTotal),
                    Font = CoffeeTheme.BodyBoldFont,
                    ForeColor = CoffeeTheme.Espresso,
                    Dock = DockStyle.Right,
                    Width = 98,
                    TextAlign = ContentAlignment.MiddleRight
                };

                var textHost = new Panel
                {
                    Location = new Point(64, 6),
                    Size = new Size(Math.Max(80, rowWidth - 174), 54)
                };

                var lblName = new Label
                {
                    Text = item.Name,
                    Font = CoffeeTheme.BodyBoldFont,
                    ForeColor = CoffeeTheme.TextPrimary,
                    Dock = DockStyle.Top,
                    Height = 20,
                    AutoEllipsis = true
                };

                var metaText = string.IsNullOrWhiteSpace(item.Note)
                    ? $"{item.Quantity} x {item.UnitPrice:N0} đ"
                    : $"{item.Quantity} x {item.UnitPrice:N0} đ  •  {item.Note}";

                var lblMeta = new Label
                {
                    Text = metaText,
                    Font = CoffeeTheme.SmallFont,
                    ForeColor = string.IsNullOrWhiteSpace(item.Note) ? CoffeeTheme.TextMuted : CoffeeTheme.AccentBlue,
                    Dock = DockStyle.Fill,
                    AutoEllipsis = true
                };

                textHost.Controls.Add(lblMeta);
                textHost.Controls.Add(lblName);

                card.Controls.Add(textHost);
                card.Controls.Add(pic);
                card.Controls.Add(lblTotal);
                built.Add(card);
            }
        }

        CoffeeTheme.SuspendDrawing(_cartBody);
        _cartBody.SuspendLayout();
        try
        {
            DisposeCartControls();
            _cartBody.Controls.AddRange(built.ToArray());
        }
        finally
        {
            _cartBody.ResumeLayout();
            CoffeeTheme.ResumeDrawing(_cartBody);
        }
    }

    private void ResizeCartRowWidths()
    {
        if (_cartBody.IsDisposed || _cartBody.Controls.Count == 0)
            return;

        var rowWidth = Math.Max(220, _cartBody.ClientSize.Width - 22);
        _cartBody.SuspendLayout();
        foreach (Control c in _cartBody.Controls)
        {
            if (c.Width != rowWidth)
                c.Width = rowWidth;
        }
        _cartBody.ResumeLayout();
    }

    private void DisposeCartControls()
    {
        foreach (var c in _cartBody.Controls.Cast<Control>().ToArray())
        {
            foreach (Control child in c.Controls)
            {
                if (child is PictureBox pb && pb.Image is not null)
                {
                    var img = pb.Image;
                    pb.Image = null;
                    img.Dispose();
                }
            }
            c.Dispose();
        }
        _cartBody.Controls.Clear();
    }

    private void CancelQrLoad()
    {
        if (_qrCts is not null)
        {
            _qrCts.Cancel();
            _qrCts.Dispose();
            _qrCts = null;
        }
    }

    private void ClearQrImage()
    {
        if (_picQr.Image is not null)
        {
            var img = _picQr.Image;
            _picQr.Image = null;
            img.Dispose();
        }
    }

    partial void DisposeCustomResources()
    {
        _successResetTimer.Stop();
        CancelQrLoad();
        ClearQrImage();
        if (_picLogo.Image is not null)
        {
            var logo = _picLogo.Image;
            _picLogo.Image = null;
            logo.Dispose();
        }
        DisposeCartControls();
    }
}

public record CustomerDisplayItem(string Name, int Quantity, decimal UnitPrice, string? Note, string? ImagePath = null)
{
    public decimal LineTotal => UnitPrice * Quantity;
}
