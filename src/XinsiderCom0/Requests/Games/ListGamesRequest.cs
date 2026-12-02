using System;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Games;

/// <summary>
/// The inputs of the ListGames operation.
/// </summary>
public sealed record ListGamesRequest
{
    /// <summary>
    /// Canonical sport bucket, case-insensitive, with - and _ read as a space: table-tennis and Table Tennis are the same bucket. Omit for every covered sport. A bucket this deployment does not serve returns an empty page.
    /// </summary>
    public string? Sport { get; init; }

    /// <summary>
    /// League tag, case-insensitive, as coverage.leagues spells it: nfl, epl, cs2, euroleague. EuroLeague games use sport=Basketball and league=euroleague. Omit for every league inside the selected sports.
    /// </summary>
    public string? League { get; init; }

    /// <summary>
    /// Keep only games in this state. A value outside the enum returns an empty page.
    /// </summary>
    public Status0XinsiderComGamesApi? Status { get; init; }

    /// <summary>
    /// RFC 3339 instant. Keep only games whose kickoff is at or after it. Games with no published kickoff are excluded whenever either bound is set.
    /// </summary>
    public DateTimeOffset? StartsAfter { get; init; }

    /// <summary>
    /// RFC 3339 instant. Keep only games whose kickoff is at or before it. Must be at or after starts_after.
    /// </summary>
    public DateTimeOffset? StartsBefore { get; init; }

    /// <summary>
    /// Page size. Out-of-range values are clamped to 1..100.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Opaque gms_v1_ cursor from next_cursor. It pins the page position (kickoff and event_slug), not a snapshot: the catalog is live, so a game added or removed between pages moves with it. A cursor this endpoint did not issue returns 400 with error.param=cursor.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// Conditional GET using a weak semantic ETag from an earlier response. A matching payload returns 304 with an empty body; request_id, cost and as_of are excluded from the validator, so a rebuilt but unchanged catalog still revalidates.
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
