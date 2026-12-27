using TradeJounal.Domain.Common;
using TradeJounal.Domain.Enums;

namespace TradeJounal.Domain.Entities
{
    public class RiskCheckLog : BaseEntity
    {
        public Guid TradePlanId { get; private set; }
        public string RuleName { get; private set; } = string.Empty;
        public bool Passed { get; private set; } = false;
        public RiskSeverity Severity { get; private set; }
        public string Message { get; private set; } = string.Empty;
        public DateTimeOffset EvaluatedAtUtc { get; private set; }

        private RiskCheckLog() { }

        public static RiskCheckLog Create(Guid tradePlanId, string ruleName, bool passed, RiskSeverity severity, string message, DateTimeOffset evaluatedAtUtc)
        {
            if (tradePlanId == Guid.Empty)
                {
                    throw new ArgumentNullException("Trade plan id cannot be empty", nameof(tradePlanId));
                }

            ArgumentException.ThrowIfNullOrWhiteSpace(ruleName);
            ArgumentException.ThrowIfNullOrWhiteSpace(message);
            return new RiskCheckLog()
            {
                TradePlanId = tradePlanId,
                RuleName = ruleName.Trim(),
                Passed = passed,
                Severity = severity,
                Message = message.Trim(),
                EvaluatedAtUtc = evaluatedAtUtc.ToUniversalTime()
            };
        }

    }
}
