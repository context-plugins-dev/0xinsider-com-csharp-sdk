using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status20XinsiderComMarketsApi>))]
public sealed record Status20XinsiderComMarketsApi : OpenStringEnum<Status20XinsiderComMarketsApi>
{
    private Status20XinsiderComMarketsApi(string value) : base(value)
    {
    }

    public static readonly Status20XinsiderComMarketsApi Live = new("live");

    public static readonly Status20XinsiderComMarketsApi Insufficient = new("insufficient");

    public static readonly Status20XinsiderComMarketsApi Stale = new("stale");

    public static readonly Status20XinsiderComMarketsApi Unknown = new("unknown");

    public static readonly Status20XinsiderComMarketsApi Degraded = new("degraded");

    public TResult Match<TResult>(Func<TResult> onLive,
        Func<TResult> onInsufficient,
        Func<TResult> onStale,
        Func<TResult> onUnknown,
        Func<TResult> onDegraded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Live => onLive(),
            _ when this == Insufficient => onInsufficient(),
            _ when this == Stale => onStale(),
            _ when this == Unknown => onUnknown(),
            _ when this == Degraded => onDegraded(),
            _ => otherwise(Value)
        };

    public void Match(Action onLive,
        Action onInsufficient,
        Action onStale,
        Action onUnknown,
        Action onDegraded,
        Action<string> otherwise)
    {
        if (this == Live) onLive();
        else if (this == Insufficient) onInsufficient();
        else if (this == Stale) onStale();
        else if (this == Unknown) onUnknown();
        else if (this == Degraded) onDegraded();
        else otherwise(Value);
    }
}
