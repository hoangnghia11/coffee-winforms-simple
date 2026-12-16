using CoffeeShop.Application.DTOs;
using CoffeeShop.Application.Interfaces;

namespace CoffeeShop.WinForms.Forms;

public partial class AddIngredientDialog : Form
{
    private readonly IInventoryService _inventoryService = null!;
    private readonly int _userId;

    public AddIngredientDialog()
    {
        InitializeComponent();
    }

    public AddIngredientDialog(IInventoryService inventoryService, int userId) : this()
    {
        _inventoryService = inventoryService;
        _userId = userId;

        _btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        _btnSave.Click += async (_, _) => await SaveAsync();
    }

    private async Task SaveAsync()
    {
        _btnSave.Enabled = false;
        var res = await _inventoryService.AddIngredientAsync(
            new AddIngredientRequest(_txtName.Text, _txtUnit.Text, _numInitQty.Value, _numMinQty.Value, _numInitCost.Value),
            _userId);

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
