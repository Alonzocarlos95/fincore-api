using FinCore.Domain.Enums;

namespace FinCore.Application.DTOs.Accounts;

public record AccountDto(
    Guid Id,
    string AccountNumber,
    string HolderName,
    string Currency,
    decimal Balance,
    AccountStatus Status,
    DateTime CreatedAt,
    DateTime UpdatedAt);
