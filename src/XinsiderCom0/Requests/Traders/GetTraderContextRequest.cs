using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Traders;

/// <summary>
/// The inputs of the GetTraderContext operation.
/// </summary>
public sealed record GetTraderContextRequest
{
    /// <summary>
    /// Ethereum wallet address (0x...), known trader username, or trd_-prefixed trader ID emitted by this API.
    /// </summary>
    public required string Address { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// Conditional GET validator from a previous ETag. Matching values return 304 Not Modified with an empty body.
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
