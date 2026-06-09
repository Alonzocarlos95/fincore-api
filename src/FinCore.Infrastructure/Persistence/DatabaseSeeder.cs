using FinCore.Application.Interfaces;
using FinCore.Domain.Entities;
using FinCore.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FinCore.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    private static readonly Guid AdminUserId = Guid.Parse("11111111-1111-1111-1111-111111111000");

    private static readonly Guid Account1Id = Guid.Parse("11111111-1111-1111-1111-111111111001");
    private static readonly Guid Account2Id = Guid.Parse("11111111-1111-1111-1111-111111111002");
    private static readonly Guid Account3Id = Guid.Parse("11111111-1111-1111-1111-111111111003");
    private static readonly Guid Account4Id = Guid.Parse("11111111-1111-1111-1111-111111111004");
    private static readonly Guid Account5Id = Guid.Parse("11111111-1111-1111-1111-111111111005");

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        await context.Database.MigrateAsync();

        if (!await context.Users.AnyAsync())
        {
            context.Users.Add(new User
            {
                Id = AdminUserId,
                Username = "admin",
                PasswordHash = passwordHasher.Hash("Admin123!"),
                CreatedAt = SeedDates.Base
            });

            logger.LogInformation("Usuario admin creado (admin / Admin123!).");
        }

        if (!await context.Accounts.AnyAsync())
        {
            var accounts = CreateAccounts();
            context.Accounts.AddRange(accounts);
            logger.LogInformation("5 cuentas de ejemplo creadas.");
        }

        if (!await context.Transactions.AnyAsync())
        {
            var transactions = CreateTransactions();
            context.Transactions.AddRange(transactions);
            logger.LogInformation("10 transacciones de ejemplo creadas.");
        }

        if (!await context.AuditLogs.AnyAsync())
        {
            var auditLogs = CreateAuditLogs();
            context.AuditLogs.AddRange(auditLogs);
            logger.LogInformation("Registros de auditoría de ejemplo creados.");
        }

        await context.SaveChangesAsync();
    }

    private static IReadOnlyList<Account> CreateAccounts()
    {
        return
        [
            new Account
            {
                Id = Account1Id,
                AccountNumber = "ACC-001",
                HolderName = "María González",
                Currency = "USD",
                Balance = 9700m,
                Status = AccountStatus.Active,
                CreatedAt = SeedDates.Base,
                UpdatedAt = SeedDates.Base
            },
            new Account
            {
                Id = Account2Id,
                AccountNumber = "ACC-002",
                HolderName = "Carlos Ruiz",
                Currency = "USD",
                Balance = 5300m,
                Status = AccountStatus.Active,
                CreatedAt = SeedDates.Base,
                UpdatedAt = SeedDates.Base
            },
            new Account
            {
                Id = Account3Id,
                AccountNumber = "ACC-003",
                HolderName = "Ana Pérez",
                Currency = "EUR",
                Balance = 7500m,
                Status = AccountStatus.Active,
                CreatedAt = SeedDates.Base,
                UpdatedAt = SeedDates.Base
            },
            new Account
            {
                Id = Account4Id,
                AccountNumber = "ACC-004",
                HolderName = "Luis Martínez",
                Currency = "EUR",
                Balance = 3500m,
                Status = AccountStatus.Active,
                CreatedAt = SeedDates.Base,
                UpdatedAt = SeedDates.Base
            },
            new Account
            {
                Id = Account5Id,
                AccountNumber = "ACC-005",
                HolderName = "Empresa FinCore",
                Currency = "USD",
                Balance = 15000m,
                Status = AccountStatus.Inactive,
                CreatedAt = SeedDates.Base,
                UpdatedAt = SeedDates.Base
            }
        ];
    }

    private static IReadOnlyList<Transaction> CreateTransactions()
    {
        return
        [
            new Transaction
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222001"),
                SourceAccountId = Account1Id,
                DestinationAccountId = Account2Id,
                Type = TransactionType.Debit,
                Amount = 500m,
                Status = TransactionStatus.Completed,
                CreatedAt = SeedDates.Day1
            },
            new Transaction
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222002"),
                SourceAccountId = Account2Id,
                DestinationAccountId = Account1Id,
                Type = TransactionType.Credit,
                Amount = 200m,
                Status = TransactionStatus.Completed,
                CreatedAt = SeedDates.Day2
            },
            new Transaction
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222003"),
                SourceAccountId = Account3Id,
                DestinationAccountId = Account4Id,
                Type = TransactionType.Debit,
                Amount = 1000m,
                Status = TransactionStatus.Completed,
                CreatedAt = SeedDates.Day3
            },
            new Transaction
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222004"),
                SourceAccountId = Account4Id,
                DestinationAccountId = Account3Id,
                Type = TransactionType.Credit,
                Amount = 500m,
                Status = TransactionStatus.Completed,
                CreatedAt = SeedDates.Day4
            },
            new Transaction
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222005"),
                SourceAccountId = Account1Id,
                DestinationAccountId = Account2Id,
                Type = TransactionType.Debit,
                Amount = 100m,
                Status = TransactionStatus.Pending,
                CreatedAt = SeedDates.Day5
            },
            new Transaction
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222006"),
                SourceAccountId = Account3Id,
                DestinationAccountId = Account4Id,
                Type = TransactionType.Debit,
                Amount = 200m,
                Status = TransactionStatus.Pending,
                CreatedAt = SeedDates.Day6
            },
            new Transaction
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222007"),
                SourceAccountId = Account2Id,
                DestinationAccountId = Account1Id,
                Type = TransactionType.Credit,
                Amount = 50m,
                Status = TransactionStatus.Pending,
                CreatedAt = SeedDates.Day7
            },
            new Transaction
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222008"),
                SourceAccountId = Account1Id,
                DestinationAccountId = Account2Id,
                Type = TransactionType.Debit,
                Amount = 300m,
                Status = TransactionStatus.Rejected,
                CreatedAt = SeedDates.Day8
            },
            new Transaction
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222009"),
                SourceAccountId = Account3Id,
                DestinationAccountId = Account4Id,
                Type = TransactionType.Debit,
                Amount = 150m,
                Status = TransactionStatus.Rejected,
                CreatedAt = SeedDates.Day9
            },
            new Transaction
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222010"),
                SourceAccountId = Account2Id,
                DestinationAccountId = Account1Id,
                Type = TransactionType.Credit,
                Amount = 1000m,
                Status = TransactionStatus.Rejected,
                CreatedAt = SeedDates.Day10
            }
        ];
    }

    private static IReadOnlyList<AuditLog> CreateAuditLogs()
    {
        return
        [
            new AuditLog
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333001"),
                TransactionId = Guid.Parse("22222222-2222-2222-2222-222222222001"),
                PerformedBy = "admin",
                PreviousStatus = TransactionStatus.Pending,
                NewStatus = TransactionStatus.Completed,
                Timestamp = SeedDates.Day1.AddHours(2)
            },
            new AuditLog
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333002"),
                TransactionId = Guid.Parse("22222222-2222-2222-2222-222222222002"),
                PerformedBy = "admin",
                PreviousStatus = TransactionStatus.Pending,
                NewStatus = TransactionStatus.Completed,
                Timestamp = SeedDates.Day2.AddHours(2)
            },
            new AuditLog
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333003"),
                TransactionId = Guid.Parse("22222222-2222-2222-2222-222222222003"),
                PerformedBy = "admin",
                PreviousStatus = TransactionStatus.Pending,
                NewStatus = TransactionStatus.Completed,
                Timestamp = SeedDates.Day3.AddHours(2)
            },
            new AuditLog
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333004"),
                TransactionId = Guid.Parse("22222222-2222-2222-2222-222222222004"),
                PerformedBy = "admin",
                PreviousStatus = TransactionStatus.Pending,
                NewStatus = TransactionStatus.Completed,
                Timestamp = SeedDates.Day4.AddHours(2)
            },
            new AuditLog
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333005"),
                TransactionId = Guid.Parse("22222222-2222-2222-2222-222222222008"),
                PerformedBy = "admin",
                PreviousStatus = TransactionStatus.Pending,
                NewStatus = TransactionStatus.Rejected,
                Timestamp = SeedDates.Day8.AddHours(2)
            },
            new AuditLog
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333006"),
                TransactionId = Guid.Parse("22222222-2222-2222-2222-222222222009"),
                PerformedBy = "admin",
                PreviousStatus = TransactionStatus.Pending,
                NewStatus = TransactionStatus.Rejected,
                Timestamp = SeedDates.Day9.AddHours(2)
            },
            new AuditLog
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333007"),
                TransactionId = Guid.Parse("22222222-2222-2222-2222-222222222010"),
                PerformedBy = "admin",
                PreviousStatus = TransactionStatus.Pending,
                NewStatus = TransactionStatus.Rejected,
                Timestamp = SeedDates.Day10.AddHours(2)
            }
        ];
    }

    private static class SeedDates
    {
        public static readonly DateTime Base = new(2026, 1, 15, 10, 0, 0, DateTimeKind.Utc);
        public static readonly DateTime Day1 = new(2026, 2, 1, 9, 0, 0, DateTimeKind.Utc);
        public static readonly DateTime Day2 = new(2026, 2, 2, 9, 0, 0, DateTimeKind.Utc);
        public static readonly DateTime Day3 = new(2026, 2, 3, 9, 0, 0, DateTimeKind.Utc);
        public static readonly DateTime Day4 = new(2026, 2, 4, 9, 0, 0, DateTimeKind.Utc);
        public static readonly DateTime Day5 = new(2026, 2, 5, 9, 0, 0, DateTimeKind.Utc);
        public static readonly DateTime Day6 = new(2026, 2, 6, 9, 0, 0, DateTimeKind.Utc);
        public static readonly DateTime Day7 = new(2026, 2, 7, 9, 0, 0, DateTimeKind.Utc);
        public static readonly DateTime Day8 = new(2026, 2, 8, 9, 0, 0, DateTimeKind.Utc);
        public static readonly DateTime Day9 = new(2026, 2, 9, 9, 0, 0, DateTimeKind.Utc);
        public static readonly DateTime Day10 = new(2026, 2, 10, 9, 0, 0, DateTimeKind.Utc);
    }
}
