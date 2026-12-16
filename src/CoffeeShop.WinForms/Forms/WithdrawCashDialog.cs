using CoffeeShop.WinForms.Helpers;

namespace CoffeeShop.WinForms.Forms;

public sealed partial class WithdrawCashDialog : Form
{
    private readonly decimal _availableCash;

    public decimal Amount => _numAmount.Value;
    public string Reason => _txtReason.Text.Trim();

    public WithdrawCashDialog()
    {
        InitializeComponent();
    }

    public WithdrawCashDialog(string contextText, decimal availableCash) : this()
    {
        _availableCash = availableCash;

        _lblInfo.Text =
            $"{contextText}\n" +
            $"Tiền mặt ước tính hiện có trong két: {FormatHelper.Currency(availableCash)}";

        _numAmount.Value = 0m;

        _btnCancel.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };
        _btnConfirm.Click += (_, _) => ConfirmWithdraw();

        Shown += (_, _) =>
        {
            _numAmount.Focus();
            _numAmount.Select(0, _numAmount.Text.Length);
        };
    }

    private void ConfirmWithdraw()
    {
        if (_numAmount.Value <= 0)
        {
            MessageBox.Show("Số tiền rút phải lớn hơn 0.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _numAmount.Focus();
            return;
        }

        if (_numAmount.Value > _availableCash)
        {
            MessageBox.Show(
                $"Số tiền rút ({FormatHelper.Currency(_numAmount.Value)}) vượt quá tiền mặt hiện có trong két ({FormatHelper.Currency(_availableCash)}).",
                "Vượt số dư két",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            _numAmount.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(_txtReason.Text))
        {
            MessageBox.Show("Vui lòng nhập lý do rút tiền.", "Thiếu lý do", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtReason.Focus();
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
