using FinCore.Application.DTOs.Audit;
using FinCore.Application.DTOs.Transactions;
using FinCore.Domain.Entities;

namespace FinCore.Application.Mappings;

public static class TransactionMapper
{
    public static TransactionDto ToDto(Transaction transaction) =>
        new(
            transaction.Id,
            transaction.SourceAccountId,
            transaction.SourceAccount.AccountNumber,
            transaction.DestinationAccountId,
            transaction.DestinationAccount.AccountNumber,
            transaction.Type,
            transaction.Amount,
            transaction.Status,
            transaction.CreatedAt);

    public static TransactionDetailDto ToDetailDto(Transaction transaction, IReadOnlyList<AuditLog> auditLogs) =>
        new(
            transaction.Id,
            transaction.SourceAccountId,
            transaction.SourceAccount.AccountNumber,
            transaction.SourceAccount.HolderName,
            transaction.DestinationAccountId,
            transaction.DestinationAccount.AccountNumber,
            transaction.DestinationAccount.HolderName,
            transaction.Type,
            transaction.Amount,
            transaction.Status,
            transaction.CreatedAt,
            auditLogs.Select(a => new AuditLogDto(
                a.Id,
                a.PerformedBy,
                a.PreviousStatus,
                a.NewStatus,
                a.Timestamp)).ToList());
}
