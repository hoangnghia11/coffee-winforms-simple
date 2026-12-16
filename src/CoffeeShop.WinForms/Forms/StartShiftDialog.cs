using CoffeeShop.Application.DTOs;
using CoffeeShop.Application.Interfaces;

namespace CoffeeShop.WinForms.Forms;

public partial class StartShiftDialog : Form
{
    private readonly IShiftService _shiftService = null!;
    private readonly int _userId;
    private readonly int? _expectedOpenSessionId;

    public WorkSessionDto? StartedSession { get; private set; }

    public StartShiftDialog()
    {
        InitializeComponent();
    }

    public StartShiftDialog(IShiftService shiftService, int userId, WorkSessionDto? activeOtherSession) : this()
    {
        _shiftService = shiftService;
        _userId = userId;
        _expectedOpenSessionId = activeOtherSession?.Id;

        if (activeOtherSession is not null)
        {
            _warnPanel.Visible = true;
            _lblWarn.Text = $"Phát hiện ca #{activeOtherSession.Id} của '{activeOtherSession.StaffName}' (mở lúc {activeOtherSession.StartTime:HH:mm}) chưa đóng. Khi xác nhận, hệ thống sẽ tự động chốt ca cũ với số tiền bàn giao này.";
        }
        else
        {
            _warnPanel.Visible = false;
            ClientSize = new Size(440, 225);
            _lblStartCash.Location = new Point(20, 20);
            _numStartCash.Location = new Point(20, 48);
            _btnCancel.Location = new Point(160, 106);
            _btnConfirm.Location = new Point(288, 106);
        }

        _numStartCash.Value = 0m;

        _btnCancel.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };
        _btnConfirm.Click += async (_, _) => await ConfirmAsync();

        Shown += (_, _) =>
        {
            _numStartCash.Focus();
            _numStartCash.Select(0, _numStartCash.Text.Length);
        };
    }

    private async Task ConfirmAsync()
    {
        _btnConfirm.Enabled = false;
        try
        {
            var res = await _shiftService.StartShiftAsync(_userId, _numStartCash.Value, _expectedOpenSessionId);
            if (IsDisposed) return;
            if (!res.Success || res.Data is null)
            {
                MessageBox.Show(res.Message, "Không thể mở ca", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            StartedSession = res.Data;
            MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                MessageBox.Show(ex.Message, "Lỗi mở ca", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed) _btnConfirm.Enabled = true;
        }
    }
}
