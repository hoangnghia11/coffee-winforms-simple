using CoffeeShop.Application.Common;
using CoffeeShop.Application.DTOs;
using CoffeeShop.Application.Interfaces;
using CoffeeShop.Domain.Entities;
using CoffeeShop.Domain.Enums;
using CoffeeShop.WinForms.Helpers;
using CoffeeShop.WinForms.Theme;

namespace CoffeeShop.WinForms.Controls;

public partial class ReportsControl : UserControl
{
    private readonly IReportService _reportService = null!;
    private readonly IShiftService _shiftService = null!;
    private readonly ICsvExportService _csvExportService = null!;
    private readonly AppSession? _appSession;
    private readonly string _registerId = WorkSession.DefaultRegisterId;

    private FinancialReportDto? _lastReport;
    private List<CashFlowRowDto> _lastCashFlow = new();
    private int _financialLoadVersion;
    private int _cashFlowLoadVersion;

    public ReportsControl()
    {
        InitializeComponent();
    }

    public ReportsControl(
        IReportService reportService,
        IShiftService shiftService,
        ICsvExportService csvExportService,
        AppSession? appSession = null,
        AppSettings? settings = null)
        : this()
    {
        _reportService = reportService;
        _shiftService = shiftService;
        _csvExportService = csvExportService;
        _appSession = appSession;
        _registerId = settings?.RegisterId ?? WorkSession.DefaultRegisterId;

        CoffeeTheme.ApplySubtleBorder(_finBar);
        CoffeeTheme.ApplySubtleBorder(_cardRev);
        CoffeeTheme.ApplySubtleBorder(_cardCogs);
        CoffeeTheme.ApplySubtleBorder(_cardProfit);
        CoffeeTheme.ApplySubtleBorder(_cardMargin);
        CoffeeTheme.ApplySubtleBorder(_leftCard);
        CoffeeTheme.ApplySubtleBorder(_rightCard);
        CoffeeTheme.ApplySubtleBorder(_cfBar);
        CoffeeTheme.ApplySubtleBorder(_cfGridCard);
        CoffeeTheme.ApplySubtleBorder(_auditCard);

        CoffeeTheme.EnableDoubleBuffering(_orderProfitGrid);
        CoffeeTheme.EnableDoubleBuffering(_topProductGrid);
        CoffeeTheme.EnableDoubleBuffering(_cashFlowGrid);
        CoffeeTheme.EnableDoubleBuffering(_withdrawalGrid);

        _dtRepStart.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        _dtRepEnd.Value = DateTime.Today;
        _dtCfStart.Value = DateTime.Today.AddDays(-14);
        _dtCfEnd.Value = DateTime.Today;

        _btnWithdraw.Visible = _appSession?.IsAdmin == true;

        _btnFinFilter.Click += async (_, _) => await LoadFinancialAsync();
        _btnFinExport.Click += (_, _) => ExportFinancialCsv();

        _chkDiffOnly.CheckedChanged += async (_, _) => await LoadCashFlowAsync();
        _btnCfFilter.Click += async (_, _) => await LoadCashFlowAsync();
        _btnCfExport.Click += (_, _) => ExportCashFlowCsv();
        _btnWithdraw.Click += async (_, _) =>
        {
            _btnWithdraw.Enabled = false;
            try
            {
                await WithdrawCashAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show(ex.Message, "Lỗi thao tác két", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) _btnWithdraw.Enabled = true;
            }
        };
    }

    public async Task LoadAsync()
    {
        await LoadFinancialAsync();
        if (IsDisposed) return;
        await LoadCashFlowAsync();
    }

    private async Task LoadFinancialAsync()
    {
        if (IsDisposed) return;
        var loadVersion = ++_financialLoadVersion;

        var report = await _reportService.GetFinancialReportAsync(
            DateOnly.FromDateTime(_dtRepStart.Value),
            DateOnly.FromDateTime(_dtRepEnd.Value));
        if (IsDisposed || loadVersion != _financialLoadVersion) return;

        _lastReport = report;
        _lblRev.Text = FormatHelper.Currency(_lastReport.TotalRevenue);
        _lblCogs.Text = FormatHelper.Currency(_lastReport.TotalCogs);
        _lblProfit.Text = FormatHelper.Currency(_lastReport.GrossProfit);
        _lblMargin.Text = $"{_lastReport.GrossMarginPercent:0.##} % ({_lastReport.TotalOrders} đơn)";

        _orderProfitGrid.Rows.Clear();
        foreach (var o in _lastReport.Orders)
        {
            _orderProfitGrid.Rows.Add(
                o.OrderCode,
                o.OrderDate.ToString("dd/MM HH:mm"),
                o.StaffName,
                FormatHelper.Currency(o.Revenue),
                FormatHelper.Currency(o.CostOfGoodsSold),
                FormatHelper.Currency(o.GrossProfit));
        }

        _topProductGrid.Rows.Clear();
        foreach (var p in _lastReport.TopProducts)
        {
            _topProductGrid.Rows.Add(
                p.ProductName,
                p.QuantitySold,
                FormatHelper.Currency(p.Revenue),
                FormatHelper.Currency(p.GrossProfit));
        }
    }

