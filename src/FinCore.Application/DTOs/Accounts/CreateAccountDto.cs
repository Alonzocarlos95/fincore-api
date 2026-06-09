namespace FinCore.Application.DTOs.Accounts;

public record CreateAccountDto(
    string AccountNumber,
    string HolderName,
    string Currency,
    decimal InitialBalance);
