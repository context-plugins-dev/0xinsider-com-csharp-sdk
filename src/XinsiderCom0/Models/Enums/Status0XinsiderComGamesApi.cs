using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status0XinsiderComGamesApi>))]
public sealed record Status0XinsiderComGamesApi : OpenStringEnum<Status0XinsiderComGamesApi>
{
    private Status0XinsiderComGamesApi(string value) : base(value)
    {
    }

    public static readonly Status0XinsiderComGamesApi Scheduled = new("scheduled");

    public static readonly Status0XinsiderComGamesApi Live = new("live");

    public static readonly Status0XinsiderComGamesApi Paused = new("paused");

    public static readonly Status0XinsiderComGamesApi Ended = new("ended");

    public static readonly Status0XinsiderComGamesApi Postponed = new("postponed");

    public static readonly Status0XinsiderComGamesApi Cancelled = new("cancelled");

    public static readonly Status0XinsiderComGamesApi Suspended = new("suspended");

    public static readonly Status0XinsiderComGamesApi Delayed = new("delayed");

    public static readonly Status0XinsiderComGamesApi Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onScheduled,
        Func<TResult> onLive,
        Func<TResult> onPaused,
        Func<TResult> onEnded,
        Func<TResult> onPostponed,
        Func<TResult> onCancelled,
        Func<TResult> onSuspended,
        Func<TResult> onDelayed,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Scheduled => onScheduled(),
            _ when this == Live => onLive(),
            _ when this == Paused => onPaused(),
            _ when this == Ended => onEnded(),
            _ when this == Postponed => onPostponed(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Suspended => onSuspended(),
            _ when this == Delayed => onDelayed(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onScheduled,
        Action onLive,
        Action onPaused,
        Action onEnded,
        Action onPostponed,
        Action onCancelled,
        Action onSuspended,
        Action onDelayed,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Scheduled) onScheduled();
        else if (this == Live) onLive();
        else if (this == Paused) onPaused();
        else if (this == Ended) onEnded();
        else if (this == Postponed) onPostponed();
        else if (this == Cancelled) onCancelled();
        else if (this == Suspended) onSuspended();
        else if (this == Delayed) onDelayed();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
