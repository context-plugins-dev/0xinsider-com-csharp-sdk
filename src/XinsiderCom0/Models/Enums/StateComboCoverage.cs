using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StateComboCoverage>))]
public sealed class StateComboCoverage : OpenStringEnum<StateComboCoverage>
{
    private StateComboCoverage(string value) : base(value)
    {
    }

    public static readonly StateComboCoverage Paused = new("paused");

    public static readonly StateComboCoverage Uninitialized = new("uninitialized");

    public static readonly StateComboCoverage Stale = new("stale");

    public static readonly StateComboCoverage Backfilling = new("backfilling");

    public static readonly StateComboCoverage Live = new("live");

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
