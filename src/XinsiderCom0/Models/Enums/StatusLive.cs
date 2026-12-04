using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusLive>))]
public sealed class StatusLive : OpenStringEnum<StatusLive>
{
    private StatusLive(string value) : base(value)
    {
    }

    public static readonly StatusLive Live = new("live");

    public static readonly StatusLive Insufficient = new("insufficient");

    public static readonly StatusLive Stale = new("stale");

    public static readonly StatusLive Unknown = new("unknown");

    public static readonly StatusLive Degraded = new("degraded");

    public TResult Match<TResult>(Func<TResult> onLive,
        Func<TResult> onInsufficient,
        Func<TResult> onStale,
        Func<TResult> onUnknown,
        Func<TResult> onDegraded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Live => onLive(),
            _ when this == Insufficient => onInsufficient(),
            _ when this == Stale => onStale(),
            _ when this == Unknown => onUnknown(),
            _ when this == Degraded => onDegraded(),
            _ => otherwise(Value)
        };

    public void Match(Action onLive,
        Action onInsufficient,
        Action onStale,
        Action onUnknown,
        Action onDegraded,
        Action<string> otherwise)
    {
        if (this == Live) onLive();
        else if (this == Insufficient) onInsufficient();
        else if (this == Stale) onStale();
        else if (this == Unknown) onUnknown();
        else if (this == Degraded) onDegraded();
        else otherwise(Value);
    }
}
