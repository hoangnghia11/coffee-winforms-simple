using CoffeeShop.Application.Common;
using CoffeeShop.Application.DTOs;
using CoffeeShop.Application.Interfaces;
using CoffeeShop.Domain.Enums;
using CoffeeShop.WinForms.Forms;
using CoffeeShop.WinForms.Helpers;
using CoffeeShop.WinForms.Theme;

namespace CoffeeShop.WinForms.Controls;

public partial class WarehouseControl : UserControl
{
    private readonly IInventoryService _inventoryService = null!;
    private readonly IUserScheduleService _userService = null!;
    private readonly ICsvExportService _csvExportService = null!;
    private readonly AppSession _appSession = null!;

    private List<IngredientDto> _ingredients = new();
    private List<InventoryTransactionDto> _logs = new();

    public WarehouseControl()
    {
        InitializeComponent();
    }

    public WarehouseControl(
        IInventoryService inventoryService,
        IUserScheduleService userService,
        ICsvExportService csvExportService,
        AppSession appSession)
        : this()
    {
        _inventoryService = inventoryService;
        _userService = userService;
        _csvExportService = csvExportService;
        _appSession = appSession;

        CoffeeTheme.ApplySubtleBorder(_stockBar);
        CoffeeTheme.ApplySubtleBorder(_stockGridCard);
        CoffeeTheme.ApplySubtleBorder(_logBar);
        CoffeeTheme.ApplySubtleBorder(_logGridCard);
        CoffeeTheme.EnableDoubleBuffering(_stockGrid);
        CoffeeTheme.EnableDoubleBuffering(_logGrid);

        _dtStart.Value = DateTime.Today.AddDays(-30);
        _dtEnd.Value = DateTime.Today;

        var typeItems = new List<KeyValuePair<string, InventoryTransactionType?>>
        {
            new("Tất cả loại", null),
            new("Nhập kho", InventoryTransactionType.Import),
            new("Xuất bán hàng", InventoryTransactionType.SaleExport),
            new("Xuất điều chỉnh", InventoryTransactionType.ManualExport),
            new("Hoàn kho hủy đơn", InventoryTransactionType.CancelRestock)
        };
        _cboFilterType.DisplayMember = "Key";
        _cboFilterType.ValueMember = "Value";
        _cboFilterType.DataSource = typeItems;

        _tabs.SelectedIndexChanged += async (_, _) =>
        {
            if (_tabs.SelectedIndex == 1) await LoadLogsAsync();
        };

        _txtSearch.TextChanged += async (_, _) => await LoadStockAsync();
        _chkLowStockOnly.CheckedChanged += async (_, _) => await LoadStockAsync();
        _btnAddIngredient.Click += async (_, _) => await OpenAddIngredientAsync();
        _btnImport.Click += async (_, _) => await OpenImportAsync();
        _btnExport.Click += async (_, _) => await OpenExportAsync();
        _btnSaveMin.Click += async (_, _) => await SaveMinStocksAsync();

        _btnSearchLogs.Click += async (_, _) => await LoadLogsAsync();
        _btnExportLogsCsv.Click += (_, _) => ExportLogsCsv();
    }

    public async Task LoadAsync()
    {
        if (IsDisposed) return;
        await LoadStockAsync();
        if (IsDisposed) return;
        PopulateLogFilters();
        await LoadLogsAsync();
    }

    private async Task LoadStockAsync()
    {
        if (IsDisposed) return;
        _ingredients = (await _inventoryService.GetIngredientsAsync(_txtSearch.Text, _chkLowStockOnly.Checked)).ToList();
        if (IsDisposed) return;

        _stockGrid.Rows.Clear();
        foreach (var i in _ingredients)
        {
            var idx = _stockGrid.Rows.Add(
                i.Id,
                i.Name,
                i.Unit,
                $"{i.Quantity:0.###}",
                i.MinQuantity.ToString("0.###"),
                FormatHelper.Currency(i.AverageUnitCost),
                i.IsLowStock ? "SẮP HẾT!" : "Đủ dùng");

            if (i.IsLowStock)
                _stockGrid.Rows[idx].DefaultCellStyle.ForeColor = CoffeeTheme.DangerRed;
        }
    }

