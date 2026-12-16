using CoffeeShop.Application.Common;
using CoffeeShop.Application.Interfaces;
using CoffeeShop.WinForms.Helpers;
using CoffeeShop.WinForms.Theme;

namespace CoffeeShop.WinForms.Forms;

public class LoginForm : Form
{
    private readonly IAuthService _authService;
    private readonly AppSession _appSession;
    private readonly AppSettings _settings;
    private readonly bool _addProfile;

    private readonly PictureBox _picLogo = new();
    private readonly TextBox _txtUsername = new();
    private readonly TextBox _txtPassword = new();
    private readonly Label _lblError = new();
    private readonly Button _btnLogin;

    public LoginForm(IAuthService authService, AppSession appSession, AppSettings settings, bool addProfile = false)
    {
        _authService = authService;
        _appSession = appSession;
        _settings = settings;
        _addProfile = addProfile;

        Text = addProfile ? "Thêm tài khoản" : $"Đăng nhập | {_settings.StoreName}";
        StartPosition = addProfile ? FormStartPosition.CenterParent : FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        ClientSize = new Size(380, 420);
        BackColor = CoffeeTheme.Surface;
        Font = CoffeeTheme.BodyFont;

        _picLogo.Size = new Size(64, 64);
        _picLogo.Location = new Point(158, 22);
        _picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        _picLogo.Image = ImageHelper.LoadLogo(64);

        var lblTitle = new Label
        {
            Text = _settings.StoreName.ToUpperInvariant(),
            Font = CoffeeTheme.TitleFont,
            ForeColor = CoffeeTheme.Espresso,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(20, 92),
            Size = new Size(340, 32)
        };

        var lblSubtitle = new Label
        {
            Text = "Hệ thống quản lý quán cà phê",
            Font = CoffeeTheme.SmallFont,
            ForeColor = CoffeeTheme.TextMuted,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(20, 124),
            Size = new Size(340, 20),
            UseMnemonic = false
        };

        var lblUser = new Label
        {
            Text = "Tên đăng nhập",
            Font = CoffeeTheme.BodyBoldFont,
            ForeColor = CoffeeTheme.TextPrimary,
            Location = new Point(30, 158),
            Size = new Size(320, 20)
        };

        _txtUsername.Location = new Point(30, 181);
        _txtUsername.Size = new Size(320, 30);
        _txtUsername.Font = new Font("Segoe UI", 10.5F);

        var lblPass = new Label
        {
            Text = "Mật khẩu",
            Font = CoffeeTheme.BodyBoldFont,
            ForeColor = CoffeeTheme.TextPrimary,
            Location = new Point(30, 221),
            Size = new Size(320, 20)
        };

        _txtPassword.Location = new Point(30, 244);
        _txtPassword.Size = new Size(320, 30);
        _txtPassword.Font = new Font("Segoe UI", 10.5F);
        _txtPassword.UseSystemPasswordChar = true;

        _lblError.Location = new Point(30, 280);
        _lblError.Size = new Size(320, 34);
        _lblError.ForeColor = CoffeeTheme.DangerRed;
        _lblError.Font = CoffeeTheme.SmallFont;
        _lblError.TextAlign = ContentAlignment.MiddleCenter;

        _btnLogin = CoffeeTheme.CreatePrimaryButton("Đăng nhập", 320, 42);
        _btnLogin.Location = new Point(30, 320);
        _btnLogin.Click += async (_, _) => await AttemptLoginAsync();

        var lblHint = new Label
        {
            Text = addProfile && appSession.CurrentUser is { } current
                ? $"Vai trò cần đăng nhập: {FormatHelper.RoleLabel(current.Role)}"
                : "Tài khoản mặc định: admin / staff / thukho  |  MK: 123456",
            Font = new Font("Segoe UI", 8F),
            ForeColor = CoffeeTheme.TextMuted,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(16, 378),
            Size = new Size(348, 24)
        };

        Controls.AddRange(new Control[]
        {
            _picLogo, lblTitle, lblSubtitle,
            lblUser, _txtUsername,
            lblPass, _txtPassword,
            _lblError, _btnLogin, lblHint
        });
        AcceptButton = _btnLogin;
    }

    private async Task AttemptLoginAsync()
    {
        if (!_btnLogin.Enabled) return;

        var profileVersion = _appSession.ProfileVersion;
        _lblError.Text = string.Empty;
        _btnLogin.Enabled = false;
        _btnLogin.Text = "Đang kiểm tra...";

        try
        {
            var result = await _authService.LoginAsync(_txtUsername.Text, _txtPassword.Text);
            if (IsDisposed || _appSession.ProfileVersion != profileVersion) return;

            if (!result.Success || result.User is null)
            {
                _lblError.Text = result.Message;
                _txtPassword.SelectAll();
                _txtPassword.Focus();
                return;
            }

            if (_addProfile)
            {
                if (!_appSession.TryAddUser(result.User))
                {
                    _lblError.Text = "Chọn tài khoản cùng vai trò và chưa đăng nhập trên máy này.";
                    return;
                }
            }
            else
            {
                _appSession.SetUser(result.User);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                _lblError.Text = $"Lỗi kết nối dữ liệu: {ex.Message}";
        }
        finally
        {
            if (!IsDisposed)
            {
                _btnLogin.Enabled = true;
                _btnLogin.Text = "Đăng nhập";
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && _picLogo.Image is not null)
        {
            var img = _picLogo.Image;
            _picLogo.Image = null;
            img.Dispose();
        }
        base.Dispose(disposing);
    }
}
