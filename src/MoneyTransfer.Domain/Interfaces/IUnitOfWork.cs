using System.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace MoneyTransfer.Domain.Interfaces;

/// <summary>
/// Abstraction over EF Core's DbContext SaveChanges and transaction management.
/// Allows Application layer to orchestrate persistence without depending on EF Core directly.
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    /// <summary>Persists all staged changes to the database.</summary>
    Task<int> SaveChangesAsync(CancellationToken ct = default);

    /// <summary>Begins a new database transaction with the specified isolation level.</summary>
    Task<IDbContextTransaction> BeginTransactionAsync(
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken ct = default);
}
