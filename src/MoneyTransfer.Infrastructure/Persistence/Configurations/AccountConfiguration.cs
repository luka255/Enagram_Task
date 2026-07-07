using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoneyTransfer.Domain.Entities;

namespace MoneyTransfer.Infrastructure.Persistence.Configurations;

/// <summary>
/// Fluent API configuration for the Accounts table.
/// Enforces column types, constraints, and the non-negative balance CHECK constraint.
/// </summary>
public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .ValueGeneratedNever();     // GUID is set in the domain constructor

        builder.Property(a => a.AccountHolderName)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(a => a.Balance)
            .HasColumnType("decimal(18, 2)")
            .IsRequired();

        builder.Property(a => a.CreatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(a => a.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        // ── Database-level safety net: Balance must never go below zero ───────
        // The domain's Debit() method is the first guard; this is the last resort.
        builder.ToTable(t => t.HasCheckConstraint(
            name: "CK_Accounts_Balance_NonNegative",
            sql:  "[Balance] >= 0"
        ));

        builder.HasIndex(a => a.AccountHolderName)
            .HasDatabaseName("IX_Accounts_AccountHolderName");
    }
}
