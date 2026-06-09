using FinCore.Domain.Enums;

namespace FinCore.Domain.Entities;

public class AuditLog
{
    public Guid Id { get; set; }
    public Guid TransactionId { get; set; }
    public string PerformedBy { get; set; } = string.Empty;
    public TransactionStatus PreviousStatus { get; set; }
    public TransactionStatus NewStatus { get; set; }
    public DateTime Timestamp { get; set; }

    public Transaction Transaction { get; set; } = null!;
}
