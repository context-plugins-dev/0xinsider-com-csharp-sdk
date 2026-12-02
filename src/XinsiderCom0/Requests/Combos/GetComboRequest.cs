using System.ComponentModel.DataAnnotations;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Combos;

/// <summary>
/// The inputs of the GetCombo operation.
/// </summary>
public sealed record GetComboRequest
{
    /// <summary>
    /// Combo identifier: 0x followed by 62 lowercase hex characters. This differs from a binary market condition ID.
    /// </summary>
    [RegularExpression("^0x[0-9a-f]{62}$")]
    public required string ConditionId { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// ETag from a prior response; a matching representation returns 304.
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
