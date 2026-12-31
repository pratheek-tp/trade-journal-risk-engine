using System;
using System.Collections.Generic;
using System.Text;
using TradeJounal.Application.Common;
using TradeJounal.Application.Features.Trades;

namespace TradeJounal.Application.Interface
{
    public interface ITradeReadRepository
    {
        Task<PagedResult<TradeSummaryDto>> GetPagedAsync(Guid? userid, string? status, string? tiker, int page, int pageSize, CancellationToken ct);
    }
}
