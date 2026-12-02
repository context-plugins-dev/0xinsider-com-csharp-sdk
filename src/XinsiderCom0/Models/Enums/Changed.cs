using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Changed>))]
public sealed record Changed : OpenStringEnum<Changed>
{
    private Changed(string value) : base(value)
    {
    }

    public static readonly Changed Scores = new("scores");

    public static readonly Changed Status = new("status");

    public static readonly Changed Period = new("period");

    public static readonly Changed Live = new("live");

    public static readonly Changed Ended = new("ended");

    public TResult Match<TResult>(Func<TResult> onScores,
        Func<TResult> onStatus,
        Func<TResult> onPeriod,
        Func<TResult> onLive,
        Func<TResult> onEnded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Scores => onScores(),
            _ when this == Status => onStatus(),
            _ when this == Period => onPeriod(),
            _ when this == Live => onLive(),
            _ when this == Ended => onEnded(),
            _ => otherwise(Value)
        };

    public void Match(Action onScores,
        Action onStatus,
        Action onPeriod,
        Action onLive,
        Action onEnded,
        Action<string> otherwise)
    {
        if (this == Scores) onScores();
        else if (this == Status) onStatus();
        else if (this == Period) onPeriod();
        else if (this == Live) onLive();
        else if (this == Ended) onEnded();
        else otherwise(Value);
    }
}
