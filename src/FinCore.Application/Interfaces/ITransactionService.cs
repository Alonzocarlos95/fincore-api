using FinCore.Application.DTOs.Common;
using FinCore.Application.DTOs.Transactions;
using FinCore.Domain.Enums;

namespace FinCore.Application.Interfaces;

public interface ITransactionService
{
    Task<PagedResultDto<TransactionDto>> GetPagedAsync(
        TransactionStatus? status,
        TransactionType? type,
        DateTime? fromDate,
        DateTime? toDate,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<TransactionDetailDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TransactionDto> CreateAsync(CreateTransactionDto dto, CancellationToken cancellationToken = default);
    Task<TransactionDto> ApproveAsync(Guid id, string performedBy, CancellationToken cancellationToken = default);
    Task<TransactionDto> RejectAsync(Guid id, string performedBy, CancellationToken cancellationToken = default);
}
