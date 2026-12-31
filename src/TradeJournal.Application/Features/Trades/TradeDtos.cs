namespace TradeJounal.Application.Features.Trades;


public sealed record TradeSummaryDto(
    Guid Id,
    string ExternalTradeRef,
    string Ticker,
    string Direction,
    string Status,
    int Quantity,
    decimal PlannedEntryPrice,
    decimal StopLossPrice,
    decimal? TargetPrice,
    decimal? ActualEntryPrice,
    decimal? ActualExitPrice,
    decimal? RealizedPnL,
    decimal? RMultiple,
    string StrategyTag,
    string? Notes,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? OpenedAtUtc,
    DateTimeOffset? ClosedAtUtc,
    string RowVersion);

// Requests sent FROM Angular TO the API
public sealed record CreateTradePlanRequest(
    string ExternalTradeRef,
    Guid StockSymbolId,
    string Direction,
    int Quantity,
    decimal PlannedEntryPrice,
    decimal StopLossPrice,
    decimal? TargetPrice,
    string StrategyTag,
    string? Notes);

public sealed record OpenTradeRequest(decimal ActualEntryPrice, string RowVersion);
public sealed record CloseTradeRequest(decimal ExitPrice, string RowVersion);
public sealed record CancelTradeRequest(string Reason, string RowVersion);