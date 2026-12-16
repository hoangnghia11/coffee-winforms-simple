using CoffeeShop.Application.Common;
using CoffeeShop.Application.Interfaces;
using CoffeeShop.WinForms.Helpers;

namespace CoffeeShop.WinForms.Forms;

public partial class LoginForm : Form
{
    private readonly IAuthService _authService = null!;
    private readonly AppSession _appSession = null!;
    private readonly AppSettings _settings = null!;
    private readonly bool _addProfile;

    public LoginForm()
    {
        InitializeComponent();
    }

    public LoginForm(IAuthService authService, AppSession appSession, AppSettings settings, bool addProfile = false)
        : this()
    {
        _authService = authService;
        _appSession = appSession;
        _settings = settings;
        _addProfile = addProfile;

        Text = addProfile ? "Thêm tài khoản" : $"Đăng nhập | {_settings.StoreName}";
        StartPosition = addProfile ? FormStartPosition.CenterParent : FormStartPosition.CenterScreen;
        _picLogo.Image = ImageHelper.LoadLogo(64);
        _lblTitle.Text = _settings.StoreName.ToUpperInvariant();

        if (addProfile && appSession.CurrentUser is { } current)
            _lblHint.Text = $"Vai trò cần đăng nhập: {FormatHelper.RoleLabel(current.Role)}";

        _btnLogin.Click += async (_, _) => await AttemptLoginAsync();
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

    partial void DisposeCustomResources()
    {
        if (_picLogo.Image is not null)
        {
            var img = _picLogo.Image;
            _picLogo.Image = null;
            img.Dispose();
        }
    }
}
