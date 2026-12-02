using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Whether that half had a source body at all. not_applicable means the sport has no configured source for that half.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceAvailability>))]
public sealed record SourceAvailability : OpenStringEnum<SourceAvailability>
{
    private SourceAvailability(string value) : base(value)
    {
    }

    public static readonly SourceAvailability Available = new("available");

    public static readonly SourceAvailability Unavailable = new("unavailable");

    public static readonly SourceAvailability NotApplicable = new("not_applicable");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onUnavailable,
        Func<TResult> onNotApplicable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Unavailable => onUnavailable(),
            _ when this == NotApplicable => onNotApplicable(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable, Action onUnavailable, Action onNotApplicable, Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Unavailable) onUnavailable();
        else if (this == NotApplicable) onNotApplicable();
        else otherwise(Value);
    }
}
