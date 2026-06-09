using FinCore.Domain.Entities;

namespace FinCore.Domain.Repositories;

public interface IAuditLogRepository
{
    Task<IReadOnlyList<AuditLog>> GetByTransactionIdAsync(Guid transactionId, CancellationToken cancellationToken = default);
    Task AddAsync(AuditLog auditLog, CancellationToken cancellationToken = default);
}
