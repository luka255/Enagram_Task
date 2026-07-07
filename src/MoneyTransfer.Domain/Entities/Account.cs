using System.ComponentModel.DataAnnotations.Schema;

namespace MoneyTransfer.Domain.Entities;

/// <summary>
/// Represents a bank account.
/// Encapsulates all balance mutation logic to enforce the core invariant:
/// Balance can never go below zero.
/// </summary>
public class Account
{
    public Guid Id { get; private set; }
    public string AccountHolderName { get; private set; } = default!;
    public decimal Balance { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // ── Navigation collections (EF Core) ─────────────────────────────────────
    // The private List<T> fields are the EF Core navigation targets (via WithMany("_field")).
    // The public IReadOnlyList<T> properties are [NotMapped] wrappers for domain safety —
    // they are never mapped to the database themselves.
    private List<Transaction> _sentTransactions = [];
    private List<Transaction> _receivedTransactions = [];

    [NotMapped]
    public IReadOnlyList<Transaction> SentTransactions => _sentTransactions.AsReadOnly();

    [NotMapped]
    public IReadOnlyList<Transaction> ReceivedTransactions => _receivedTransactions.AsReadOnly();

    // ── EF Core requires a parameterless constructor ──────────────────────────
    private Account() { }

    public Account(string accountHolderName, decimal initialBalance)
    {
        if (string.IsNullOrWhiteSpace(accountHolderName))
            throw new ArgumentException("Account holder name cannot be empty.", nameof(accountHolderName));

        if (initialBalance < 0)
            throw new ArgumentException("Initial balance cannot be negative.", nameof(initialBalance));

        Id = Guid.NewGuid();
        AccountHolderName = accountHolderName.Trim();
        Balance = initialBalance;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deducts <paramref name="amount"/> from this account's balance.
    /// Throws <see cref="Exceptions.InsufficientFundsException"/> if funds are insufficient.
    /// </summary>
    public void Debit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Debit amount must be positive.", nameof(amount));

        if (Balance < amount)
            throw new Exceptions.InsufficientFundsException(Id, Balance, amount);

        Balance -= amount;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>Adds <paramref name="amount"/> to this account's balance.</summary>
    public void Credit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Credit amount must be positive.", nameof(amount));

        Balance += amount;
        UpdatedAt = DateTime.UtcNow;
    }
}
