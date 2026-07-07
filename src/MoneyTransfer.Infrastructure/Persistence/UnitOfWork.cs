using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MoneyTransfer.Domain.Interfaces;

namespace MoneyTransfer.Infrastructure.Persistence;

/// <summary>
/// Concrete Unit of Work backed by EF Core's AppDbContext.
/// Wraps SaveChangesAsync and transaction management.
/// </summary>
public class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);

    public async Task<IDbContextTransaction> BeginTransactionAsync(
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken ct = default)
    {
        // Start a transaction synchronously (setting isolation level on the connection)
        // then return the EF Core transaction wrapper.
        var connection = db.Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open)
            await connection.OpenAsync(ct);

        var dbTransaction = await connection.BeginTransactionAsync(isolationLevel, ct);
        return (await db.Database.UseTransactionAsync(dbTransaction, ct))!;
    }

    public async ValueTask DisposeAsync() =>
        await db.DisposeAsync();
}
