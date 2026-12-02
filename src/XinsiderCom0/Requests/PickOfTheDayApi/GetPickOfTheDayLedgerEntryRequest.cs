using System.ComponentModel.DataAnnotations;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.PickOfTheDayApi;

/// <summary>
/// The inputs of the GetPickOfTheDayLedgerEntry operation.
/// </summary>
public sealed record GetPickOfTheDayLedgerEntryRequest
{
    /// <summary>
    /// Stable positive pick row id as canonical decimal text.
    /// </summary>
    [RegularExpression("^[1-9][0-9]*$")]
    public required string PickId { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// Conditional GET validator from a previous ETag. Matching values return 304 Not Modified with an empty body.
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
