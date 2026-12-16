using CoffeeShop.Application.DTOs;
using CoffeeShop.Application.Interfaces;
using CoffeeShop.Domain.Enums;
using CoffeeShop.WinForms.Helpers;

namespace CoffeeShop.WinForms.Forms;

public partial class UserEditorDialog : Form
{
    private readonly IUserScheduleService _service = null!;
    private readonly int? _userId;

    public UserEditorDialog()
    {
        InitializeComponent();
    }

    public UserEditorDialog(IUserScheduleService service, UserDto? existing) : this()
    {
        _service = service;
        _userId = existing?.Id;

        Text = existing is null ? "Thêm nhân viên mới" : $"Chỉnh sửa tài khoản: {existing.Username}";

        _txtFullName.Text = existing?.FullName ?? string.Empty;
        _txtUsername.Text = existing?.Username ?? string.Empty;
        _txtUsername.ReadOnly = existing is not null;
        _lblPassword.Text = existing is null ? "Mật khẩu *" : "Mật khẩu mới (Để trống nếu giữ nguyên)";

        _cboRole.DisplayMember = "Label";
        _cboRole.ValueMember = "Value";
        _cboRole.DataSource = Enum.GetValues<UserRole>()
            .Select(r => new { Value = r, Label = FormatHelper.RoleLabel(r) })
            .ToList();
        _cboRole.SelectedValue = existing?.Role ?? UserRole.Staff;

        _chkActive.Checked = existing?.IsActive ?? true;

        _btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        _btnSave.Click += async (_, _) => await SaveAsync();
    }

    private async Task SaveAsync()
    {
        if (_cboRole.SelectedValue is not UserRole role)
            return;

        _btnSave.Enabled = false;
        var res = await _service.SaveUserAsync(new SaveUserRequest(
            _userId,
            _txtFullName.Text,
            _txtUsername.Text,
            _txtPassword.Text,
            role,
            _chkActive.Checked));

        if (!res.Success)
        {
            MessageBox.Show(res.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _btnSave.Enabled = true;
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
