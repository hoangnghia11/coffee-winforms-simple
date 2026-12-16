using CoffeeShop.Application.DTOs;
using CoffeeShop.Application.Interfaces;

namespace CoffeeShop.WinForms.Forms;

public partial class AddVoucherDialog : Form
{
    private readonly IVoucherService _voucherService = null!;

    public AddVoucherDialog()
    {
        InitializeComponent();
    }

    public AddVoucherDialog(IVoucherService voucherService) : this()
    {
        _voucherService = voucherService;

        _dtExpiry.Value = DateTime.Today.AddMonths(1);
        _chkHasExpiry.CheckedChanged += (_, _) => _dtExpiry.Enabled = _chkHasExpiry.Checked;
        _btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        _btnSave.Click += async (_, _) => await SaveAsync();
    }

    private async Task SaveAsync()
    {
        _btnSave.Enabled = false;
        DateTime? expiry = _chkHasExpiry.Checked ? _dtExpiry.Value.Date.AddDays(1).AddSeconds(-1) : null;
        var res = await _voucherService.CreateAsync(new CreateVoucherRequest(
            _txtCode.Text,
            _numPercent.Value,
            _numMinOrder.Value,
            _txtDesc.Text,
            expiry));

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
