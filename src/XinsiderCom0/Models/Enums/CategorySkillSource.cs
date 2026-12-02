using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Whole filtered snapshot category-evidence status before pagination. Operational live always remains partial source coverage.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CategorySkillSource>))]
public sealed record CategorySkillSource : OpenStringEnum<CategorySkillSource>
{
    private CategorySkillSource(string value) : base(value)
    {
    }

    public static readonly CategorySkillSource Live = new("live");

    public static readonly CategorySkillSource Partial = new("partial");

    public static readonly CategorySkillSource Degraded = new("degraded");

    public static readonly CategorySkillSource Unavailable = new("unavailable");

    public TResult Match<TResult>(Func<TResult> onLive,
        Func<TResult> onPartial,
        Func<TResult> onDegraded,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Live => onLive(),
            _ when this == Partial => onPartial(),
            _ when this == Degraded => onDegraded(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onLive,
        Action onPartial,
        Action onDegraded,
        Action onUnavailable,
        Action<string> otherwise)
    {
        if (this == Live) onLive();
        else if (this == Partial) onPartial();
        else if (this == Degraded) onDegraded();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
