namespace MoneyTransfer.Application.Common.DTOs;

public record AccountDto(
    Guid Id,
    string AccountHolderName,
    decimal Balance,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
