using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Why the upcoming-board source is (un)available. Board supply is one canonical-sport union: the bare category owns live truth and every configured composed league scope contributes upcoming rows; folded leagues without a configured board (currently NCAAB and CFL) are not in the upcoming union. available: every configured scope completed truthfully (a successful empty schedule still counts). capacity_limited: provider pagination or a configured upcoming cache published an intentionally bounded complete-event prefix; those rows are excluded from diagnostic-universe input and must not be treated as a complete upcoming universe. Cache-bound prefixes are limited to an exact 5,000,000-byte final envelope. source_unavailable: composition failed before a truthful union; resolved scope readers turn half failures into cold_unavailable, so fresh producers are whole-union identity reconciliation or a registry contract failure and carry zero rows. cold_unavailable: every scope completed but at least one reported its upcoming half unavailable because no servable entry was inside the stale-serve bound and the background warm did not land in time; it is not by itself proof of a provider outage. deadline_unavailable: an internal configured-scope deadline or the outer bounded fair wave expired. An internal deadline may retain healthy bare-category or sibling-scope rows; the outer wave records zero rows. These upcoming fields do not describe league live-membership availability. If the bare-category live scope fails, all live rows are dropped even when a league scope completed, because the bare category is the sole live-truth owner. not_configured: no upcoming scope applies to the sport. unknown: no cause was recorded; every computed snapshot reports a concrete status, so none reads unknown. board_upcoming_available is exactly board_upcoming_status == available.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BoardUpcomingStatus>))]
public sealed record BoardUpcomingStatus : OpenStringEnum<BoardUpcomingStatus>
{
    private BoardUpcomingStatus(string value) : base(value)
    {
    }

    public static readonly BoardUpcomingStatus Unknown = new("unknown");

    public static readonly BoardUpcomingStatus NotConfigured = new("not_configured");

    public static readonly BoardUpcomingStatus Available = new("available");

    public static readonly BoardUpcomingStatus CapacityLimited = new("capacity_limited");

    public static readonly BoardUpcomingStatus SourceUnavailable = new("source_unavailable");

    public static readonly BoardUpcomingStatus ColdUnavailable = new("cold_unavailable");

    public static readonly BoardUpcomingStatus DeadlineUnavailable = new("deadline_unavailable");

    public TResult Match<TResult>(Func<TResult> onUnknown,
        Func<TResult> onNotConfigured,
        Func<TResult> onAvailable,
        Func<TResult> onCapacityLimited,
        Func<TResult> onSourceUnavailable,
        Func<TResult> onColdUnavailable,
        Func<TResult> onDeadlineUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unknown => onUnknown(),
            _ when this == NotConfigured => onNotConfigured(),
            _ when this == Available => onAvailable(),
            _ when this == CapacityLimited => onCapacityLimited(),
            _ when this == SourceUnavailable => onSourceUnavailable(),
            _ when this == ColdUnavailable => onColdUnavailable(),
            _ when this == DeadlineUnavailable => onDeadlineUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknown,
        Action onNotConfigured,
        Action onAvailable,
        Action onCapacityLimited,
        Action onSourceUnavailable,
        Action onColdUnavailable,
        Action onDeadlineUnavailable,
        Action<string> otherwise)
    {
        if (this == Unknown) onUnknown();
        else if (this == NotConfigured) onNotConfigured();
        else if (this == Available) onAvailable();
        else if (this == CapacityLimited) onCapacityLimited();
        else if (this == SourceUnavailable) onSourceUnavailable();
        else if (this == ColdUnavailable) onColdUnavailable();
        else if (this == DeadlineUnavailable) onDeadlineUnavailable();
        else otherwise(Value);
    }
}