    private void PopulateLogFilters()
    {
        var ingFilter = new List<KeyValuePair<string, int?>> { new("Tất cả nguyên liệu", null) };
        ingFilter.AddRange(_ingredients.Select(i => new KeyValuePair<string, int?>(i.Name, i.Id)));
        _cboFilterIng.DisplayMember = "Key";
        _cboFilterIng.ValueMember = "Value";
        _cboFilterIng.DataSource = ingFilter;
    }

    private async Task LoadLogsAsync()
    {
        if (IsDisposed) return;

        var selectedIng = _cboFilterIng.SelectedItem is KeyValuePair<string, int?> ingKv
            ? ingKv.Value
            : _cboFilterIng.SelectedValue as int?;
        var selectedType = _cboFilterType.SelectedItem is KeyValuePair<string, InventoryTransactionType?> typeKv
            ? typeKv.Value
            : _cboFilterType.SelectedValue as InventoryTransactionType?;

        var filter = new InventoryLogFilterRequest(
            DateOnly.FromDateTime(_dtStart.Value),
            DateOnly.FromDateTime(_dtEnd.Value),
            selectedIng,
            selectedType,
            null,
            1,
            250);

        _logs = (await _inventoryService.GetTransactionsAsync(filter)).ToList();
        if (IsDisposed) return;
        _logGrid.Rows.Clear();
        foreach (var l in _logs)
        {
            _logGrid.Rows.Add(
                l.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
                l.IngredientName,
                FormatHelper.InventoryTxLabel(l.Type),
                $"{l.Quantity:0.###} {l.Unit}",
                l.TotalCost > 0 ? FormatHelper.Currency(l.TotalCost) : "-",
                l.PerformedBy,
                l.Note ?? string.Empty);
        }
    }

    private int? GetSelectedIngredientId()
    {
        if (_stockGrid.CurrentRow is null) return null;
        var val = _stockGrid.CurrentRow.Cells["Id"].Value;
        return val is int id ? id : null;
    }

    private async Task OpenAddIngredientAsync()
    {
        var user = _appSession.CurrentUser;
        if (user is null) return;
        using var dlg = new AddIngredientDialog(_inventoryService, user.Id);
        if (dlg.ShowDialog(FindForm()) == DialogResult.OK)
            await LoadAsync();
    }

    private async Task OpenImportAsync()
    {
        var user = _appSession.CurrentUser;
        if (user is null) return;
        using var dlg = new ImportStockDialog(_inventoryService, user.Id, _ingredients, GetSelectedIngredientId());
        if (dlg.ShowDialog(FindForm()) == DialogResult.OK)
            await LoadAsync();
    }

    private async Task OpenExportAsync()
    {
        var user = _appSession.CurrentUser;
        if (user is null) return;
        using var dlg = new ExportStockDialog(_inventoryService, user.Id, _ingredients, GetSelectedIngredientId());
        if (dlg.ShowDialog(FindForm()) == DialogResult.OK)
            await LoadAsync();
    }

    private async Task SaveMinStocksAsync()
    {
        var updates = new List<MinStockUpdateItem>();
        foreach (DataGridViewRow row in _stockGrid.Rows)
        {
            if (row.Cells["Id"].Value is int id &&
                decimal.TryParse(row.Cells["MinQuantity"].Value?.ToString(), out var minVal))
            {
                updates.Add(new MinStockUpdateItem(id, minVal));
            }
        }

        var res = await _inventoryService.UpdateMinStocksAsync(updates);
        MessageBox.Show(res.Message, res.Success ? "Thành công" : "Lỗi", MessageBoxButtons.OK,
            res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (res.Success)
            await LoadStockAsync();
    }

    private void ExportLogsCsv()
    {
        using var sfd = new SaveFileDialog
        {
            Filter = "CSV file (*.csv)|*.csv",
            FileName = $"LichSuKho_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };
        if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;

        _csvExportService.ExportInventoryLogs(sfd.FileName, _logs);
        MessageBox.Show("Xuất lịch sử kho CSV thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
