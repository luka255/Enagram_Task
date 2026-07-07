using System.Data;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MoneyTransfer.Domain.Entities;
using MoneyTransfer.Domain.Exceptions;
using MoneyTransfer.Domain.Interfaces;
using MoneyTransfer.Domain.Interfaces.Repositories;

namespace MoneyTransfer.Application.Features.Transfers.Commands;

public sealed class CreateTransferCommandHandler(
    IAccountRepository accountRepo,
    ITransactionRepository transactionRepo,
    IUnitOfWork unitOfWork,
    IServiceScopeFactory scopeFactory,
    ILogger<CreateTransferCommandHandler> logger
) : IRequestHandler<CreateTransferCommand, CreateTransferResult>
{
    public async Task<CreateTransferResult> Handle(
        CreateTransferCommand command,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Processing transfer — Sender: {SenderId}, Receiver: {ReceiverId}, Amount: {Amount:C2}",
            command.SenderAccountId, command.ReceiverAccountId, command.Amount);

        // ── Basic sanity validation ────────────────────────────────────────
        if (command.SenderAccountId == command.ReceiverAccountId)
            throw new DomainException("Sender and receiver accounts must be different.");

        if (command.Amount <= 0)
            throw new DomainException("Transfer amount must be greater than zero.");

        // ── Begin SERIALIZABLE transaction ────────────────────────────────
        // Serializable isolation prevents phantom reads and lost-update anomalies,
        // which are critical for correct concurrent financial transfers.
        await using var dbTransaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Serializable, cancellationToken);

        try
        {
            // ── Lock accounts in a consistent ORDER to prevent deadlocks ──
            // Always acquire locks lowest-GUID-first regardless of sender/receiver roles.
            var (firstId, secondId) = command.SenderAccountId.CompareTo(command.ReceiverAccountId) < 0
                ? (command.SenderAccountId, command.ReceiverAccountId)
                : (command.ReceiverAccountId, command.SenderAccountId);

            var firstAccount  = await accountRepo.GetByIdForUpdateAsync(firstId,  cancellationToken);
            var secondAccount = await accountRepo.GetByIdForUpdateAsync(secondId, cancellationToken);

            // Resolve which is sender and which is receiver
            var sender   = firstId == command.SenderAccountId   ? firstAccount  : secondAccount;
            var receiver = firstId == command.ReceiverAccountId ? firstAccount  : secondAccount;

            if (sender is null)
                throw new NotFoundException(nameof(Account), command.SenderAccountId);
            if (receiver is null)
                throw new NotFoundException(nameof(Account), command.ReceiverAccountId);

            // ── Apply domain logic (may throw InsufficientFundsException) ─
            sender.Debit(command.Amount);
            receiver.Credit(command.Amount);

            // ── Append success audit record ────────────────────────────────
            var auditRecord = Transaction.CreateSuccess(
                command.SenderAccountId,
                command.ReceiverAccountId,
                command.Amount);
            transactionRepo.Add(auditRecord);

            await unitOfWork.SaveChangesAsync(cancellationToken);
            await dbTransaction.CommitAsync(cancellationToken);

            logger.LogInformation("Transfer {TxId} committed successfully.", auditRecord.Id);
            return new CreateTransferResult(auditRecord.Id, "Transfer completed successfully.");
        }
        catch (Exception ex)
        {
            await dbTransaction.RollbackAsync(CancellationToken.None);
            logger.LogWarning(ex, "Transfer rolled back. Reason: {Reason}", ex.Message);

            // ── Persist failure audit record using a fresh scope ──────────
            // The main transaction was rolled back, so we need a brand-new
            // DbContext instance to write the failure log independently.
            await PersistFailureAuditAsync(command, ex.Message);

            throw;
        }
    }

    /// <summary>
    /// Writes a failure audit record using a new, independent DbContext scope
    /// so it is not affected by the rolled-back main transaction.
    /// </summary>
    private async Task PersistFailureAuditAsync(CreateTransferCommand command, string reason)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var txRepo = scope.ServiceProvider.GetRequiredService<ITransactionRepository>();
            var uow    = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            var failureRecord = Transaction.CreateFailure(
                command.SenderAccountId,
                command.ReceiverAccountId,
                command.Amount,
                reason);
            txRepo.Add(failureRecord);
            await uow.SaveChangesAsync();
        }
        catch (Exception auditEx)
        {
            // Audit failure must never mask the original exception
            logger.LogError(auditEx, "Failed to persist failure audit record.");
        }
    }
}
