using MediatR;
using Microsoft.AspNetCore.Mvc;
using MoneyTransfer.Application.Common.DTOs;
using MoneyTransfer.Application.Features.Accounts.Queries;

namespace MoneyTransfer.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AccountsController(IMediator mediator) : ControllerBase
{
    /// <summary>Returns a list of all accounts with their current balances.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AccountDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllAccountsQuery(), ct);
        return Ok(result);
    }
}
