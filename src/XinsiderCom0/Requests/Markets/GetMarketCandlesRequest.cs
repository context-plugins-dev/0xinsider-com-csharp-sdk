using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Markets;

/// <summary>
/// The inputs of the GetMarketCandles operation.
/// </summary>
public sealed record GetMarketCandlesRequest
{
    /// <summary>
    /// Market condition ID. Accepts the raw provider-backed condition_id returned by /api/v1/markets/search or /api/v1/markets/explore, or the mkt_-prefixed market.id emitted by V1 responses.
    /// </summary>
    public required string ConditionId { get; init; }

    /// <summary>
    /// Bucketing granularity. 1d aggregates by UTC calendar day, 1w by ISO week (Monday 00:00 UTC start). Defaults to 1d.
    /// </summary>
    public ResolutionGetMarketCandles Resolution { get; init; } = ResolutionGetMarketCandles._1D;

    /// <summary>
    /// Exclusive lower bound as a URL-decoded unix timestamp in seconds; points at or before this timestamp are omitted (the underlying daily snapshot read filters bucket_start &gt; from). If to is also present, from must be less than or equal to to. Note: for resolution=1w a surviving mid-week point can yield a weekly candle whose t (Monday 00:00 UTC) precedes from.
    /// </summary>
    public long? From { get; init; }

    /// <summary>
    /// Inclusive upper bound as a URL-decoded unix timestamp in seconds; points after this timestamp are omitted. If from is also present, from must be less than or equal to to.
    /// </summary>
    public long? To { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// Conditional GET validator from a previous ETag. Matching values return 304 Not Modified with an empty body.
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
