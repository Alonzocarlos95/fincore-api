using FinCore.Domain.Enums;

namespace FinCore.Application.DTOs.Transactions;

public record TransactionDto(
    Guid Id,
    Guid SourceAccountId,
    string SourceAccountNumber,
    Guid DestinationAccountId,
    string DestinationAccountNumber,
    TransactionType Type,
    decimal Amount,
    TransactionStatus Status,
    DateTime CreatedAt);
