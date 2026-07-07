using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MoneyTransfer.Domain.Entities;

namespace MoneyTransfer.Infrastructure.Persistence.Seeds;

/// <summary>
/// Seeds initial mock data on first startup (only if the Accounts table is empty).
/// </summary>
public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext db, ILogger logger)
    {
        if (await db.Accounts.AnyAsync())
        {
            logger.LogInformation("Seeding skipped — data already exists.");
            return;
        }

        logger.LogInformation("Seeding initial mock account data...");

        var accounts = new List<Account>
        {
            new("Alice Johnson",  5_000.00m),
            new("Bob Williams",   2_500.00m),
            new("Carol Martinez", 1_000.00m),
        };

        db.Accounts.AddRange(accounts);
        await db.SaveChangesAsync();

        logger.LogInformation("Seeded {Count} accounts successfully.", accounts.Count);
    }
}
