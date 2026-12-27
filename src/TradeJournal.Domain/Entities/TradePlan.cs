using TradeJounal.Domain.Common;
using TradeJounal.Domain.Enums;
using TradeJounal.Domain.Exceptions;

namespace TradeJounal.Domain.Entities
{
    public class TradePlan : BaseEntity
    {
        public string ExternalTradeRef { get; private set; } = string.Empty;
        public Guid AppUserId { get; private set; }
        public Guid StockSymbolId { get; private set; }
        public TradeDirection Direction { get; private set; }
        public TradeStatus Status { get; private set; }
        public int Quantity { get; private set; }
        public decimal PlannedEntryPrice { get; private set; }
        public decimal StopLossPrice { get; private set; }
        public decimal? TargetPrice { get; private set; }
        public decimal? ActualEntryPrice { get; private set; }
        public decimal? ActualExitPrice { get; private set; }
        public decimal? RealizedPnL { get; private set; }
        public decimal? RMultiple { get; private set; }
        public string StrategyTag { get; private set; }
        public string? Notes { get; private set; } = string.Empty;
        public DateTimeOffset? OpenedAtUtc { get; private set; }
        public DateTimeOffset? ClosedAtUtc { get; private set; }
        public byte[] RowVersion { get; private set; } = [];
        private TradePlan() { }
        public static TradePlan Create(
            string externalTradeRef,
            Guid appUserId,
            Guid stockSymbolId,
            TradeDirection direction,
            int quantity,
            decimal plannedEntryPrice,
            decimal stopLossPrice,
            decimal? targetPrice,
            string strategyTag,
            string? notes = null)
        {
            if (string.IsNullOrWhiteSpace(externalTradeRef))
            {
                throw new ArgumentException("External Trade Reference is Required", nameof(externalTradeRef));
            }
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity should be greater than 0");
            }

            if (plannedEntryPrice <= 0 || stopLossPrice <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(plannedEntryPrice), "Entry and stop loss must be positive");
            }

            if (direction == TradeDirection.Long)
            {
                if (stopLossPrice >= plannedEntryPrice)
                {
                    throw new ArgumentException("planned entry price must be greater than stoploss for Long trade");
                }
                if (targetPrice.HasValue && targetPrice <= plannedEntryPrice)
                {
                    throw new ArgumentException("Target price must be greater than planned entry price for long Trade");
                }

            }
            if (direction == TradeDirection.Short)
            {
                if (plannedEntryPrice >= stopLossPrice)
                {
                    throw new ArgumentException(" Stop loss should be Greater than Entry price in short Trade");
                }
                if (targetPrice.HasValue && plannedEntryPrice <= targetPrice)
                {
                    throw new ArgumentException(" Target price should be lesser than the Entry price in short trade");
                }
            }

            return new TradePlan
            {
                ExternalTradeRef = externalTradeRef.Trim(),
                AppUserId = appUserId,
                StockSymbolId = stockSymbolId,
                Direction = direction,
                Status = TradeStatus.Planned,
                Quantity = quantity,
                PlannedEntryPrice = plannedEntryPrice,
                StopLossPrice = stopLossPrice,
                TargetPrice = targetPrice,
                StrategyTag = string.IsNullOrWhiteSpace(strategyTag) ? "General" : strategyTag.Trim(),
                Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
            };
        }

        public void Open(decimal actualEntryPrice, DateTimeOffset openedAtUtc)
        {
            if (Status != TradeStatus.Planned)
            {
                throw new InvalidTradeStateException($"Cannot open a trade in {Status} Status");
            }

            if (actualEntryPrice <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(actualEntryPrice), "Actual Entry price should be Positive");
            }

            ActualEntryPrice = actualEntryPrice;
            OpenedAtUtc = openedAtUtc.ToUniversalTime();
            Status = TradeStatus.Opened;
        }

        public void Cancel(string reason)
        {
            if (Status != TradeStatus.Planned)
            {
                throw new InvalidTradeStateException($"Cannot cancel Trade at {Status} Status");
            }

            string cancelNote = $"Cancelled: {reason.Trim()}";
            Notes = string.IsNullOrWhiteSpace(Notes) ? cancelNote : $"{Notes} | {cancelNote}";
            Status = TradeStatus.Cancelled;

        }

        public void Close(decimal exitPrice, DateTimeOffset closedAtUtc)
        {
            if (Status != TradeStatus.Opened)
            {
                throw new InvalidTradeStateException($"Cannot close trade in {Status} status");
            }
            if (exitPrice <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(exitPrice), "Exit Price must be positive");
            }

            decimal entryprice = ActualEntryPrice!.Value;
            decimal rawPnL = Direction == TradeDirection.Long
                ? (exitPrice - entryprice) * Quantity
                : (entryprice - exitPrice) * Quantity;

            RealizedPnL = Math.Round(rawPnL, 4, MidpointRounding.AwayFromZero);

            decimal riskAmount = Math.Abs(entryprice - StopLossPrice) * Quantity;
            RMultiple = riskAmount > 0
                ? Math.Round(RealizedPnL.Value / riskAmount, 2, MidpointRounding.AwayFromZero)
                : 0m;

            ActualExitPrice = exitPrice;
            ClosedAtUtc = closedAtUtc.ToUniversalTime();
            Status = TradeStatus.Closed;

        }

    }



}
