using System.Collections.Generic;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Markets;

/// <summary>
/// The inputs of the GetMarketSnapshot operation.
/// </summary>
public sealed record GetMarketSnapshotRequest
{
    /// <summary>
    /// Market condition ID. Accepts the raw provider-backed condition_id returned by /api/v1/markets/search or /api/v1/markets/explore, or the mkt_-prefixed market.id emitted by V1 responses.
    /// </summary>
    public required string ConditionId { get; init; }

    /// <summary>
    /// Backward-compatible alias for expand. Repeatable: trust.
    /// </summary>
    public IReadOnlyList<Expand0XinsiderComMarketsApi>? Expand { get; init; }

    /// <summary>
    /// Include trust metadata for current_price and spread_bps. Repeatable: trust.
    /// </summary>
    public IReadOnlyList<Expand10XinsiderComMarketsApi>? ExpandQuery { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// Conditional GET validator from a previous ETag. Matching values return 304 Not Modified with an empty body.
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
