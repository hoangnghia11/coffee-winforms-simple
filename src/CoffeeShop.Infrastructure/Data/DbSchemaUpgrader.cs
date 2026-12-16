using Microsoft.EntityFrameworkCore;

namespace CoffeeShop.Infrastructure.Data;

public static class DbSchemaUpgrader
{
    public static async Task EnsureLatestSchemaAsync(CoffeeDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (!db.Database.IsSqlServer())
            return;

        await using var transaction = await db.BeginWriteTransactionAsync();
        const string upgradeSql = """
            IF OBJECT_ID(N'[dbo].[CashTransactions]', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[CashTransactions] (
                    [Id] int NOT NULL IDENTITY,
                    [WorkSessionId] int NULL,
                    [UserId] int NOT NULL,
                    [RegisterId] nvarchar(32) NOT NULL DEFAULT N'MAIN',
                    [Type] int NOT NULL,
                    [Amount] decimal(18,2) NOT NULL,
                    [Reason] nvarchar(500) NOT NULL,
                    [CreatedAt] datetime2 NOT NULL,
                    CONSTRAINT [PK_CashTransactions] PRIMARY KEY ([Id]),
                    CONSTRAINT [FK_CashTransactions_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE NO ACTION,
                    CONSTRAINT [FK_CashTransactions_WorkSessions_WorkSessionId] FOREIGN KEY ([WorkSessionId]) REFERENCES [dbo].[WorkSessions] ([Id]) ON DELETE NO ACTION
                );
                CREATE INDEX [IX_CashTransactions_CreatedAt] ON [dbo].[CashTransactions] ([CreatedAt]);
                CREATE INDEX [IX_CashTransactions_UserId] ON [dbo].[CashTransactions] ([UserId]);
                CREATE INDEX [IX_CashTransactions_WorkSessionId] ON [dbo].[CashTransactions] ([WorkSessionId]);
            END;

            IF COL_LENGTH(N'dbo.WorkSessions', N'RegisterId') IS NULL
                ALTER TABLE [dbo].[WorkSessions] ADD [RegisterId] nvarchar(32) NOT NULL DEFAULT N'MAIN';

            IF COL_LENGTH(N'dbo.WorkSessions', N'ClosedByUserId') IS NULL
            BEGIN
                ALTER TABLE [dbo].[WorkSessions] ADD [ClosedByUserId] int NULL CONSTRAINT [FK_WorkSessions_Users_ClosedByUserId] REFERENCES [dbo].[Users] ([Id]);
                EXEC(N'CREATE INDEX [IX_WorkSessions_ClosedByUserId] ON [dbo].[WorkSessions] ([ClosedByUserId]);');
            END;

            IF COL_LENGTH(N'dbo.CashTransactions', N'RegisterId') IS NULL
                ALTER TABLE [dbo].[CashTransactions] ADD [RegisterId] nvarchar(32) NOT NULL DEFAULT N'MAIN';

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.CashTransactions') AND name = N'IX_CashTransactions_UserId')
                EXEC(N'CREATE INDEX [IX_CashTransactions_UserId] ON [dbo].[CashTransactions] ([UserId]);');

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.WorkSessions') AND name = N'IX_WorkSessions_RegisterId')
            BEGIN
                EXEC(N'
                    ;WITH DuplicateOpen AS (
                        SELECT
                            ws.[Id],
                            ROW_NUMBER() OVER (PARTITION BY ws.[RegisterId] ORDER BY ws.[Id] DESC) AS [rn]
                        FROM [dbo].[WorkSessions] AS ws
                        WHERE ws.[Status] = 1
                    ),
                    OrderTotals AS (
                        SELECT
                            o.[WorkSessionId],
                            SUM(CASE WHEN o.[PaymentMethod] = 1 THEN o.[FinalAmount] ELSE CAST(0 AS decimal(18,2)) END) AS [CashSales],
                            SUM(CASE WHEN o.[PaymentMethod] <> 1 THEN o.[FinalAmount] ELSE CAST(0 AS decimal(18,2)) END) AS [TransferSales]
                        FROM [dbo].[Orders] AS o
                        WHERE o.[Status] = 1 AND o.[WorkSessionId] IS NOT NULL
                        GROUP BY o.[WorkSessionId]
                    ),
                    WithdrawnTotals AS (
                        SELECT
                            ct.[WorkSessionId],
                            SUM(ct.[Amount]) AS [Withdrawn]
                        FROM [dbo].[CashTransactions] AS ct
                        WHERE ct.[Type] = 1 AND ct.[WorkSessionId] IS NOT NULL
                        GROUP BY ct.[WorkSessionId]
                    )
                    UPDATE ws
                    SET
                        [Status] = 2,
                        [EndTime] = COALESCE(ws.[EndTime], SYSDATETIME()),
                        [CashSales] = COALESCE(ot.[CashSales], CAST(0 AS decimal(18,2))),
                        [TransferSales] = COALESCE(ot.[TransferSales], CAST(0 AS decimal(18,2))),
                        [TotalSales] = COALESCE(ot.[CashSales], CAST(0 AS decimal(18,2))) + COALESCE(ot.[TransferSales], CAST(0 AS decimal(18,2))),
                        [ExpectedCash] = ws.[StartCash] + COALESCE(ot.[CashSales], CAST(0 AS decimal(18,2))) - COALESCE(wt.[Withdrawn], CAST(0 AS decimal(18,2))),
                        [EndCash] = ws.[StartCash] + COALESCE(ot.[CashSales], CAST(0 AS decimal(18,2))) - COALESCE(wt.[Withdrawn], CAST(0 AS decimal(18,2))),
                        [CashVariance] = CAST(0 AS decimal(18,2)),
                        [Note] = CASE
                            WHEN NULLIF(LTRIM(RTRIM(ws.[Note])), N'''') IS NULL
                                THEN N''Hệ thống tự chốt ca trùng khi nâng cấp cơ sở dữ liệu.''
                            ELSE LEFT(ws.[Note] + N'' | Hệ thống tự chốt ca trùng khi nâng cấp cơ sở dữ liệu.'', 500)
                        END
                    FROM [dbo].[WorkSessions] AS ws
                    INNER JOIN DuplicateOpen AS d ON d.[Id] = ws.[Id] AND d.[rn] > 1
                    LEFT JOIN OrderTotals AS ot ON ot.[WorkSessionId] = ws.[Id]
                    LEFT JOIN WithdrawnTotals AS wt ON wt.[WorkSessionId] = ws.[Id];
                ');
                EXEC(N'CREATE UNIQUE INDEX [IX_WorkSessions_RegisterId] ON [dbo].[WorkSessions] ([RegisterId]) WHERE [Status] = 1;');
            END;
            """;

        await db.Database.ExecuteSqlRawAsync(upgradeSql);
        await transaction.CommitAsync();
    }
}
