using Microsoft.EntityFrameworkCore;
using MoneyTransfer.Domain.Entities;
using MoneyTransfer.Domain.Interfaces.Repositories;

namespace MoneyTransfer.Infrastructure.Persistence.Repositories;

public class AccountRepository(AppDbContext db) : IAccountRepository
{
    public async Task<IReadOnlyList<Account>> GetAllAsync(CancellationToken ct = default) =>
        await db.Accounts
            .OrderBy(a => a.AccountHolderName)
            .ToListAsync(ct);

    public async Task<Account?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await db.Accounts.FindAsync([id], ct);

    /// <summary>
    /// Fetches an account using a raw SQL hint (UPDLOCK, ROWLOCK) so that SQL Server
    /// holds a write-intent lock for the duration of the enclosing transaction.
    /// This prevents other concurrent transactions from reading a stale balance
    /// before we commit our update (prevents lost-update anomaly).
    /// </summary>
    public async Task<Account?> GetByIdForUpdateAsync(Guid id, CancellationToken ct = default) =>
        await db.Accounts
            .FromSqlRaw(
                "SELECT * FROM Accounts WITH (UPDLOCK, ROWLOCK) WHERE Id = {0}",
                id)
            .FirstOrDefaultAsync(ct);

    public void Add(Account account) => db.Accounts.Add(account);
}
