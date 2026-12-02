using XinsiderCom0.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Markets;

/// <summary>
/// The inputs of the BatchGetMarketIntel operation.
/// </summary>
public sealed record BatchGetMarketIntelRequest
{
    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// Batch market-intelligence request. Supply 1-25 condition IDs and an optional shared timeframe.
    /// </summary>
    public required ApiV1MarketsIntelBatchRequest Body { get; init; }
}
