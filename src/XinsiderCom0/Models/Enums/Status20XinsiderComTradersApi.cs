using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// fresh: served, and as_of carries this group's real observation or computation clock. partial: some of the group's fields are served and some are missing. unknown: served, and this read has no clock for it, so no age may be inferred. untracked: 0xinsider does not track this group for this subject, by design. unavailable: the group could not be served. New values may be added; treat one you do not recognize as unknown. fresh means the group is tracked and clocked, not that it is inside any particular tolerance: compare as_of against your own.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status20XinsiderComTradersApi>))]
public sealed record Status20XinsiderComTradersApi : OpenStringEnum<Status20XinsiderComTradersApi>
{
    private Status20XinsiderComTradersApi(string value) : base(value)
    {
    }

    public static readonly Status20XinsiderComTradersApi Fresh = new("fresh");

    public static readonly Status20XinsiderComTradersApi Partial = new("partial");

    public static readonly Status20XinsiderComTradersApi Unknown = new("unknown");

    public static readonly Status20XinsiderComTradersApi Untracked = new("untracked");

    public static readonly Status20XinsiderComTradersApi Unavailable = new("unavailable");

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
