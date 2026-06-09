using FinCore.Domain.Enums;

namespace FinCore.Application.DTOs.Audit;

public record AuditLogDto(
    Guid Id,
    string PerformedBy,
    TransactionStatus PreviousStatus,
    TransactionStatus NewStatus,
    DateTime Timestamp);
