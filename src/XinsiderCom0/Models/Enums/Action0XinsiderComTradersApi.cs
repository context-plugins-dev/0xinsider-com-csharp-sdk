using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// The wallet's own side of this fill: buy or sell.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Action0XinsiderComTradersApi>))]
public sealed record Action0XinsiderComTradersApi : OpenStringEnum<Action0XinsiderComTradersApi>
{
    private Action0XinsiderComTradersApi(string value) : base(value)
    {
    }

    public static readonly Action0XinsiderComTradersApi Buy = new("buy");

    public static readonly Action0XinsiderComTradersApi Sell = new("sell");

    public TResult Match<TResult>(Func<TResult> onBuy, Func<TResult> onSell, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Buy => onBuy(),
            _ when this == Sell => onSell(),
            _ => otherwise(Value)
        };

    public void Match(Action onBuy, Action onSell, Action<string> otherwise)
    {
        if (this == Buy) onBuy();
        else if (this == Sell) onSell();
        else otherwise(Value);
    }
}
