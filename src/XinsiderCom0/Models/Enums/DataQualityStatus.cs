using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// The trader body's whole-response data-quality status. Only fresh can satisfy max_age_s.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataQualityStatus>))]
public sealed record DataQualityStatus : OpenStringEnum<DataQualityStatus>
{
    private DataQualityStatus(string value) : base(value)
    {
    }

    public static readonly DataQualityStatus Fresh = new("fresh");

    public static readonly DataQualityStatus Partial = new("partial");

    public static readonly DataQualityStatus Unknown = new("unknown");

    public static readonly DataQualityStatus Untracked = new("untracked");

    public static readonly DataQualityStatus Unavailable = new("unavailable");

    public TResult Match<TResult>(Func<TResult> onFresh,
        Func<TResult> onPartial,
        Func<TResult> onUnknown,
        Func<TResult> onUntracked,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fresh => onFresh(),
            _ when this == Partial => onPartial(),
            _ when this == Unknown => onUnknown(),
            _ when this == Untracked => onUntracked(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onFresh,
        Action onPartial,
        Action onUnknown,
        Action onUntracked,
        Action onUnavailable,
        Action<string> otherwise)
    {
        if (this == Fresh) onFresh();
        else if (this == Partial) onPartial();
        else if (this == Unknown) onUnknown();
        else if (this == Untracked) onUntracked();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
