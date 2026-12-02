using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Aggregate recent flow direction on the market; null when unavailable.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetSide>))]
public sealed record NetSide : OpenStringEnum<NetSide>
{
    private NetSide(string value) : base(value)
    {
    }

    public static readonly NetSide Buy = new("BUY");

    public static readonly NetSide Sell = new("SELL");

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
