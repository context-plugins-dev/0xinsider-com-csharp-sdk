using System;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.LargeTrades;

/// <summary>
/// The inputs of the ListWhaleTradeHistory operation.
/// </summary>
public sealed record ListWhaleTradeHistoryRequest
{
    /// <summary>
    /// Maximum number of historical large trades to return. Out-of-range values are clamped to 1..100.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Pagination cursor from previous response's next_cursor. Prefix: wth_. URL-encode when replaying as a query parameter.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Minimum trade size in USD.
    /// </summary>
    public double MinSize { get; init; } = 5000d;

    /// <summary>
    /// Exact raw provider condition_id. Unknown markets return an empty list.
    /// </summary>
    public string? ConditionId { get; init; }

    /// <summary>
    /// Trader wallet address, timestamp-suffixed wallet alias, or username resolved against the traders table. Unknown traders return an empty list.
    /// </summary>
    public string? Trader { get; init; }

    /// <summary>
    /// Filter by market category (case-insensitive). A canonical bucket name (e.g. Basketball) matches every provider member that folds into it (NBA, WNBA, NCAAB); a raw provider value also resolves to its bucket. Sports and esports only (#27430): a category outside them returns 400 bad_request with param category and names the accepted buckets.
    /// </summary>
    public string? Category { get; init; }

    /// <summary>
    /// Minimum trader grade.
    /// </summary>
    public MinGrade? MinGrade { get; init; }

    /// <summary>
    /// When true, return only rows with persisted suspicion_score &gt;= 60. The filter is applied before SQL-backed limit + 1 pagination.
    /// </summary>
    public bool SuspiciousOnly { get; init; } = false;

    /// <summary>
    /// Filter by whale_alerts.platform. all is equivalent to omitted.
    /// </summary>
    public Platform? Platform { get; init; }

    /// <summary>
    /// Inclusive RFC3339 lower bound on whale_alerts.traded_at.
    /// </summary>
    public DateTimeOffset? From { get; init; }

    /// <summary>
    /// Exclusive RFC3339 upper bound on whale_alerts.traded_at. Must be after from when both are present.
    /// </summary>
    public DateTimeOffset? To { get; init; }

    /// <summary>
    /// Keep only trades whose market_volume_share is known and at least this. A fraction, not a percent: 0.01 is one percent of the market's traded volume. A trade whose share is unavailable is never returned by a non-zero value, because an unavailable share cannot be said to clear a floor.
    /// </summary>
    [Minimum(0.0)]
    [Maximum(1.0)]
    public double? MinMarketVolumeShare { get; init; }

    /// <summary>
    /// Order of the returned page. recent is newest first and is the default. market_volume_share ranks by each trade's share of its market's traded volume, biggest first, with a trade whose share is unavailable last. That ranking reads from, or the last 30 days when from is omitted, for the same reason. A cursor is bound to the order it was minted in, so a continuation cannot cross from one order into the other.
    /// </summary>
    public Sort0XinsiderComLargeTradesApi Sort { get; init; } = Sort0XinsiderComLargeTradesApi.Recent;

    /// <summary>
    /// Conditional GET validator from a previous ETag. Matching values return 304 Not Modified with an empty body.
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
