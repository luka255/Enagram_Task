using MediatR;
using Microsoft.AspNetCore.Mvc;
using MoneyTransfer.Application.Common.DTOs;
using MoneyTransfer.Application.Features.Transactions.Queries;

namespace MoneyTransfer.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TransactionsController(IMediator mediator) : ControllerBase
{
    /// <summary>Returns the full transaction audit log, newest first.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TransactionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllTransactionsQuery(), ct);
        return Ok(result);
    }
}
