using CoffeeShop.Application.DTOs;
using CoffeeShop.Application.Interfaces;
using CoffeeShop.Domain.Enums;
using CoffeeShop.WinForms.Forms;
using CoffeeShop.WinForms.Helpers;
using CoffeeShop.WinForms.Theme;

namespace CoffeeShop.WinForms.Controls;

public partial class UsersSchedulesControl : UserControl
{
    private readonly IUserScheduleService _service = null!;

    private List<UserDto> _users = new();
    private List<WorkScheduleDto> _schedules = new();

    public UsersSchedulesControl()
    {
        InitializeComponent();
    }

    public UsersSchedulesControl(IUserScheduleService service)
        : this()
    {
        _service = service;

        CoffeeTheme.ApplySubtleBorder(_userBar);
        CoffeeTheme.ApplySubtleBorder(_userGridCard);
        CoffeeTheme.ApplySubtleBorder(_filterBar);
        CoffeeTheme.ApplySubtleBorder(_addBar);
        CoffeeTheme.ApplySubtleBorder(_scheduleGridCard);
        CoffeeTheme.EnableDoubleBuffering(_userGrid);
        CoffeeTheme.EnableDoubleBuffering(_scheduleGrid);

        _dtStart.Value = DateTime.Today;
        _dtEnd.Value = DateTime.Today.AddDays(6);
        _dtAssignDate.Value = DateTime.Today;

        _cboAssignShift.DisplayMember = "Label";
        _cboAssignShift.ValueMember = "Value";
        _cboAssignShift.DataSource = Enum.GetValues<ShiftType>()
            .Select(s => new { Value = s, Label = FormatHelper.ShiftLabel(s) })
            .ToList();

        _txtSearchUser.TextChanged += async (_, _) => await LoadUsersAsync();
        _btnAddUser.Click += async (_, _) => await OpenUserEditorAsync(null);
        _btnEditUser.Click += async (_, _) =>
        {
            var u = GetSelectedUser();
            if (u is not null) await OpenUserEditorAsync(u);
        };
        _userGrid.CellDoubleClick += async (_, _) =>
        {
            var u = GetSelectedUser();
            if (u is not null) await OpenUserEditorAsync(u);
        };

        _btnLoadSchedules.Click += async (_, _) => await LoadSchedulesAsync();
        _btnDeleteSchedule.Click += async (_, _) => await DeleteSelectedScheduleAsync();
        _btnAssignSchedule.Click += async (_, _) => await AssignScheduleAsync();
    }

    public async Task LoadAsync()
    {
        if (IsDisposed) return;
        await LoadUsersAsync();
        if (IsDisposed) return;
        await LoadSchedulesAsync();
    }

    private async Task LoadUsersAsync()
    {
        if (IsDisposed) return;
        _users = (await _service.GetUsersAsync(_txtSearchUser.Text)).ToList();
        if (IsDisposed) return;

        _userGrid.Rows.Clear();
        foreach (var u in _users)
        {
            var idx = _userGrid.Rows.Add(
                u.Id,
                u.FullName,
                u.Username,
                FormatHelper.RoleLabel(u.Role),
                u.IsActive ? "Hoạt động" : "Đã khóa");
            if (!u.IsActive)
                _userGrid.Rows[idx].DefaultCellStyle.ForeColor = CoffeeTheme.DangerRed;
        }

        var allUsers = (await _service.GetUsersAsync()).ToList();
        if (IsDisposed) return;

        _cboAssignUser.DisplayMember = "Display";
        _cboAssignUser.ValueMember = "Id";
        _cboAssignUser.DataSource = allUsers.Select(u => new { u.Id, Display = $"{u.FullName} (@{u.Username})" }).ToList();
    }

    private async Task LoadSchedulesAsync()
    {
        if (IsDisposed) return;
        _schedules = (await _service.GetSchedulesAsync(
            DateOnly.FromDateTime(_dtStart.Value),
            DateOnly.FromDateTime(_dtEnd.Value))).ToList();
        if (IsDisposed) return;

        _scheduleGrid.Rows.Clear();
        foreach (var s in _schedules)
        {
            _scheduleGrid.Rows.Add(
                s.ShiftDate.ToString("dd/MM/yyyy"),
                s.ShiftDate.DayOfWeek.ToString(),
                FormatHelper.ShiftLabel(s.ShiftType),
                s.FullName,
                FormatHelper.RoleLabel(s.Role));
        }
    }

    private UserDto? GetSelectedUser()
    {
        if (_userGrid.CurrentRow is null) return null;
        var idx = _userGrid.CurrentRow.Index;
        return idx >= 0 && idx < _users.Count ? _users[idx] : null;
    }

    private async Task OpenUserEditorAsync(UserDto? existing)
    {
        using var dlg = new UserEditorDialog(_service, existing);
        if (dlg.ShowDialog(FindForm()) == DialogResult.OK)
            await LoadUsersAsync();
    }

    private async Task AssignScheduleAsync()
    {
        if (_cboAssignUser.SelectedValue is not int userId || _cboAssignShift.SelectedValue is not ShiftType shift)
            return;

        var date = DateOnly.FromDateTime(_dtAssignDate.Value);
        var res = await _service.AddScheduleAsync(new AddScheduleRequest(userId, date, shift, false));

        if (res.RequiresUserUnlock)
        {
            if (MessageBox.Show(res.Message, "Mở khóa nhân viên?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                res = await _service.AddScheduleAsync(new AddScheduleRequest(userId, date, shift, true));
            else
                return;
        }

        MessageBox.Show(res.Message, res.Success ? "Thành công" : "Thông báo", MessageBoxButtons.OK,
            res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (res.Success)
            await LoadAsync();
    }

    private async Task DeleteSelectedScheduleAsync()
    {
        if (_scheduleGrid.CurrentRow is null) return;
        var idx = _scheduleGrid.CurrentRow.Index;
        if (idx < 0 || idx >= _schedules.Count) return;

        var res = await _service.DeleteScheduleAsync(_schedules[idx].Id);
        if (res.Success)
            await LoadSchedulesAsync();
    }
}
