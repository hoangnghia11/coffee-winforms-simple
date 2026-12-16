using CoffeeShop.Application.DTOs;
using CoffeeShop.Application.Interfaces;

namespace CoffeeShop.WinForms.Forms;

public partial class ImportStockDialog : Form
{
    private readonly IInventoryService _inventoryService = null!;
    private readonly int _userId;

    public ImportStockDialog()
    {
        InitializeComponent();
    }

    public ImportStockDialog(IInventoryService inventoryService, int userId, IReadOnlyList<IngredientDto> ingredients, int? selectedId) : this()
    {
        _inventoryService = inventoryService;
        _userId = userId;

        _cboIng.DisplayMember = "Display";
        _cboIng.ValueMember = "Id";
        _cboIng.DataSource = ingredients.Select(i => new { i.Id, Display = $"{i.Name} (Tồn: {i.Quantity:0.##} {i.Unit})" }).ToList();
        if (selectedId.HasValue && ingredients.Any(i => i.Id == selectedId.Value))
            _cboIng.SelectedValue = selectedId.Value;

        _btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        _btnSave.Click += async (_, _) => await SaveAsync();
    }

    private async Task SaveAsync()
    {
        if (_cboIng.SelectedValue is not int ingId)
            return;

        _btnSave.Enabled = false;
        var res = await _inventoryService.ImportStockAsync(
            new ImportStockRequest(ingId, _numQty.Value, _numCost.Value, _txtNote.Text),
            _userId);

        if (!res.Success)
        {
            MessageBox.Show(res.Message, "Lỗi nhập kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _btnSave.Enabled = true;
            return;
        }

        MessageBox.Show(res.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
        Close();
    }
}
