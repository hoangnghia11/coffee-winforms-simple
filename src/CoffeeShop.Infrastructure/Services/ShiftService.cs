using CoffeeShop.Application.Common;
using CoffeeShop.Application.DTOs;
using CoffeeShop.Application.Interfaces;
using CoffeeShop.Domain.Entities;
using CoffeeShop.Domain.Enums;
using CoffeeShop.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShop.Infrastructure.Services;

public class ShiftService : IShiftService
{
    private readonly IDbContextFactory<CoffeeDbContext> _dbFactory;
    private readonly string _registerId;

    public ShiftService(IDbContextFactory<CoffeeDbContext> dbFactory, AppSettings? settings = null)
    {
        _dbFactory = dbFactory;
        _registerId = settings?.RegisterId ?? WorkSession.DefaultRegisterId;
    }

    public async Task<WorkSessionDto?> GetActiveSessionAsync(int userId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var session = await OpenSessions(db).AsNoTracking()
            .Include(ws => ws.User)
            .SingleOrDefaultAsync(ws => db.Users.Any(u => u.Id == userId && u.IsActive &&
                (ws.UserId == userId || (u.Role == UserRole.Staff && ws.User!.Role == UserRole.Staff))));

        return session is null ? null : MapDto(session);
    }

    public async Task<WorkSessionDto?> GetAnyActiveSessionAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var session = await OpenSessions(db).AsNoTracking()
            .Include(ws => ws.User)
            .SingleOrDefaultAsync();

