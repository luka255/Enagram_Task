using MediatR;
using MoneyTransfer.Application.Common.DTOs;
using MoneyTransfer.Domain.Interfaces.Repositories;

namespace MoneyTransfer.Application.Features.Accounts.Queries;

public sealed class GetAllAccountsQueryHandler(IAccountRepository accountRepo)
    : IRequestHandler<GetAllAccountsQuery, IReadOnlyList<AccountDto>>
{
    public async Task<IReadOnlyList<AccountDto>> Handle(
        GetAllAccountsQuery request,
        CancellationToken cancellationToken)
    {
        var accounts = await accountRepo.GetAllAsync(cancellationToken);

        return accounts
            .Select(a => new AccountDto(a.Id, a.AccountHolderName, a.Balance, a.CreatedAt, a.UpdatedAt))
            .ToList()
            .AsReadOnly();
    }
}
