using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status10XinsiderComMarketsApi>))]
public sealed record Status10XinsiderComMarketsApi : OpenStringEnum<Status10XinsiderComMarketsApi>
{
    private Status10XinsiderComMarketsApi(string value) : base(value)
    {
    }

    public static readonly Status10XinsiderComMarketsApi Fresh = new("fresh");

    public static readonly Status10XinsiderComMarketsApi Stale = new("stale");

    public static readonly Status10XinsiderComMarketsApi Available = new("available");

    public static readonly Status10XinsiderComMarketsApi NotLive = new("not_live");

    public static readonly Status10XinsiderComMarketsApi Unavailable = new("unavailable");

    public TResult Match<TResult>(Func<TResult> onFresh,
        Func<TResult> onStale,
        Func<TResult> onAvailable,
        Func<TResult> onNotLive,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fresh => onFresh(),
            _ when this == Stale => onStale(),
            _ when this == Available => onAvailable(),
            _ when this == NotLive => onNotLive(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onFresh,
        Action onStale,
        Action onAvailable,
        Action onNotLive,
        Action onUnavailable,
        Action<string> otherwise)
    {
        if (this == Fresh) onFresh();
        else if (this == Stale) onStale();
        else if (this == Available) onAvailable();
        else if (this == NotLive) onNotLive();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
