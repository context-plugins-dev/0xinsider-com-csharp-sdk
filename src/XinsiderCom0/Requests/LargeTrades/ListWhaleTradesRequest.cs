using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.LargeTrades;

/// <summary>
/// The inputs of the ListWhaleTrades operation.
/// </summary>
public sealed record ListWhaleTradesRequest
{
    /// <summary>
    /// Maximum number of recent large trades to return. Out-of-range values are clamped to 1..100.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Pagination cursor from previous response's next_cursor.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Minimum trade size in USD.
    /// </summary>
    public double MinSize { get; init; } = 5000d;

    /// <summary>
    /// Filter by market category (case-insensitive). A canonical bucket name (e.g. Basketball) matches every provider member that folds into it (NBA, WNBA, NCAAB); a raw provider value also resolves to its bucket. Sports and esports only (#27430): a category outside them returns 400 bad_request with param category and names the accepted buckets.
    /// </summary>
    public string? Category { get; init; }

    /// <summary>
    /// Minimum trader grade as of today (trader.grade). A means S or A, B means S, A or B.
    /// </summary>
    public MinGrade? MinGrade { get; init; }

    /// <summary>
    /// When true, return only rows with persisted suspicion_score &gt;= 60. The filter is applied before SQL-backed limit + 1 pagination.
    /// </summary>
    public bool SuspiciousOnly { get; init; } = false;

    /// <summary>
    /// Keep only trades whose market_volume_share is known and at least this. A fraction, not a percent: 0.01 is one percent of the market's traded volume. A trade whose share is unavailable is never returned by a non-zero value, because an unavailable share cannot be said to clear a floor.
    /// </summary>
    [Minimum(0.0)]
    [Maximum(1.0)]
    public double? MinMarketVolumeShare { get; init; }

    /// <summary>
    /// Order of the returned page. recent is newest first and is the default. market_volume_share ranks by each trade's share of its market's traded volume, biggest first, with a trade whose share is unavailable last. That ranking reads the last 30 days, because the share is computed for each request and an unbounded ranking cannot be served inside the documented latency budget. A cursor is bound to the order it was minted in, so a continuation cannot cross from one order into the other.
    /// </summary>
    public Sort0XinsiderComLargeTradesApi Sort { get; init; } = Sort0XinsiderComLargeTradesApi.Recent;

    /// <summary>
    /// Return only the trades recorded after this one. Pass the id of a large trade this API returned (wt_&lt;n&gt;, or the bare integer). The answer keeps the list shape and newest-first order, and next_cursor pages within it. After means commit order: a trade recorded late with an earlier traded_at is still returned, and a trade whose write has not committed yet is returned on a later poll, never skipped. To poll, send the id of the first trade on the first page of your last answer that had trades, with If-None-Match set to the ETag you last received; when nothing new was recorded the answer is 304 with an empty body. A late trade can come back once, so deduplicate on id. Only with sort=recent. An id that names no trade, or one more than 10000 trades behind the newest, answers 400 with error.param since; request the list without since and continue from its first trade.
    /// </summary>
    public string? Since { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// Conditional GET validator from a previous ETag. Matching values return 304 Not Modified with an empty body.
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
