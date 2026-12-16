using CoffeeShop.Application.Common;
using CoffeeShop.Application.DTOs;
using CoffeeShop.Domain.Enums;
using CoffeeShop.Infrastructure.Data;
using CoffeeShop.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShop.Tests;

[Trait("Category", "SqlServer")]
public class SqlServerSchemaVerificationTests
{
    private static string BuildConnectionString(string database, bool includeRuntimeOptions = true)
    {
        var server = Environment.GetEnvironmentVariable("COFFEESHOP_TEST_SQLSERVER_SERVER");
        server = string.IsNullOrWhiteSpace(server) ? "." : server.Trim();
        var baseConn = $"Server={server};Database={database};Trusted_Connection=True;TrustServerCertificate=True;";
        return includeRuntimeOptions
            ? $"{baseConn}MultipleActiveResultSets=True;Connect Timeout=15"
            : baseConn;
    }

    [Fact]
    public void SqlServerModel_GeneratesValidCreateScript_WithoutMultipleCascadePaths()
    {
        var options = new DbContextOptionsBuilder<CoffeeDbContext>()
            .UseSqlServer(BuildConnectionString("CoffeeShopDb", includeRuntimeOptions: false))
            .Options;

        using var db = new CoffeeDbContext(options);
        var ddl = db.Database.GenerateCreateScript();

        Assert.False(string.IsNullOrWhiteSpace(ddl));

        string[] expectedTables =
        [
            "CREATE TABLE [Categories]",
            "CREATE TABLE [Products]",
            "CREATE TABLE [Ingredients]",
            "CREATE TABLE [RecipeItems]",
            "CREATE TABLE [Users]",
            "CREATE TABLE [WorkSchedules]",
            "CREATE TABLE [WorkSessions]",
            "CREATE TABLE [Vouchers]",
            "CREATE TABLE [Orders]",
            "CREATE TABLE [OrderItems]",
            "CREATE TABLE [InventoryTransactions]",
            "CREATE TABLE [CashTransactions]"
        ];

        foreach (var tableSql in expectedTables)
            Assert.Contains(tableSql, ddl);
    }

