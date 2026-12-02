using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Freshness of the cached source body, never inferred from the response clock or the row count.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceFreshness>))]
public sealed record SourceFreshness : OpenStringEnum<SourceFreshness>
{
    private SourceFreshness(string value) : base(value)
    {
    }

    public static readonly SourceFreshness Fresh = new("fresh");

    public static readonly SourceFreshness Stale = new("stale");

    public static readonly SourceFreshness Unknown = new("unknown");

    public static readonly SourceFreshness NotApplicable = new("not_applicable");

    public TResult Match<TResult>(Func<TResult> onFresh,
        Func<TResult> onStale,
        Func<TResult> onUnknown,
        Func<TResult> onNotApplicable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fresh => onFresh(),
            _ when this == Stale => onStale(),
            _ when this == Unknown => onUnknown(),
            _ when this == NotApplicable => onNotApplicable(),
            _ => otherwise(Value)
        };

    public void Match(Action onFresh,
        Action onStale,
        Action onUnknown,
        Action onNotApplicable,
        Action<string> otherwise)
    {
        if (this == Fresh) onFresh();
        else if (this == Stale) onStale();
        else if (this == Unknown) onUnknown();
        else if (this == NotApplicable) onNotApplicable();
        else otherwise(Value);
    }
}
