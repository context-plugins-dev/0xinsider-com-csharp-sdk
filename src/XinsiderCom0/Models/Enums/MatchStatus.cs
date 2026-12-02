using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// The provider status folded onto one vocabulary across leagues. unknown means the provider sent a value this API has no meaning for; provider_status keeps that value verbatim. Omitted when no live-score frame carries a status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MatchStatus>))]
public sealed record MatchStatus : OpenStringEnum<MatchStatus>
{
    private MatchStatus(string value) : base(value)
    {
    }

    public static readonly MatchStatus Scheduled = new("scheduled");

    public static readonly MatchStatus InProgress = new("in_progress");

    public static readonly MatchStatus Halftime = new("halftime");

    public static readonly MatchStatus PenaltyShootout = new("penalty_shootout");

    public static readonly MatchStatus Delayed = new("delayed");

    public static readonly MatchStatus Suspended = new("suspended");

    public static readonly MatchStatus Final = new("final");

    public static readonly MatchStatus FinalOvertime = new("final_overtime");

    public static readonly MatchStatus FinalShootout = new("final_shootout");

    public static readonly MatchStatus Awarded = new("awarded");

    public static readonly MatchStatus Forfeit = new("forfeit");

    public static readonly MatchStatus NotNecessary = new("not_necessary");

    public static readonly MatchStatus Postponed = new("postponed");

    public static readonly MatchStatus Cancelled = new("cancelled");

    public static readonly MatchStatus Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onScheduled,
        Func<TResult> onInProgress,
        Func<TResult> onHalftime,
        Func<TResult> onPenaltyShootout,
        Func<TResult> onDelayed,
        Func<TResult> onSuspended,
        Func<TResult> onFinal,
        Func<TResult> onFinalOvertime,
        Func<TResult> onFinalShootout,
        Func<TResult> onAwarded,
        Func<TResult> onForfeit,
        Func<TResult> onNotNecessary,
        Func<TResult> onPostponed,
        Func<TResult> onCancelled,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Scheduled => onScheduled(),
            _ when this == InProgress => onInProgress(),
            _ when this == Halftime => onHalftime(),
            _ when this == PenaltyShootout => onPenaltyShootout(),
            _ when this == Delayed => onDelayed(),
            _ when this == Suspended => onSuspended(),
            _ when this == Final => onFinal(),
            _ when this == FinalOvertime => onFinalOvertime(),
            _ when this == FinalShootout => onFinalShootout(),
            _ when this == Awarded => onAwarded(),
            _ when this == Forfeit => onForfeit(),
            _ when this == NotNecessary => onNotNecessary(),
            _ when this == Postponed => onPostponed(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onScheduled,
        Action onInProgress,
        Action onHalftime,
        Action onPenaltyShootout,
        Action onDelayed,
        Action onSuspended,
        Action onFinal,
        Action onFinalOvertime,
        Action onFinalShootout,
        Action onAwarded,
        Action onForfeit,
        Action onNotNecessary,
        Action onPostponed,
        Action onCancelled,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Scheduled) onScheduled();
        else if (this == InProgress) onInProgress();
        else if (this == Halftime) onHalftime();
        else if (this == PenaltyShootout) onPenaltyShootout();
        else if (this == Delayed) onDelayed();
        else if (this == Suspended) onSuspended();
        else if (this == Final) onFinal();
        else if (this == FinalOvertime) onFinalOvertime();
        else if (this == FinalShootout) onFinalShootout();
        else if (this == Awarded) onAwarded();
        else if (this == Forfeit) onForfeit();
        else if (this == NotNecessary) onNotNecessary();
        else if (this == Postponed) onPostponed();
        else if (this == Cancelled) onCancelled();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
