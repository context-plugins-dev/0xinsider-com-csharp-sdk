using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Hot-streak tier (trailing-7d cross-sectional percentile); a separate axis from the all-time grade. Omitted when there is no recent activity.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StreakTier1>))]
public sealed record StreakTier1 : OpenStringEnum<StreakTier1>
{
    private StreakTier1(string value) : base(value)
    {
    }

    public static readonly StreakTier1 Hot = new("hot");

    public static readonly StreakTier1 Rising = new("rising");

    public static readonly StreakTier1 Neutral = new("neutral");

    public static readonly StreakTier1 Cooling = new("cooling");

    public static readonly StreakTier1 Cold = new("cold");

    public TResult Match<TResult>(Func<TResult> onHot,
        Func<TResult> onRising,
        Func<TResult> onNeutral,
        Func<TResult> onCooling,
        Func<TResult> onCold,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hot => onHot(),
            _ when this == Rising => onRising(),
            _ when this == Neutral => onNeutral(),
            _ when this == Cooling => onCooling(),
            _ when this == Cold => onCold(),
            _ => otherwise(Value)
        };

    public void Match(Action onHot,
        Action onRising,
        Action onNeutral,
        Action onCooling,
        Action onCold,
        Action<string> otherwise)
    {
        if (this == Hot) onHot();
        else if (this == Rising) onRising();
        else if (this == Neutral) onNeutral();
        else if (this == Cooling) onCooling();
        else if (this == Cold) onCold();
        else otherwise(Value);
    }
}
