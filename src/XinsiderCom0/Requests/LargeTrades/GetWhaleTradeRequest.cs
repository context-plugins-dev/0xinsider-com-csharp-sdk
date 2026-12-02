namespace XinsiderCom0.Requests.LargeTrades;

/// <summary>
/// The inputs of the GetWhaleTrade operation.
/// </summary>
public sealed record GetWhaleTradeRequest
{
    /// <summary>
    /// Raw whale_alerts.id or wt_-prefixed whale trade id.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Conditional GET validator from a previous ETag. Matching values return 304 Not Modified with an empty body.
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
