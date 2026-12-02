using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// fresh when every group is fresh, unavailable when every group is unavailable, and partial in every other case.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status10XinsiderComTradersApi>))]
public sealed record Status10XinsiderComTradersApi : OpenStringEnum<Status10XinsiderComTradersApi>
{
    private Status10XinsiderComTradersApi(string value) : base(value)
    {
    }

    public static readonly Status10XinsiderComTradersApi Fresh = new("fresh");

    public static readonly Status10XinsiderComTradersApi Partial = new("partial");

    public static readonly Status10XinsiderComTradersApi Unknown = new("unknown");

    public static readonly Status10XinsiderComTradersApi Untracked = new("untracked");

    public static readonly Status10XinsiderComTradersApi Unavailable = new("unavailable");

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
