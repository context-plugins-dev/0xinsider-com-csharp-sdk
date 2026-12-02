using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// <c>cached</c>: the shared holder snapshot, at most 180 s old at compute time. <c>live</c>: the provider answered a fresh complete walk for this compute.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Source0XinsiderComMarketsApi>))]
public sealed record Source0XinsiderComMarketsApi : OpenStringEnum<Source0XinsiderComMarketsApi>
{
    private Source0XinsiderComMarketsApi(string value) : base(value)
    {
    }

    public static readonly Source0XinsiderComMarketsApi Cached = new("cached");

    public static readonly Source0XinsiderComMarketsApi Live = new("live");

    public TResult Match<TResult>(Func<TResult> onCached, Func<TResult> onLive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cached => onCached(),
            _ when this == Live => onLive(),
            _ => otherwise(Value)
        };

    public void Match(Action onCached, Action onLive, Action<string> otherwise)
    {
        if (this == Cached) onCached();
        else if (this == Live) onLive();
        else otherwise(Value);
    }
}
