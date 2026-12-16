using CoffeeShop.Application.DTOs;
using CoffeeShop.Application.Interfaces;
using CoffeeShop.WinForms.Forms;
using CoffeeShop.WinForms.Helpers;
using CoffeeShop.WinForms.Theme;

namespace CoffeeShop.WinForms.Controls;

public partial class VouchersControl : UserControl
{
    private readonly IVoucherService _voucherService = null!;
    private List<VoucherDto> _vouchers = new();

    public VouchersControl()
    {
        InitializeComponent();
    }

    public VouchersControl(IVoucherService voucherService)
        : this()
    {
        _voucherService = voucherService;

        CoffeeTheme.ApplySubtleBorder(_topPanel);
        CoffeeTheme.ApplySubtleBorder(_gridCard);
        CoffeeTheme.EnableDoubleBuffering(_grid);

        _btnAdd.Click += async (_, _) => await AddAsync();
        _btnToggle.Click += async (_, _) => await ToggleSelectedAsync();
        _btnDelete.Click += async (_, _) => await DeleteSelectedAsync();
    }

    public async Task LoadAsync()
    {
        _vouchers = (await _voucherService.GetAllAsync()).ToList();
        _grid.Rows.Clear();
        foreach (var v in _vouchers)
        {
            var idx = _grid.Rows.Add(
                v.Code,
                $"{v.DiscountPercent:0.##}%",
                FormatHelper.Currency(v.MinOrderAmount),
                v.ExpiresAt?.ToString("dd/MM/yyyy") ?? "Không giới hạn",
                v.IsActive ? "Đang hoạt động" : "Tạm khóa",
                v.Description ?? string.Empty);

            if (!v.IsActive)
                _grid.Rows[idx].DefaultCellStyle.ForeColor = CoffeeTheme.TextMuted;
        }
    }

    private VoucherDto? GetSelected()
    {
        if (_grid.CurrentRow is null) return null;
        var idx = _grid.CurrentRow.Index;
        return idx >= 0 && idx < _vouchers.Count ? _vouchers[idx] : null;
    }

    private async Task AddAsync()
    {
        using var dlg = new AddVoucherDialog(_voucherService);
        if (dlg.ShowDialog(FindForm()) == DialogResult.OK)
            await LoadAsync();
    }

    private async Task ToggleSelectedAsync()
    {
        var v = GetSelected();
        if (v is null) return;
        await _voucherService.ToggleActiveAsync(v.Id);
        await LoadAsync();
    }

    private async Task DeleteSelectedAsync()
    {
        var v = GetSelected();
        if (v is null) return;
        if (MessageBox.Show($"Xóa voucher '{v.Code}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        await _voucherService.DeleteAsync(v.Id);
        await LoadAsync();
    }
}
