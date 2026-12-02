using System.ComponentModel.DataAnnotations;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Content;

/// <summary>
/// The inputs of the SearchContent operation.
/// </summary>
public sealed record SearchContentRequest
{
    /// <summary>
    /// Search query. Must be 1-256 characters before whitespace trimming and non-empty after trimming.
    /// </summary>
    [StringLength(256, MinimumLength = 1)]
    public required string Q { get; init; }

    /// <summary>
    /// Maximum content items to return. Out-of-range values are clamped to 1..50.
    /// </summary>
    [Minimum(1)]
    [Maximum(50)]
    public int Limit { get; init; } = 10;

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }
}
