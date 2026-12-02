using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Sort0XinsiderComLargeTradesApi>))]
public sealed record Sort0XinsiderComLargeTradesApi : OpenStringEnum<Sort0XinsiderComLargeTradesApi>
{
    private Sort0XinsiderComLargeTradesApi(string value) : base(value)
    {
    }

    public static readonly Sort0XinsiderComLargeTradesApi Recent = new("recent");

    public static readonly Sort0XinsiderComLargeTradesApi MarketVolumeShare = new("market_volume_share");

    public TResult Match<TResult>(Func<TResult> onRecent,
        Func<TResult> onMarketVolumeShare,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Recent => onRecent(),
            _ when this == MarketVolumeShare => onMarketVolumeShare(),
            _ => otherwise(Value)
        };

    public void Match(Action onRecent, Action onMarketVolumeShare, Action<string> otherwise)
    {
        if (this == Recent) onRecent();
        else if (this == MarketVolumeShare) onMarketVolumeShare();
        else otherwise(Value);
    }
}
