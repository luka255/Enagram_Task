using MoneyTransfer.Domain.Entities;

namespace MoneyTransfer.Domain.Interfaces.Repositories;

/// <summary>Repository contract for Account persistence operations.</summary>
public interface IAccountRepository
{
    /// <summary>Returns all accounts ordered by holder name.</summary>
    Task<IReadOnlyList<Account>> GetAllAsync(CancellationToken ct = default);

    /// <summary>Returns a single account by ID, or null if not found.</summary>
    Task<Account?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Returns a single account by ID with a pessimistic write-lock (UPDLOCK hint).
    /// Must be called within an active database transaction.
    /// Used to prevent lost-update anomalies during concurrent transfers.
    /// </summary>
    Task<Account?> GetByIdForUpdateAsync(Guid id, CancellationToken ct = default);

    /// <summary>Stages a new account for insertion (call SaveChanges to persist).</summary>
    void Add(Account account);
}
