using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// fresh when every group is fresh, unavailable when every group is unavailable, and partial in every other case.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status0XinsiderComLargeTradesApi>))]
public sealed record Status0XinsiderComLargeTradesApi : OpenStringEnum<Status0XinsiderComLargeTradesApi>
{
    private Status0XinsiderComLargeTradesApi(string value) : base(value)
    {
    }

    public static readonly Status0XinsiderComLargeTradesApi Fresh = new("fresh");

    public static readonly Status0XinsiderComLargeTradesApi Partial = new("partial");

    public static readonly Status0XinsiderComLargeTradesApi Unknown = new("unknown");

    public static readonly Status0XinsiderComLargeTradesApi Untracked = new("untracked");

    public static readonly Status0XinsiderComLargeTradesApi Unavailable = new("unavailable");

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
