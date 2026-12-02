using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Traders;

/// <summary>
/// The inputs of the GetTraderExportStatus operation.
/// </summary>
public sealed record GetTraderExportStatusRequest
{
    /// <summary>
    /// Trader wallet address (0x...), known trader username-style lookup, or trd_-prefixed trader ID emitted by this API.
    /// </summary>
    public required string Address { get; init; }

    /// <summary>
    /// Export job id returned by the submit route.
    /// </summary>
    public required long JobId { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }
}
