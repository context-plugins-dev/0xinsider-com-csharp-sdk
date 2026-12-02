using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Traders;

/// <summary>
/// The inputs of the GetPositionTimelineById operation.
/// </summary>
public sealed record GetPositionTimelineByIdRequest
{
    /// <summary>
    /// Trader identity: 0x... wallet address, username, trd_-prefixed trader id, bare integer traders.id, or @username. Resolved with precedence @username -&gt; wallet -&gt; trd_ -&gt; integer -&gt; username (a leading @ forces a username lookup, for all-digit usernames). Unknown identities return 404.
    /// </summary>
    public required string Trader { get; init; }

    /// <summary>
    /// Market condition_id. One timeline per (trader, market).
    /// </summary>
    public required string ConditionId { get; init; }

    /// <summary>
    /// Maximum number of timeline events to return. Out-of-range values are clamped to 1..100.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Pagination cursor from previous response's next_cursor.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// Conditional GET validator from a previous ETag. Matching values return 304 Not Modified with an empty body.
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
