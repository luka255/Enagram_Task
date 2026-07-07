namespace MoneyTransfer.Domain.Exceptions;

/// <summary>
/// Thrown when an account does not have sufficient funds to complete a transfer.
/// </summary>
public sealed class InsufficientFundsException(Guid accountId, decimal balance, decimal requested)
    : DomainException(
        $"Account '{accountId}' has insufficient funds. " +
        $"Available: {balance:C2}, Requested: {requested:C2}")
{
    public Guid AccountId { get; } = accountId;
    public decimal AvailableBalance { get; } = balance;
    public decimal RequestedAmount { get; } = requested;
}
