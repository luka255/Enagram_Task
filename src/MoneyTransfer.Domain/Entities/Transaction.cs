namespace MoneyTransfer.Domain.Entities;

/// <summary>
/// Immutable audit record for every transfer attempt (success or failure).
/// Records are append-only — never modified after creation.
/// </summary>
public class Transaction
{
    public Guid Id { get; private set; }
    public Guid SenderAccountId { get; private set; }
    public Guid ReceiverAccountId { get; private set; }
    public decimal Amount { get; private set; }
    public TransactionStatus Status { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // ── Navigation properties (EF Core) ────────────────────────────────────
    public Account SenderAccount { get; private set; } = default!;
    public Account ReceiverAccount { get; private set; } = default!;

    // ── EF Core requires a parameterless constructor ────────────────────────
    private Transaction() { }

    public static Transaction CreateSuccess(Guid senderId, Guid receiverId, decimal amount) =>
        new()
        {
            Id = Guid.NewGuid(),
            SenderAccountId = senderId,
            ReceiverAccountId = receiverId,
            Amount = amount,
            Status = TransactionStatus.Succeeded,
            CreatedAt = DateTime.UtcNow
        };

    public static Transaction CreateFailure(Guid senderId, Guid receiverId, decimal amount, string reason) =>
        new()
        {
            Id = Guid.NewGuid(),
            SenderAccountId = senderId,
            ReceiverAccountId = receiverId,
            Amount = amount,
            Status = TransactionStatus.Failed,
            FailureReason = reason,
            CreatedAt = DateTime.UtcNow
        };
}

public enum TransactionStatus
{
    Succeeded = 1,
    Failed = 2
}
