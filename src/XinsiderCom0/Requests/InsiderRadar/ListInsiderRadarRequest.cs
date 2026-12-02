using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.InsiderRadar;

/// <summary>
/// The inputs of the ListInsiderRadar operation.
/// </summary>
public sealed record ListInsiderRadarRequest
{
    /// <summary>
    /// Maximum number of radar flags to return. Out-of-range values are clamped to 1..100.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Pagination cursor from previous response.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Minimum suspicion score (0-100). The live flag floor of 60 also applies.
    /// </summary>
    public double MinSuspicion { get; init; } = 0d;

    /// <summary>
    /// Compatible filter. flag selects live threshold crossings. watch returns no rows because no live watch policy exists.
    /// </summary>
    public Severity? Severity { get; init; }

    /// <summary>
    /// Pagination mode. live (default) keeps the 120-second response cache; stable pins the walk to one published scoring generation and binds the cursor to the limit and filters.
    /// </summary>
    public Mode Mode { get; init; } = Mode.Live;

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// Conditional GET validator from a previous ETag. Matching values return 304 Not Modified with an empty body.
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
