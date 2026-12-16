using CoffeeShop.Application.DTOs;
using CoffeeShop.Application.Interfaces;
using CoffeeShop.WinForms.Helpers;
using CoffeeShop.WinForms.Theme;

namespace CoffeeShop.WinForms.Forms;

public partial class ProductEditorDialog : Form
{
    private readonly IMenuService _menuService = null!;
    private readonly int? _productId;
    private readonly IReadOnlyList<IngredientDto> _ingredients = Array.Empty<IngredientDto>();

    private string? _selectedImagePath;
    private readonly List<(int IngredientId, string Name, string Unit, decimal Qty, decimal UnitCost)> _recipes = new();

    public ProductEditorDialog()
    {
        InitializeComponent();
    }

    public ProductEditorDialog(
        IMenuService menuService,
        IReadOnlyList<CategoryDto> categories,
        IReadOnlyList<IngredientDto> ingredients,
        ProductDto? existing)
        : this()
    {
        _menuService = menuService;
        _productId = existing?.Id;
        _ingredients = ingredients;
        _selectedImagePath = existing?.ImagePath;

        Text = existing is null ? "Thêm món mới" : $"Chỉnh sửa món: {existing.Name}";
        CoffeeTheme.EnableDoubleBuffering(_recipeGrid);

        _txtName.Text = existing?.Name ?? string.Empty;
        _numPrice.Value = Math.Clamp(existing?.Price ?? 30000m, _numPrice.Minimum, _numPrice.Maximum);

        _cboCategory.DisplayMember = nameof(CategoryDto.Name);
        _cboCategory.ValueMember = nameof(CategoryDto.Id);
        _cboCategory.DataSource = categories.ToList();
        if (existing is not null && categories.Any(c => c.Id == existing.CategoryId))
            _cboCategory.SelectedValue = existing.CategoryId;

        _chkAvailable.Checked = existing?.IsAvailable ?? true;
        _picPreview.Image = ImageHelper.LoadProductImage(_selectedImagePath, existing?.Name ?? "New", 280);
        _btnChooseImg.Click += (_, _) => PickImage();

        _cboIngredient.DisplayMember = "Display";
        _cboIngredient.ValueMember = "Id";
        _cboIngredient.DataSource = ingredients.Select(i => new { i.Id, Display = $"{i.Name} ({i.Unit})" }).ToList();

        _btnAddIng.Click += (_, _) => AddIngredientLine();
        _btnRemoveIng.Click += (_, _) => RemoveSelectedIngredientLine();

        _btnCancel.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };
        _btnSave.Click += async (_, _) => await SaveAsync();

        if (existing is not null)
        {
            foreach (var r in existing.Recipes)
                _recipes.Add((r.IngredientId, r.IngredientName, r.Unit, r.QuantityRequired, r.IngredientUnitCost));
        }

        RefreshRecipeGrid();
    }

    private void PickImage()
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Chọn hình ảnh sản phẩm",
            Filter = "Hình ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
        };
        if (ofd.ShowDialog(this) != DialogResult.OK)
            return;

        var catId = _cboCategory.SelectedValue is int id ? id : 1;
        _selectedImagePath = ImageHelper.CopyImageToAssets(ofd.FileName, catId);
        _picPreview.Image?.Dispose();
        _picPreview.Image = ImageHelper.LoadProductImage(_selectedImagePath, _txtName.Text, 280);
    }

    private void AddIngredientLine()
    {
        if (_cboIngredient.SelectedValue is not int ingId)
            return;

        var ing = _ingredients.FirstOrDefault(i => i.Id == ingId);
        if (ing is null)
            return;

        var qty = _numReqQty.Value;
        var idx = _recipes.FindIndex(r => r.IngredientId == ingId);
        if (idx >= 0)
            _recipes[idx] = (ing.Id, ing.Name, ing.Unit, _recipes[idx].Qty + qty, ing.AverageUnitCost);
        else
            _recipes.Add((ing.Id, ing.Name, ing.Unit, qty, ing.AverageUnitCost));

        RefreshRecipeGrid();
    }

    private void RemoveSelectedIngredientLine()
    {
        if (_recipeGrid.CurrentRow is null)
            return;

        var rowIdx = _recipeGrid.CurrentRow.Index;
        if (rowIdx >= 0 && rowIdx < _recipes.Count)
        {
            _recipes.RemoveAt(rowIdx);
            RefreshRecipeGrid();
        }
    }

    private void RefreshRecipeGrid()
    {
        _recipeGrid.Rows.Clear();
        decimal totalCost = 0m;
        foreach (var r in _recipes)
        {
            var cost = Math.Round(r.Qty * r.UnitCost, 2);
            totalCost += cost;
            _recipeGrid.Rows.Add(r.Name, $"{r.Qty:0.###} {r.Unit}", FormatHelper.Currency(cost));
        }

        _lblCostPreview.Text = $"Giá vốn ước tính / ly: {FormatHelper.Currency(totalCost)}";
    }

    private async Task SaveAsync()
    {
        if (_cboCategory.SelectedValue is not int categoryId)
        {
            MessageBox.Show("Vui lòng chọn danh mục.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _btnSave.Enabled = false;
        var req = new SaveProductRequest(
            _productId,
            _txtName.Text,
            _numPrice.Value,
            categoryId,
            _selectedImagePath,
            _chkAvailable.Checked,
            _recipes.Select(r => new RecipeLineRequest(r.IngredientId, r.Qty)).ToList());

        var res = await _menuService.SaveProductAsync(req);
        if (!res.Success)
        {
            MessageBox.Show(res.Message, "Lỗi lưu món", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _btnSave.Enabled = true;
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
