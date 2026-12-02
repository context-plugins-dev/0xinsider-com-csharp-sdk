using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Sort0XinsiderComMarketsApi>))]
public sealed record Sort0XinsiderComMarketsApi : OpenStringEnum<Sort0XinsiderComMarketsApi>
{
    private Sort0XinsiderComMarketsApi(string value) : base(value)
    {
    }

    public static readonly Sort0XinsiderComMarketsApi Trending = new("trending");

    public static readonly Sort0XinsiderComMarketsApi Hot = new("hot");

    public static readonly Sort0XinsiderComMarketsApi Expiring = new("expiring");

    public static readonly Sort0XinsiderComMarketsApi LargeTrades = new("large_trades");

    public static readonly Sort0XinsiderComMarketsApi Whales = new("whales");

    public static readonly Sort0XinsiderComMarketsApi Volume = new("volume");

    public static readonly Sort0XinsiderComMarketsApi Newest = new("newest");

    public TResult Match<TResult>(Func<TResult> onTrending,
        Func<TResult> onHot,
        Func<TResult> onExpiring,
        Func<TResult> onLargeTrades,
        Func<TResult> onWhales,
        Func<TResult> onVolume,
        Func<TResult> onNewest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Trending => onTrending(),
            _ when this == Hot => onHot(),
            _ when this == Expiring => onExpiring(),
            _ when this == LargeTrades => onLargeTrades(),
            _ when this == Whales => onWhales(),
            _ when this == Volume => onVolume(),
            _ when this == Newest => onNewest(),
            _ => otherwise(Value)
        };

    public void Match(Action onTrending,
        Action onHot,
        Action onExpiring,
        Action onLargeTrades,
        Action onWhales,
        Action onVolume,
        Action onNewest,
        Action<string> otherwise)
    {
        if (this == Trending) onTrending();
        else if (this == Hot) onHot();
        else if (this == Expiring) onExpiring();
        else if (this == LargeTrades) onLargeTrades();
        else if (this == Whales) onWhales();
        else if (this == Volume) onVolume();
        else if (this == Newest) onNewest();
        else otherwise(Value);
    }
}
