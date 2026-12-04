using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusSports>))]
public sealed class StatusSports : OpenStringEnum<StatusSports>
{
    private StatusSports(string value) : base(value)
    {
    }

    public static readonly StatusSports Fresh = new("fresh");

    public static readonly StatusSports Stale = new("stale");

    public static readonly StatusSports NotLive = new("not_live");

    public static readonly StatusSports Unavailable = new("unavailable");

    public TResult Match<TResult>(Func<TResult> onFresh,
        Func<TResult> onStale,
        Func<TResult> onNotLive,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fresh => onFresh(),
            _ when this == Stale => onStale(),
            _ when this == NotLive => onNotLive(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onFresh, Action onStale, Action onNotLive, Action onUnavailable, Action<string> otherwise)
    {
        if (this == Fresh) onFresh();
        else if (this == Stale) onStale();
        else if (this == NotLive) onNotLive();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
