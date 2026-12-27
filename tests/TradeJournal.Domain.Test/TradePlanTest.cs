using TradeJounal.Domain.Entities;
using TradeJounal.Domain.Enums;

namespace TradeJournal.Domain.Tests
{
    public class TradePlanTest
    {
        [Fact]
        public void Close_LongWinningTrade_CalculatesCorrectPnLAndRMultiple()
        {
            // Arrange
            var trade = TradePlan.Create(
                externalTradeRef: "EXT-001",
                appUserId: Guid.NewGuid(),
                stockSymbolId: Guid.NewGuid(),
                direction: TradeDirection.Long,
                quantity: 10,
                plannedEntryPrice: 100m,
                stopLossPrice: 95m,
                targetPrice: 110m,
                strategyTag: "Breakout");

            trade.Open(100m, DateTimeOffset.UtcNow);

            // Act
            trade.Close(110m, DateTimeOffset.UtcNow);

            // Assert
            Assert.Equal(TradeStatus.Closed, trade.Status);
            Assert.Equal(100m, trade.RealizedPnL);
            Assert.Equal(2.00m, trade.RMultiple);
        }

        [Fact]
        public void Close_ShortWinningTrade_CalculatesCorrectPnLAndRMultiple()
        {
            var trade = TradePlan.Create(
                externalTradeRef: "ENT-001",
                appUserId: Guid.NewGuid(),
                stockSymbolId: Guid.NewGuid(),
                direction: TradeDirection.Short,
                quantity: 10,
                plannedEntryPrice: 100m,
                stopLossPrice: 105m,
                targetPrice: 90m,
                strategyTag: "Breakout");

            trade.Open(100m, DateTimeOffset.UtcNow);
            trade.Close(90m, DateTimeOffset.UtcNow);

            Assert.Equal(TradeStatus.Closed, trade.Status);
            Assert.Equal(100m, trade.RealizedPnL);
            Assert.Equal(2.00m, trade.RMultiple);

        }
    }
}
