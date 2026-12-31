using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TradeJounal.Application.Common;
using TradeJounal.Application.Features.Trades;
using TradeJounal.Application.Interface;
using TradeJounal.Domain.Enums;

namespace TradeJounal.Infrastructure.Persistence.Repositories
{
    public class TradeReadRepository(AppDbContext db) : ITradeReadRepository
    {
        public async Task<PagedResult<TradeSummaryDto>> GetPagedAsync(Guid? userId, string? status, string? ticker, int page, int pageSize, CancellationToken ct)
        {
            var query = from trade in db.TradePlans.AsNoTracking()
                        join symbol in db.StockSymbols.AsNoTracking()
                        on trade.StockSymbolId equals symbol.Id
                        select new { trade, symbol.Ticker };

            if (userId.HasValue)
            {
                query = query.Where(x => x.trade.AppUserId == userId.Value);
            }

            if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<TradeStatus>(status, true, out var parsedStatus))
            {
                query = query.Where(x => x.trade.Status == parsedStatus);
            }

            if (!string.IsNullOrWhiteSpace(ticker))
            {
                string cleanTicker = ticker.Trim().ToUpperInvariant();
                query = query.Where(x => x.Ticker == cleanTicker);
            }

            int totalCount = await query.CountAsync(ct);

            var item = await query
                .OrderByDescending(x => x.trade.CreatedAtUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new TradeSummaryDto(
                    x.trade.Id,
                    x.trade.ExternalTradeRef,
                    x.Ticker,
                    x.trade.Direction.ToString(),
                    x.trade.Status.ToString(),
                    x.trade.Quantity,
                    x.trade.PlannedEntryPrice,
                    x.trade.StopLossPrice,
                    x.trade.TargetPrice,
                    x.trade.ActualEntryPrice,
                    x.trade.ActualExitPrice,
                    x.trade.RealizedPnL,
                    x.trade.RMultiple,
                    x.trade.StrategyTag,
                    x.trade.Notes,
                    x.trade.CreatedAtUtc,
                    x.trade.OpenedAtUtc,
                    x.trade.ClosedAtUtc,
                    Convert.ToBase64String(x.trade.RowVersion))).ToListAsync(ct);

            return new PagedResult<TradeSummaryDto>(item, totalCount,page,pageSize);
        }
    }
}
