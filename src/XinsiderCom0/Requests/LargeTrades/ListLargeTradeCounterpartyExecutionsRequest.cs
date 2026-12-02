using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.LargeTrades;

/// <summary>
/// The inputs of the ListLargeTradeCounterpartyExecutions operation.
/// </summary>
public sealed record ListLargeTradeCounterpartyExecutionsRequest
{
    /// <summary>
    /// Large trade ID. Accepts wt_-prefixed or raw whale_alerts.id.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Counterparty snapshot ID from the large trade detail response.
    /// </summary>
    public required string SnapshotId { get; init; }

    /// <summary>
    /// Opaque cursor from the previous response's next_cursor.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of counterparty execution rows to return. Out-of-range values are clamped to 1..100.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 100;

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }
}
