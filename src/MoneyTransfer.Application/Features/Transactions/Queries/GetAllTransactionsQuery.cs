using MediatR;
using MoneyTransfer.Application.Common.DTOs;

namespace MoneyTransfer.Application.Features.Transactions.Queries;

/// <summary>Query to retrieve the full transaction audit log.</summary>
public sealed record GetAllTransactionsQuery : IRequest<IReadOnlyList<TransactionDto>>;
