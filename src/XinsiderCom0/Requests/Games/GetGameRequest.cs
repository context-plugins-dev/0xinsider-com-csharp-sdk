using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Games;

/// <summary>
/// The inputs of the GetGame operation.
/// </summary>
public sealed record GetGameRequest
{
    /// <summary>
    /// The game's event slug, for example nfl-buf-nyj-2026-09-22. Matched case-insensitively.
    /// </summary>
    public required string EventSlug { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// Conditional GET using a weak semantic ETag from an earlier response. A matching payload returns 304 with an empty body; request_id, cost and as_of are excluded from the validator, so a rebuilt but unchanged catalog still revalidates.
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
