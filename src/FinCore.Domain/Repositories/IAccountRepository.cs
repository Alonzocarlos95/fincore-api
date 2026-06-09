using FinCore.Domain.Common;
using FinCore.Domain.Entities;

namespace FinCore.Domain.Repositories;

public interface IAccountRepository
{
    Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Account?> GetByAccountNumberAsync(string accountNumber, CancellationToken cancellationToken = default);
    Task<PagedResult<Account>> GetPagedAsync(string? search, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Account>> GetActiveAccountsAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Account account, CancellationToken cancellationToken = default);
    void Update(Account account);
    Task<bool> AccountNumberExistsAsync(string accountNumber, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
