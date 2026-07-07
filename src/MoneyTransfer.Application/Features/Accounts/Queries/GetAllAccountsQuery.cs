using MediatR;
using MoneyTransfer.Application.Common.DTOs;

namespace MoneyTransfer.Application.Features.Accounts.Queries;

/// <summary>Query to retrieve all accounts ordered by holder name.</summary>
public sealed record GetAllAccountsQuery : IRequest<IReadOnlyList<AccountDto>>;
