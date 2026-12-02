using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.LargePositions;

/// <summary>
/// The inputs of the ListLargePositions operation.
/// </summary>
public sealed record ListLargePositionsRequest
{
    /// <summary>
    /// Maximum number of large positions to return. Out-of-range values are clamped to 1..100.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Opaque pagination cursor from a previous response.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Minimum position value in USD. Raises the feed's own floor of 50,000 USD; a smaller value does not lower it.
    /// </summary>
    [Minimum(0.0)]
    public double? MinSize { get; init; }

    /// <summary>
    /// One RFC 4180 CSV record of exact current provider-backed market_canonical.category values. Legacy unquoted lists such as NBA,WNBA remain valid; values containing commas, quotes, or newlines are CSV-quoted. Matching is case-insensitive. Malformed quoted input fails closed as one unknown exact category. A value outside sports and esports returns 400 bad_request with param=category (#27305), as on GET /api/v1/markets/explore.
    /// </summary>
    public string? Category { get; init; }

    /// <summary>
    /// Minimum trader grade. Matched against the trader.grade each row returns, the wallet's current grade, so every row listed shows a grade at or above this floor.
    /// </summary>
    public MinGrade? MinGrade { get; init; }

    /// <summary>
    /// Scope to one market. Accepts the raw provider condition_id or the mkt_-prefixed market id (round-trips a value from a list response). Must be 0x followed by 64 hexadecimal characters after any mkt_ prefix is stripped; any other value returns 400. Polymarket-only; an unknown but well-formed id returns []. A market outside sports and esports returns 404 not_found with error.reason=market_out_of_scope (#27305).
    /// </summary>
    public string? ConditionId { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }
}