    [Fact]
    public async Task SqlServer_ConcurrentRegisters_KeepActorsShiftsAndCashSeparate()
    {
        var dbName = $"CoffeeShopDb_Test_{Guid.NewGuid():N}";
        var options = new DbContextOptionsBuilder<CoffeeDbContext>()
            .UseSqlServer(BuildConnectionString(dbName))
            .Options;
        var factory = new SqlServerDbContextFactory(options);
        await using var db = factory.CreateDbContext();

        try
        {
            await DbSchemaUpgrader.EnsureLatestSchemaAsync(db);
            await DbSeeder.SeedAsync(db);
            var staff = await db.Users.SingleAsync(u => u.Username == "staff");
            var admin = await db.Users.SingleAsync(u => u.Username == "admin");
            var second = await new UserScheduleService(factory).SaveUserAsync(
                new SaveUserRequest(null, "Ca viên thứ hai", "staff2", "123456", UserRole.Staff, true));
            Assert.True(second.Success, second.Message);
            var secondId = second.Data!.Id;
            var configA = new AppSettings { RegisterId = "POS-A" };
            var configB = new AppSettings { RegisterId = "POS-B" };
            var shiftA = new ShiftService(factory, configA);
            var shiftB = new ShiftService(factory, configB);
            var orderA = new OrderService(factory, configA);
            var orderB = new OrderService(factory, configB);

            var starts = await Task.WhenAll(
                shiftA.StartShiftAsync(staff.Id, 100000m),
                shiftA.StartShiftAsync(secondId, 100000m),
                shiftB.StartShiftAsync(staff.Id, 250000m));
            var a = Assert.Single(starts.Take(2), r => r.Success).Data!;
            var b = Assert.IsType<WorkSessionDto>(starts[2].Data);
            var actingStaff = a.UserId == staff.Id ? secondId : staff.Id;
            Assert.Equal(a.Id, (await shiftA.GetActiveSessionAsync(actingStaff))!.Id);
            Assert.Equal(b.Id, (await shiftB.GetAnyActiveSessionAsync())!.Id);

            var coffeeId = await db.Products.Where(p => p.Name == "Cà phê Đen").Select(p => p.Id).SingleAsync();
            var recipe = await db.RecipeItems.AsNoTracking().Include(r => r.Ingredient).SingleAsync(r => r.ProductId == coffeeId);
            var stockBefore = recipe.Ingredient!.Quantity;
            var sale = new CheckoutRequest(actingStaff, PaymentMethod.Cash, null, null, [new CartItemRequest(coffeeId, 1)], a.Id);
            Assert.False((await orderB.CheckoutAsync(sale)).Success);

            var paid = await Task.WhenAll(orderA.CheckoutAsync(sale), orderB.CheckoutAsync(sale with { UserId = staff.Id, WorkSessionId = b.Id }));
            Assert.All(paid, order => Assert.True(order.Success, order.Message));
            Assert.Equal(actingStaff, paid[0].Data!.UserId);
            Assert.Equal(a.Id, paid[0].Data!.WorkSessionId);
            Assert.Equal(b.Id, paid[1].Data!.WorkSessionId);
            Assert.Equal(25000m, (await shiftA.GetAnyActiveSessionAsync())!.CashSales);
            Assert.Equal(25000m, (await shiftB.GetAnyActiveSessionAsync())!.CashSales);
            var stock = await db.Ingredients.AsNoTracking().SingleAsync(i => i.Id == recipe.IngredientId);
            Assert.Equal(stockBefore - 2 * recipe.QuantityRequired, stock.Quantity);

            Assert.False((await shiftB.EndShiftAsync(staff.Id, 275000m, null, a.Id)).Success);
            var closed = await shiftA.EndShiftAsync(actingStaff, 125000m, null, a.Id);
            Assert.Equal(actingStaff, closed.Data!.ClosedByUserId);
            Assert.False((await orderA.CheckoutAsync(sale)).Success);
            Assert.True((await shiftA.WithdrawCashAsync(admin.Id, new AdminWithdrawCashRequest(10000m, "Rút sau ca", 0))).Success);
            var next = await shiftA.StartShiftAsync(actingStaff, 115000m);
            Assert.True(next.Success, next.Message);
            Assert.False((await orderA.CheckoutAsync(sale)).Success);

            var today = DateOnly.FromDateTime(DateTime.Today);
            var rows = await shiftA.GetCashFlowAsync(today, today);
            Assert.Equal(0m, rows.Single(r => r.SessionId == next.Data!.Id).HandoverDiff);
            Assert.Null(rows.Single(r => r.SessionId == b.Id).PreviousEndCash);
            Assert.Equal(275000m, rows.Single(r => r.SessionId == b.Id).ExpectedCash);
            Assert.Equal("POS-A", Assert.Single(await shiftA.GetCashTransactionsAsync(today, today)).RegisterId);
        }
        finally
        {
            await db.Database.EnsureDeletedAsync();
        }
    }

