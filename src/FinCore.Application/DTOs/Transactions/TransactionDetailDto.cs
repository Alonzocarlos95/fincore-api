using FinCore.Application.DTOs.Audit;
using FinCore.Domain.Enums;

namespace FinCore.Application.DTOs.Transactions;

public record TransactionDetailDto(
    Guid Id,
    Guid SourceAccountId,
    string SourceAccountNumber,
    string SourceHolderName,
    Guid DestinationAccountId,
    string DestinationAccountNumber,
    string DestinationHolderName,
    TransactionType Type,
    decimal Amount,
    TransactionStatus Status,
    DateTime CreatedAt,
    IReadOnlyList<AuditLogDto> AuditHistory);