    private async Task LoadCashFlowAsync()
    {
        if (IsDisposed) return;
        var loadVersion = ++_cashFlowLoadVersion;
        var startDate = DateOnly.FromDateTime(_dtCfStart.Value);
        var endDate = DateOnly.FromDateTime(_dtCfEnd.Value);

        var cashFlow = (await _shiftService.GetCashFlowAsync(
            startDate,
            endDate,
            _chkDiffOnly.Checked)).ToList();
        if (IsDisposed || loadVersion != _cashFlowLoadVersion) return;

        var withdrawals = await _shiftService.GetCashTransactionsAsync(startDate, endDate);
        if (IsDisposed || loadVersion != _cashFlowLoadVersion) return;

        _lastCashFlow = cashFlow;
        _cashFlowGrid.Rows.Clear();
        foreach (var r in _lastCashFlow)
        {
            var idx = _cashFlowGrid.Rows.Add(
                r.SessionId,
                r.RegisterId,
                r.StaffName,
                r.StartTime.ToString("dd/MM HH:mm"),
                r.EndTime?.ToString("dd/MM HH:mm") ?? "Đang mở",
                FormatHelper.Currency(r.StartCash),
                r.HandoverDiff == 0 ? "Khớp" : FormatHelper.Currency(r.HandoverDiff),
                FormatHelper.Currency(r.CashSales),
                FormatHelper.Currency(r.TransferSales),
                r.CashWithdrawn == 0 ? "-" : FormatHelper.Currency(r.CashWithdrawn),
                FormatHelper.Currency(r.ExpectedCash),
                r.Status == WorkSessionStatus.Open ? "-" : FormatHelper.Currency(r.EndCash),
                r.Status == WorkSessionStatus.Open ? "-" : (r.CashVariance == 0 ? "Khớp" : FormatHelper.Currency(r.CashVariance)),
                r.Note ?? string.Empty);

            if (r.HandoverDiff != 0 || (r.Status == WorkSessionStatus.Closed && r.CashVariance != 0))
                _cashFlowGrid.Rows[idx].DefaultCellStyle.ForeColor = CoffeeTheme.DangerRed;
        }

        _withdrawalGrid.Rows.Clear();
        foreach (var w in withdrawals)
        {
            _withdrawalGrid.Rows.Add(
                w.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
                w.StaffName,
                w.RegisterId,
                w.WorkSessionId.HasValue ? $"Ca #{w.WorkSessionId}" : "Giữa ca",
                FormatHelper.Currency(w.Amount),
                w.Reason);
        }
    }

    private async Task WithdrawCashAsync()
    {
        var user = _appSession?.CurrentUser;
        if (user?.Role != UserRole.Admin)
        {
            MessageBox.Show("Chỉ Admin mới có quyền rút tiền từ két.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string contextText;
        decimal availableCash;

        var active = await _shiftService.GetAnyActiveSessionAsync();
        if (IsDisposed) return;

        if (active is not null)
        {
            var preview = await _shiftService.GetCurrentShiftPreviewAsync(user.Id);
            if (IsDisposed) return;

            if (preview.Data?.SessionId != active.Id)
            {
                MessageBox.Show("Ca của két đã thay đổi. Vui lòng thử lại.", "Không thể rút tiền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            availableCash = preview.Data.ExpectedCash;
            contextText = $"Đang rút trong ca #{active.Id} ({active.StaffName})";
        }
        else
        {
            var allRows = await _shiftService.GetCashFlowAsync(
                new DateOnly(2000, 1, 1),
                DateOnly.FromDateTime(DateTime.Today));
            if (IsDisposed) return;

            var lastClosed = allRows.FirstOrDefault(r => r.RegisterId == _registerId && r.Status == WorkSessionStatus.Closed);
            if (lastClosed is null)
            {
                contextText = "Hiện chưa có ca mở và chưa có ca đã chốt nào.";
                availableCash = 0m;
            }
            else
            {
                var gapStart = lastClosed.EndTime ?? lastClosed.StartTime;
                var txns = await _shiftService.GetCashTransactionsAsync(
                    DateOnly.FromDateTime(gapStart),
                    DateOnly.FromDateTime(DateTime.Today));
                if (IsDisposed) return;

                var betweenWithdrawn = txns
                    .Where(t => t.RegisterId == _registerId && !t.WorkSessionId.HasValue && t.CreatedAt >= gapStart)
                    .Sum(t => t.Amount);

                availableCash = Math.Max(0m, lastClosed.EndCash - betweenWithdrawn);
                contextText = $"Rút giữa ca (sau Ca #{lastClosed.SessionId} - chốt {FormatHelper.Currency(lastClosed.EndCash)})";
            }
        }

        using var dlg = new CoffeeShop.WinForms.Forms.WithdrawCashDialog($"Két {_registerId} · {contextText}", availableCash);
        if (dlg.ShowDialog(FindForm()) != DialogResult.OK)
            return;
        if (IsDisposed) return;

        var res = await _shiftService.WithdrawCashAsync(
            user.Id,
            new AdminWithdrawCashRequest(dlg.Amount, dlg.Reason, active?.Id ?? 0));
        if (IsDisposed) return;

        if (!res.Success)
        {
            MessageBox.Show(res.Message, "Không thể rút tiền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show(
            $"Đã rút {FormatHelper.Currency(dlg.Amount)} khỏi két và lưu Audit Log.",
            "Rút tiền thành công",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        await LoadCashFlowAsync();
    }

    private void ExportFinancialCsv()
    {
        if (_lastReport is null) return;
        using var sfd = new SaveFileDialog
        {
            Filter = "CSV file (*.csv)|*.csv",
            FileName = $"BaoCaoLoiNhuan_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };
        if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;

        _csvExportService.ExportFinancialReport(sfd.FileName, _lastReport);
        MessageBox.Show("Xuất báo cáo lợi nhuận CSV thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ExportCashFlowCsv()
    {
        using var sfd = new SaveFileDialog
        {
            Filter = "CSV file (*.csv)|*.csv",
            FileName = $"DoiSoatDongTien_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };
        if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;

        _csvExportService.ExportCashFlow(sfd.FileName, _lastCashFlow);
        MessageBox.Show("Xuất đối soát dòng tiền CSV thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