        return session is null ? null : MapDto(session);
    }

    public async Task<ServiceResult<WorkSessionDto>> StartShiftAsync(int userId, decimal startCash, int? expectedOpenSessionId = null)
    {
        if (startCash < 0)
            return ServiceResult<WorkSessionDto>.Fail("Tiền đầu ca không được âm.");

        await using var db = await _dbFactory.CreateDbContextAsync();
        await using var tx = await db.BeginWriteTransactionAsync();

        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);
        if (user is null || user.Role is not (UserRole.Staff or UserRole.Admin))
            return ServiceResult<WorkSessionDto>.Fail("Tài khoản không có quyền mở ca hoặc đã bị khóa.");

        var oldSession = await OpenSessions(db).SingleOrDefaultAsync();
        if (oldSession?.UserId == userId)
            return ServiceResult<WorkSessionDto>.Fail("Bạn đang trong một ca làm việc rồi.");
        if (oldSession?.Id != expectedOpenSessionId)
            return ServiceResult<WorkSessionDto>.Fail("Ca của két đã thay đổi. Vui lòng kiểm tra lại trước khi mở ca.");
        var now = await GetCurrentTimeAsync(db);

        if (oldSession is not null)
        {
            var sales = await ComputeSessionSalesAsync(db, oldSession.Id);
            var withdrawn = await ComputeSessionWithdrawnAsync(db, oldSession.Id);
            oldSession.EndTime = now;
            oldSession.CashSales = sales.CashSales;
            oldSession.TransferSales = sales.TransferSales;
            oldSession.TotalSales = sales.CashSales + sales.TransferSales;
            oldSession.EndCash = startCash;
            oldSession.ExpectedCash = oldSession.StartCash + sales.CashSales - withdrawn;
            oldSession.CashVariance = startCash - oldSession.ExpectedCash;
            oldSession.Note = "Hệ thống tự chốt do nhân viên mới vào ca.";
            oldSession.Status = WorkSessionStatus.Closed;
            oldSession.ClosedByUserId = userId;
            await db.SaveChangesAsync();
        }

        var newSession = new WorkSession
        {
            UserId = userId,
            RegisterId = _registerId,
            StartTime = now,
            StartCash = startCash,
            EndCash = 0m,
            CashSales = 0m,
            TransferSales = 0m,
            TotalSales = 0m,
            ExpectedCash = startCash,
            CashVariance = 0m,
            Status = WorkSessionStatus.Open
        };

        db.WorkSessions.Add(newSession);
        await db.SaveChangesAsync();
        await tx.CommitAsync();

        newSession.User = user;
        var msg = oldSession is not null
            ? "Đã tự động chốt ca trước và mở ca mới thành công!"
            : "Bắt đầu ca làm việc thành công!";

        return ServiceResult<WorkSessionDto>.Ok(MapDto(newSession), msg);
    }

    public async Task<ServiceResult<EndShiftSummaryDto>> GetCurrentShiftPreviewAsync(int userId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var session = await OpenSessions(db).AsNoTracking()
            .SingleOrDefaultAsync(ws => db.Users.Any(u => u.Id == userId && u.IsActive &&
                (ws.UserId == userId || u.Role == UserRole.Admin || (u.Role == UserRole.Staff && ws.User!.Role == UserRole.Staff))));

        if (session is null)
            return ServiceResult<EndShiftSummaryDto>.Fail("Bạn chưa mở ca làm việc nào.");

        var sales = await ComputeSessionSalesAsync(db, session.Id);
        var withdrawn = await ComputeSessionWithdrawnAsync(db, session.Id);
        var summary = new EndShiftSummaryDto(
            session.Id,
            session.StartTime,
            session.StartCash,
            sales.CashSales,
            sales.TransferSales,
            sales.CashSales + sales.TransferSales,
            session.StartCash + sales.CashSales - withdrawn,
            sales.OrderCount,
            withdrawn);

        return ServiceResult<EndShiftSummaryDto>.Ok(summary);
    }

    public async Task<ServiceResult<WorkSessionDto>> EndShiftAsync(int userId, decimal endCash, string? note, int? expectedSessionId = null)
    {
        if (endCash < 0)
            return ServiceResult<WorkSessionDto>.Fail("Tiền mặt thực tế không được âm.");

        await using var db = await _dbFactory.CreateDbContextAsync();
        await using var tx = await db.BeginWriteTransactionAsync();

        var session = await OpenSessions(db)
            .Include(ws => ws.User)
            .SingleOrDefaultAsync(ws => (!expectedSessionId.HasValue || ws.Id == expectedSessionId) &&
                db.Users.Any(u => u.Id == userId && u.IsActive &&
                    (ws.UserId == userId || (u.Role == UserRole.Staff && ws.User!.Role == UserRole.Staff))));

        if (session is null)
            return ServiceResult<WorkSessionDto>.Fail("Không tìm thấy ca làm việc đang mở.");

        var sales = await ComputeSessionSalesAsync(db, session.Id);
        var withdrawn = await ComputeSessionWithdrawnAsync(db, session.Id);

        session.EndTime = await GetCurrentTimeAsync(db);
        session.CashSales = sales.CashSales;
        session.TransferSales = sales.TransferSales;
        session.TotalSales = sales.CashSales + sales.TransferSales;
        session.EndCash = endCash;
        session.ExpectedCash = session.StartCash + sales.CashSales - withdrawn;
        session.CashVariance = endCash - session.ExpectedCash;
        session.Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        session.Status = WorkSessionStatus.Closed;
        session.ClosedByUserId = userId;

        await db.SaveChangesAsync();
        await tx.CommitAsync();

        return ServiceResult<WorkSessionDto>.Ok(
            MapDto(session),
            $"Chốt ca thành công! Doanh thu: {session.TotalSales:N0} đ");
    }

    public async Task<IReadOnlyList<CashFlowRowDto>> GetCashFlowAsync(DateOnly startDate, DateOnly endDate, bool diffOnly = false)
    {
        var startDt = startDate.ToDateTime(TimeOnly.MinValue);
        var endDt = endDate.ToDateTime(TimeOnly.MaxValue);

        await using var db = await _dbFactory.CreateDbContextAsync();
        var allSessions = await db.WorkSessions.AsNoTracking()
            .Include(ws => ws.User)
            .Where(ws => ws.StartTime <= endDt)
            .OrderBy(ws => ws.Id)
            .ToListAsync();

        var allWithdrawals = await db.CashTransactions.AsNoTracking()
            .Where(ct => ct.Type == CashTransactionType.AdminWithdrawal && ct.CreatedAt <= endDt)
            .Select(ct => new { ct.WorkSessionId, ct.Amount, ct.CreatedAt, ct.RegisterId })
            .ToListAsync();

        var rows = new List<CashFlowRowDto>();
        var lastClosedByRegister = new Dictionary<string, WorkSession>(StringComparer.OrdinalIgnoreCase);

        foreach (var s in allSessions)
        {
            lastClosedByRegister.TryGetValue(s.RegisterId, out var previous);
            var previousEndCash = previous?.EndCash;
            var previousClosedEndTime = previous?.EndTime ?? previous?.StartTime;
            var inShiftWithdrawn = allWithdrawals
                .Where(w => w.WorkSessionId == s.Id)
                .Sum(w => w.Amount);

            var betweenWithdrawn = (previousEndCash.HasValue && previousClosedEndTime.HasValue)
                ? allWithdrawals
                    .Where(w => !w.WorkSessionId.HasValue
                        && string.Equals(w.RegisterId, s.RegisterId, StringComparison.OrdinalIgnoreCase)
                        && w.CreatedAt >= previousClosedEndTime.Value
                        && w.CreatedAt <= s.StartTime)
                    .Sum(w => w.Amount)
                : 0m;

            var expectedHandoverBaseline = previousEndCash.HasValue
                ? previousEndCash.Value - betweenWithdrawn
                : (decimal?)null;

            var handoverDiff = expectedHandoverBaseline.HasValue
                ? s.StartCash - expectedHandoverBaseline.Value
                : 0m;

            var hasVariance = handoverDiff != 0m || (s.Status == WorkSessionStatus.Closed && s.CashVariance != 0m);

            if (s.StartTime >= startDt && s.StartTime <= endDt && (!diffOnly || hasVariance))
            {
                decimal cashSales = s.CashSales;
                decimal transferSales = s.TransferSales;
                decimal totalSales = s.TotalSales;
                decimal expectedCash = s.ExpectedCash;

                if (s.Status == WorkSessionStatus.Open)
                {
                    var liveSales = await ComputeSessionSalesAsync(db, s.Id);
                    cashSales = liveSales.CashSales;
                    transferSales = liveSales.TransferSales;
                    totalSales = cashSales + transferSales;
                    expectedCash = s.StartCash + cashSales - inShiftWithdrawn;
                }

                rows.Add(new CashFlowRowDto(
                    s.Id,
                    s.User?.FullName ?? "N/A",
                    s.StartTime,
                    s.EndTime,
                    s.Status,
                    previousEndCash,
                    s.StartCash,
                    handoverDiff,
                    cashSales,
                    transferSales,
                    totalSales,
                    expectedCash,
                    s.EndCash,
                    s.CashVariance,
                    s.Note,
                    inShiftWithdrawn,
                    s.RegisterId));
            }

            if (s.Status == WorkSessionStatus.Closed)
                lastClosedByRegister[s.RegisterId] = s;
        }

        rows.Reverse();
        return rows;
    }

    public async Task<ServiceResult<CashTransactionDto>> WithdrawCashAsync(int adminUserId, AdminWithdrawCashRequest request)
    {
        if (request.Amount <= 0)
            return ServiceResult<CashTransactionDto>.Fail("Số tiền rút phải lớn hơn 0.");

        if (string.IsNullOrWhiteSpace(request.Reason))
            return ServiceResult<CashTransactionDto>.Fail("Vui lòng nhập lý do rút tiền.");

        await using var db = await _dbFactory.CreateDbContextAsync();
        await using var tx = await db.BeginWriteTransactionAsync();

        var admin = await db.Users.FirstOrDefaultAsync(u => u.Id == adminUserId && u.IsActive);
        if (admin is null || admin.Role != UserRole.Admin)
            return ServiceResult<CashTransactionDto>.Fail("Chỉ Admin mới có quyền rút tiền từ két.");

        var openSession = await OpenSessions(db).SingleOrDefaultAsync();
        if (request.ExpectedOpenSessionId is int expectedId && expectedId != (openSession?.Id ?? 0))
            return ServiceResult<CashTransactionDto>.Fail("Ca của két đã thay đổi. Vui lòng kiểm tra lại trước khi rút tiền.");

        int? workSessionId;
        decimal availableCash;

        if (openSession is not null)
        {
            var sales = await ComputeSessionSalesAsync(db, openSession.Id);
            var withdrawn = await ComputeSessionWithdrawnAsync(db, openSession.Id);
            availableCash = openSession.StartCash + sales.CashSales - withdrawn;
            workSessionId = openSession.Id;
        }
        else
        {
            var lastClosed = await db.WorkSessions.AsNoTracking()
                .Where(ws => ws.RegisterId == _registerId && ws.Status == WorkSessionStatus.Closed)
                .OrderByDescending(ws => ws.Id)
                .FirstOrDefaultAsync();

            if (lastClosed is null)
                return ServiceResult<CashTransactionDto>.Fail("Két hiện tại chưa có tiền mặt để rút (chưa có ca mở hoặc ca đã chốt).");

            var gapStart = lastClosed.EndTime ?? lastClosed.StartTime;
            var betweenWithdrawn = (await db.CashTransactions.AsNoTracking()
                .Where(ct => ct.WorkSessionId == null
                    && ct.RegisterId == _registerId
                    && ct.Type == CashTransactionType.AdminWithdrawal
                    && ct.CreatedAt >= gapStart)
                .Select(ct => ct.Amount)
                .ToListAsync())
                .Sum();

            availableCash = lastClosed.EndCash - betweenWithdrawn;
            workSessionId = null;
        }

        if (request.Amount > availableCash)
        {
            return ServiceResult<CashTransactionDto>.Fail(
                $"Số tiền rút ({request.Amount:N0} đ) vượt quá tiền mặt hiện có trong két ({availableCash:N0} đ).");
        }

        var entity = new CashTransaction
        {
            WorkSessionId = workSessionId,
            UserId = adminUserId,
            RegisterId = _registerId,
            Type = CashTransactionType.AdminWithdrawal,
            Amount = request.Amount,
            Reason = request.Reason.Trim(),
            CreatedAt = await GetCurrentTimeAsync(db)
        };

        db.CashTransactions.Add(entity);
        await db.SaveChangesAsync();
        await tx.CommitAsync();

        return ServiceResult<CashTransactionDto>.Ok(
            new CashTransactionDto(
                entity.Id,
                entity.WorkSessionId,
                entity.UserId,
                admin.FullName,
                entity.Type,
                entity.Amount,
                entity.Reason,
                entity.CreatedAt,
                entity.RegisterId),
            "Đã ghi nhận rút tiền khỏi két.");
    }

    public async Task<IReadOnlyList<CashTransactionDto>> GetCashTransactionsAsync(DateOnly startDate, DateOnly endDate)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var startDt = startDate.ToDateTime(TimeOnly.MinValue);
        var endDt = endDate.ToDateTime(TimeOnly.MaxValue);

        var list = await db.CashTransactions.AsNoTracking()
            .Include(ct => ct.User)
            .Where(ct => ct.CreatedAt >= startDt && ct.CreatedAt <= endDt)
            .OrderByDescending(ct => ct.CreatedAt)
            .ThenByDescending(ct => ct.Id)
            .ToListAsync();

        return list.Select(ct => new CashTransactionDto(
            ct.Id,
            ct.WorkSessionId,
            ct.UserId,
            ct.User?.FullName ?? "N/A",
            ct.Type,
            ct.Amount,
            ct.Reason,
            ct.CreatedAt,
            ct.RegisterId)).ToList();
    }

    private IQueryable<WorkSession> OpenSessions(CoffeeDbContext db) =>
        db.WorkSessions.Where(ws => ws.RegisterId == _registerId && ws.Status == WorkSessionStatus.Open);

    private static async Task<DateTime> GetCurrentTimeAsync(CoffeeDbContext db) =>
        db.Database.IsSqlServer()
            ? await db.Database.SqlQueryRaw<DateTime>("SELECT SYSDATETIME() AS [Value]").SingleAsync()
            : DateTime.Now;

    private static async Task<decimal> ComputeSessionWithdrawnAsync(CoffeeDbContext db, int sessionId)
    {
        var amounts = await db.CashTransactions.AsNoTracking()
            .Where(ct => ct.WorkSessionId == sessionId && ct.Type == CashTransactionType.AdminWithdrawal)
            .Select(ct => ct.Amount)
            .ToListAsync();

        return amounts.Sum();
    }

    private static async Task<(decimal CashSales, decimal TransferSales, int OrderCount)> ComputeSessionSalesAsync(
        CoffeeDbContext db,
        int sessionId)
    {
        var paidOrders = await db.Orders.AsNoTracking()
            .Where(o => o.WorkSessionId == sessionId && o.Status == OrderStatus.Paid)
            .Select(o => new { o.PaymentMethod, o.FinalAmount })
            .ToListAsync();

        decimal cash = 0m;
        decimal transfer = 0m;
        foreach (var order in paidOrders)
        {
            if (order.PaymentMethod == PaymentMethod.Cash)
                cash += order.FinalAmount;
            else
                transfer += order.FinalAmount;
        }

        return (cash, transfer, paidOrders.Count);
    }

    private static WorkSessionDto MapDto(WorkSession ws) => new(
        ws.Id,
        ws.UserId,
        ws.User?.FullName ?? "N/A",
        ws.StartTime,
        ws.EndTime,
        ws.StartCash,
        ws.EndCash,
        ws.CashSales,
        ws.TransferSales,
        ws.TotalSales,
        ws.ExpectedCash,
        ws.CashVariance,
        ws.Note,
        ws.Status,
        ws.RegisterId,
        ws.ClosedByUserId);
}
