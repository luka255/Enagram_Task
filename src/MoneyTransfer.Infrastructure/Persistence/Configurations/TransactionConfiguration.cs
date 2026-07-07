using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoneyTransfer.Domain.Entities;

namespace MoneyTransfer.Infrastructure.Persistence.Configurations;

/// <summary>
/// Fluent API configuration for the Transactions audit table.
/// </summary>
public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .ValueGeneratedNever();

        builder.Property(t => t.Amount)
            .HasColumnType("decimal(18, 2)")
            .IsRequired();

        builder.Property(t => t.Status)
            .HasConversion<int>()   // Persisted as int: 1=Succeeded, 2=Failed
            .IsRequired();

        builder.Property(t => t.FailureReason)
            .HasMaxLength(1024)
            .IsRequired(false);

        builder.Property(t => t.CreatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        // ── Foreign Keys ──────────────────────────────────────────────────────
        // Restrict delete: audit records must survive even if accounts are deleted.
        builder.HasOne(t => t.SenderAccount)
            .WithMany("_sentTransactions")          // maps to the private field name
            .HasForeignKey(t => t.SenderAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.ReceiverAccount)
            .WithMany("_receivedTransactions")      // maps to the private field name
            .HasForeignKey(t => t.ReceiverAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        // ── Indexes for common query patterns ─────────────────────────────────
        builder.HasIndex(t => t.SenderAccountId)
            .HasDatabaseName("IX_Transactions_SenderAccountId");
        builder.HasIndex(t => t.ReceiverAccountId)
            .HasDatabaseName("IX_Transactions_ReceiverAccountId");
        builder.HasIndex(t => t.CreatedAt)
            .HasDatabaseName("IX_Transactions_CreatedAt");
    }
}