    [Fact]
    public async Task SqlServer_LiveEndToEnd_CreateSeedCheckoutCancelAndReport()
    {
        var dbName = $"CoffeeShopDb_Test_{Guid.NewGuid():N}";
        var connStr = BuildConnectionString(dbName);
        var options = new DbContextOptionsBuilder<CoffeeDbContext>()
            .UseSqlServer(connStr)
            .Options;

        IDbContextFactory<CoffeeDbContext> factory = new SqlServerDbContextFactory(options);

        try
        {
            await using (var db = await factory.CreateDbContextAsync())
            {
                await db.Database.EnsureCreatedAsync();
                await DbSeeder.SeedAsync(db);
                await DbSeeder.SeedAsync(db); // idempotent
            }

            var settings = new AppSettings { EnforceStaffSchedule = true };
            var authSvc = new AuthService(factory, settings);
            var shiftSvc = new ShiftService(factory);
            var menuSvc = new MenuService(factory);
            var orderSvc = new OrderService(factory);
            var invSvc = new InventoryService(factory);
            var reportSvc = new ReportService(factory);

            var adminLogin = await authSvc.LoginAsync("admin", "123456", DateTime.Today.AddHours(10));
            Assert.True(adminLogin.Success);
            var adminId = adminLogin.User!.Id;

            var startRes = await shiftSvc.StartShiftAsync(adminId, 500000m);
            Assert.True(startRes.Success);

            var latte = (await menuSvc.GetProductsAsync()).Single(p => p.Name == "Latte Đá");
            var order1 = await orderSvc.CheckoutAsync(new CheckoutRequest(adminId, PaymentMethod.Cash, "WELCOME", null, [new CartItemRequest(latte.Id, 2)]));
            var order2 = await orderSvc.CheckoutAsync(new CheckoutRequest(adminId, PaymentMethod.Transfer, null, null, [new CartItemRequest(latte.Id, 1)]));
            Assert.True(order1.Success && order2.Success);

            Assert.True((await orderSvc.CancelOrderAsync(order2.Data!.Id, adminId, "SQL Server integration cancel")).Success);

            var coffeeBean = (await invSvc.GetIngredientsAsync("Hạt Cà phê")).Single();
            Assert.True((await invSvc.ImportStockAsync(new ImportStockRequest(coffeeBean.Id, 1000m, 300000m, "SQL test"), adminId)).Success);

            // Verify schema upgrader is idempotent on an existing SQL Server database
            await using (var upgradeDb = await factory.CreateDbContextAsync())
            {
                await DbSchemaUpgrader.EnsureLatestSchemaAsync(upgradeDb);
            }

            var today = DateOnly.FromDateTime(DateTime.Today);
            var report = await reportSvc.GetFinancialReportAsync(today, today);
            Assert.Equal(1, report.TotalOrders);
            Assert.Equal(81000m, report.TotalRevenue);

            var withdrawRes = await shiftSvc.WithdrawCashAsync(adminId, new AdminWithdrawCashRequest(31000m, "SQL Server Admin rút két"));
            Assert.True(withdrawRes.Success);

            var endRes = await shiftSvc.EndShiftAsync(adminId, 550000m, "SQL Server E2E");
            Assert.True(endRes.Success);
            Assert.Equal(0m, endRes.Data!.CashVariance);

            var cashFlow = await shiftSvc.GetCashFlowAsync(today, today);
            Assert.Single(cashFlow);
            Assert.Equal(31000m, cashFlow[0].CashWithdrawn);

            var cashLogs = await shiftSvc.GetCashTransactionsAsync(today, today);
            Assert.Single(cashLogs);
            Assert.Equal(31000m, cashLogs[0].Amount);
            Assert.Equal("SQL Server Admin rút két", cashLogs[0].Reason);

            // Exercise the upgrade against the old columns with real sales and cash history in place.
            await using var legacyDb = await factory.CreateDbContextAsync();
            await legacyDb.Database.ExecuteSqlRawAsync("""
                DROP INDEX [IX_WorkSessions_RegisterId] ON [dbo].[WorkSessions];
                DROP INDEX [IX_WorkSessions_ClosedByUserId] ON [dbo].[WorkSessions];
                ALTER TABLE [dbo].[WorkSessions] DROP CONSTRAINT [FK_WorkSessions_Users_ClosedByUserId];
                DECLARE @shiftDefault sysname = OBJECT_NAME((SELECT default_object_id FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.WorkSessions') AND name = N'RegisterId'));
                DECLARE @cashDefault sysname = OBJECT_NAME((SELECT default_object_id FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.CashTransactions') AND name = N'RegisterId'));
                EXEC(N'ALTER TABLE [dbo].[WorkSessions] DROP CONSTRAINT ' + @shiftDefault);
                EXEC(N'ALTER TABLE [dbo].[CashTransactions] DROP CONSTRAINT ' + @cashDefault);
                ALTER TABLE [dbo].[WorkSessions] DROP COLUMN [RegisterId], [ClosedByUserId];
                ALTER TABLE [dbo].[CashTransactions] DROP COLUMN [RegisterId];
                """);
            await DbSchemaUpgrader.EnsureLatestSchemaAsync(legacyDb);
            var migrated = Assert.Single(await shiftSvc.GetCashFlowAsync(today, today));
            Assert.Equal("MAIN", migrated.RegisterId);
            Assert.Equal(31000m, migrated.CashWithdrawn);
            Assert.Equal("MAIN", Assert.Single(await shiftSvc.GetCashTransactionsAsync(today, today)).RegisterId);
        }
        finally
        {
            await using var cleanupDb = await factory.CreateDbContextAsync();
            await cleanupDb.Database.EnsureDeletedAsync();
        }
    }

    private sealed class SqlServerDbContextFactory : IDbContextFactory<CoffeeDbContext>
    {
        private readonly DbContextOptions<CoffeeDbContext> _options;
        public SqlServerDbContextFactory(DbContextOptions<CoffeeDbContext> options) => _options = options;
        public CoffeeDbContext CreateDbContext() => new(_options);
    }
}
