using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status6>))]
public sealed record Status6 : OpenStringEnum<Status6>
{
    private Status6(string value) : base(value)
    {
    }

    public static readonly Status6 Fresh = new("fresh");

    public static readonly Status6 Refreshing = new("refreshing");

    public static readonly Status6 Stale = new("stale");

    public static readonly Status6 NotLive = new("not_live");

    public static readonly Status6 Unknown = new("unknown");

    public static readonly Status6 Unavailable = new("unavailable");

    public TResult Match<TResult>(Func<TResult> onFresh,
        Func<TResult> onRefreshing,
        Func<TResult> onStale,
        Func<TResult> onNotLive,
        Func<TResult> onUnknown,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fresh => onFresh(),
            _ when this == Refreshing => onRefreshing(),
            _ when this == Stale => onStale(),
            _ when this == NotLive => onNotLive(),
            _ when this == Unknown => onUnknown(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onFresh,
        Action onRefreshing,
        Action onStale,
        Action onNotLive,
        Action onUnknown,
        Action onUnavailable,
        Action<string> otherwise)
    {
        if (this == Fresh) onFresh();
        else if (this == Refreshing) onRefreshing();
        else if (this == Stale) onStale();
        else if (this == NotLive) onNotLive();
        else if (this == Unknown) onUnknown();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
