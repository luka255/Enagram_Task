using Microsoft.EntityFrameworkCore;
using MoneyTransfer.Domain.Entities;
using MoneyTransfer.Domain.Interfaces.Repositories;

namespace MoneyTransfer.Infrastructure.Persistence.Repositories;

public class TransactionRepository(AppDbContext db) : ITransactionRepository
{
    public async Task<IReadOnlyList<Transaction>> GetAllAsync(CancellationToken ct = default) =>
        await db.Transactions
            .Include(t => t.SenderAccount)
            .Include(t => t.ReceiverAccount)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(ct);

    public void Add(Transaction transaction) => db.Transactions.Add(transaction);
}
