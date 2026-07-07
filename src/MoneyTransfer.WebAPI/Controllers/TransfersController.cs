using MediatR;
using Microsoft.AspNetCore.Mvc;
using MoneyTransfer.Application.Features.Transfers.Commands;

namespace MoneyTransfer.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TransfersController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Executes a money transfer between two accounts.
    /// Returns 200 OK on success, 422 if funds are insufficient, 404 if account not found.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(CreateTransferResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create(
        [FromBody] CreateTransferCommand command,
        CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return Ok(result);
    }
}
