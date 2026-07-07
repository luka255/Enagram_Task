using MoneyTransfer.Domain.Entities;

namespace MoneyTransfer.Domain.Interfaces.Repositories;

/// <summary>Repository contract for Transaction audit log operations.</summary>
public interface ITransactionRepository
{
    /// <summary>Returns all transactions ordered by creation date descending.</summary>
    Task<IReadOnlyList<Transaction>> GetAllAsync(CancellationToken ct = default);

    /// <summary>Stages a new transaction record for insertion (call SaveChanges to persist).</summary>
    void Add(Transaction transaction);
}
