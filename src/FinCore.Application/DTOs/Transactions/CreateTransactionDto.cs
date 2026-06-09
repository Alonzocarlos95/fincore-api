using FinCore.Domain.Enums;

namespace FinCore.Application.DTOs.Transactions;

public record CreateTransactionDto(
    Guid SourceAccountId,
    Guid DestinationAccountId,
    TransactionType Type,
    decimal Amount);
