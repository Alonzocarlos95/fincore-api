using FinCore.Application.DTOs.Accounts;
using FinCore.Application.DTOs.Common;

namespace FinCore.Application.Interfaces;

public interface IAccountService
{
    Task<PagedResultDto<AccountDto>> GetPagedAsync(string? search, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<AccountDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AccountDto>> GetActiveAccountsAsync(CancellationToken cancellationToken = default);
    Task<AccountDto> CreateAsync(CreateAccountDto dto, CancellationToken cancellationToken = default);
    Task<AccountDto> UpdateAsync(Guid id, UpdateAccountDto dto, CancellationToken cancellationToken = default);
    Task<AccountDto> DeactivateAsync(Guid id, CancellationToken cancellationToken = default);
}
