using MediatR;

namespace MoneyTransfer.Application.Features.Transfers.Commands;

/// <summary>
/// Command to execute a money transfer between two accounts.
/// Immutable record — intent object passed through the MediatR pipeline.
/// </summary>
public sealed record CreateTransferCommand(
    Guid SenderAccountId,
    Guid ReceiverAccountId,
    decimal Amount
) : IRequest<CreateTransferResult>;

/// <summary>Result returned on successful transfer.</summary>
public sealed record CreateTransferResult(Guid TransactionId, string Message);
