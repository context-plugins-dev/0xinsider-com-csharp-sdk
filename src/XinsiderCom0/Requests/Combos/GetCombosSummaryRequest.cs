using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Combos;

/// <summary>
/// The inputs of the GetCombosSummary operation.
/// </summary>
public sealed record GetCombosSummaryRequest
{
    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// ETag from a prior response; a matching representation returns 304.
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
