using FinCore.Application.DTOs.Accounts;
using FinCore.Domain.Entities;

namespace FinCore.Application.Mappings;

public static class AccountMapper
{
    public static AccountDto ToDto(Account account) =>
        new(
            account.Id,
            account.AccountNumber,
            account.HolderName,
            account.Currency,
            account.Balance,
            account.Status,
            account.CreatedAt,
            account.UpdatedAt);
}
