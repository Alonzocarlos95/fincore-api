using FinCore.Application.Interfaces;
using FinCore.Domain.Entities;
using FinCore.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FinCore.Infrastructure.Persistence;

public static class DatabaseSeeder
{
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
                Id = Guid.NewGuid(),
                Username = "admin",
                PasswordHash = passwordHasher.Hash("Admin123!"),
                CreatedAt = DateTime.UtcNow
            });

            logger.LogInformation("Usuario admin creado (admin / Admin123!).");
        }

        if (!await context.Accounts.AnyAsync())
        {
            var now = DateTime.UtcNow;
            var account1 = new Account
            {
                Id = Guid.NewGuid(),
                AccountNumber = "ACC-001",
                HolderName = "María González",
                Currency = "USD",
                Balance = 10000m,
                Status = AccountStatus.Active,
                CreatedAt = now,
                UpdatedAt = now
            };

            var account2 = new Account
            {
                Id = Guid.NewGuid(),
                AccountNumber = "ACC-002",
                HolderName = "Carlos Ruiz",
                Currency = "USD",
                Balance = 5000m,
                Status = AccountStatus.Active,
                CreatedAt = now,
                UpdatedAt = now
            };

            var account3 = new Account
            {
                Id = Guid.NewGuid(),
                AccountNumber = "ACC-003",
                HolderName = "Ana Pérez",
                Currency = "EUR",
                Balance = 2500m,
                Status = AccountStatus.Active,
                CreatedAt = now,
                UpdatedAt = now
            };

            context.Accounts.AddRange(account1, account2, account3);
            logger.LogInformation("Cuentas de ejemplo creadas.");
        }

        await context.SaveChangesAsync();
    }
}
