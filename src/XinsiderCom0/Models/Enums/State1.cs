using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<State1>))]
public sealed record State1 : OpenStringEnum<State1>
{
    private State1(string value) : base(value)
    {
    }

    public static readonly State1 Paused = new("paused");

    public static readonly State1 Uninitialized = new("uninitialized");

    public static readonly State1 Stale = new("stale");

    public static readonly State1 Backfilling = new("backfilling");

    public static readonly State1 Live = new("live");

    public TResult Match<TResult>(Func<TResult> onPaused,
        Func<TResult> onUninitialized,
        Func<TResult> onStale,
        Func<TResult> onBackfilling,
        Func<TResult> onLive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Paused => onPaused(),
            _ when this == Uninitialized => onUninitialized(),
            _ when this == Stale => onStale(),
            _ when this == Backfilling => onBackfilling(),
            _ when this == Live => onLive(),
            _ => otherwise(Value)
        };

    public void Match(Action onPaused,
        Action onUninitialized,
        Action onStale,
        Action onBackfilling,
        Action onLive,
        Action<string> otherwise)
    {
        if (this == Paused) onPaused();
        else if (this == Uninitialized) onUninitialized();
        else if (this == Stale) onStale();
        else if (this == Backfilling) onBackfilling();
        else if (this == Live) onLive();
        else otherwise(Value);
    }
}
