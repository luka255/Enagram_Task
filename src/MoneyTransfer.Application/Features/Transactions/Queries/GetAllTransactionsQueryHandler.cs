using MediatR;
using MoneyTransfer.Application.Common.DTOs;
using MoneyTransfer.Domain.Interfaces.Repositories;

namespace MoneyTransfer.Application.Features.Transactions.Queries;

public sealed class GetAllTransactionsQueryHandler(ITransactionRepository transactionRepo)
    : IRequestHandler<GetAllTransactionsQuery, IReadOnlyList<TransactionDto>>
{
    public async Task<IReadOnlyList<TransactionDto>> Handle(
        GetAllTransactionsQuery request,
        CancellationToken cancellationToken)
    {
        var transactions = await transactionRepo.GetAllAsync(cancellationToken);
        return transactions.Select(t => t.ToDto()).ToList().AsReadOnly();
    }
}
