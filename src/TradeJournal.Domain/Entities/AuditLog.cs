using TradeJounal.Domain.Common;
using TradeJounal.Domain.Enums;

namespace TradeJounal.Domain.Entities
{
    public class AuditLog : BaseEntity
    {
        public Guid TradePlanId { get; private set; }
        public string Action { get; private set; } = string.Empty;
        public TradeStatus? PreviousStatus { get; private set; }
        public TradeStatus NewStatus { get; private set; }
        public string PerformedBy { get; private set; } = string.Empty;
        public string CorrelationId { get; private set; } = string.Empty;
        public DateTimeOffset OccurredAtUtc { get; private set; }

        private AuditLog() { }
        public static AuditLog Create(Guid tradePlanId, string action, TradeStatus? previousStatus, 
            TradeStatus newStatus, string performedBy, string correlationId, DateTimeOffset occurredAtUtc)
        {
            if (tradePlanId == Guid.Empty)
            {
                throw new ArgumentException("Trade Plan Id cannot be empty", nameof(tradePlanId));
            }
            ArgumentException.ThrowIfNullOrWhiteSpace(action);
            ArgumentException.ThrowIfNullOrWhiteSpace(performedBy);
            ArgumentException.ThrowIfNullOrWhiteSpace(correlationId);

            return new AuditLog()
            {
                TradePlanId = tradePlanId,
                Action = action.Trim(),
                PreviousStatus = previousStatus,
                NewStatus = newStatus,
                PerformedBy = performedBy.Trim(),
                CorrelationId = correlationId.Trim(),
                OccurredAtUtc = occurredAtUtc.ToUniversalTime()
            };
            
        }

    }
}
