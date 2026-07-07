using MoneyTransfer.Domain.Entities;

namespace MoneyTransfer.Application.Common.DTOs;

public record TransactionDto(
    Guid Id,
    Guid SenderAccountId,
    string SenderAccountHolderName,
    Guid ReceiverAccountId,
    string ReceiverAccountHolderName,
    decimal Amount,
    string Status,
    string? FailureReason,
    DateTime CreatedAt
);

public static class TransactionDtoExtensions
{
    public static TransactionDto ToDto(this Transaction t) =>
        new(
            t.Id,
            t.SenderAccountId,
            t.SenderAccount?.AccountHolderName ?? string.Empty,
            t.ReceiverAccountId,
            t.ReceiverAccount?.AccountHolderName ?? string.Empty,
            t.Amount,
            t.Status.ToString(),
            t.FailureReason,
            t.CreatedAt
        );
}
