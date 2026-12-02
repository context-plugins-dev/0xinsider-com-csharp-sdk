using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Requests.LargeTrades;

/// <summary>
/// The inputs of the ListWhaleTradeCounterpartyMakers operation.
/// </summary>
public sealed record ListWhaleTradeCounterpartyMakersRequest
{
    /// <summary>
    /// Whale trade ID. Accepts wt_-prefixed or raw whale_alerts.id.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Counterparty execution ID from the parent response.
    /// </summary>
    public required string ExecutionId { get; init; }

    /// <summary>
    /// Counterparty snapshot ID from the whale trade detail response.
    /// </summary>
    public required string SnapshotId { get; init; }

    /// <summary>
    /// Opaque cursor from the previous response's next_cursor.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of maker rows to return. Out-of-range values are clamped to 1..100.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 100;
}
