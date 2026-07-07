using Microsoft.EntityFrameworkCore;
using MoneyTransfer.Domain.Entities;

namespace MoneyTransfer.Infrastructure.Persistence;

/// <summary>
/// EF Core DbContext — the single source of truth for database schema.
/// Applies all IEntityTypeConfiguration&lt;T&gt; implementations found in this assembly.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Automatically discovers and applies all configuration classes
        // (AccountConfiguration, TransactionConfiguration) in this assembly.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
