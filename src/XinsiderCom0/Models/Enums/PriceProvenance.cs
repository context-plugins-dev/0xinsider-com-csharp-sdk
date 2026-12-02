using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Which provider price observation supplies this leg.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PriceProvenance>))]
public sealed record PriceProvenance : OpenStringEnum<PriceProvenance>
{
    private PriceProvenance(string value) : base(value)
    {
    }

    public static readonly PriceProvenance GammaOutcomePrices = new("gamma_outcome_prices");

    public static readonly PriceProvenance ClobDisplay = new("clob_display");

    public TResult Match<TResult>(Func<TResult> onGammaOutcomePrices,
        Func<TResult> onClobDisplay,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GammaOutcomePrices => onGammaOutcomePrices(),
            _ when this == ClobDisplay => onClobDisplay(),
            _ => otherwise(Value)
        };

    public void Match(Action onGammaOutcomePrices, Action onClobDisplay, Action<string> otherwise)
    {
        if (this == GammaOutcomePrices) onGammaOutcomePrices();
        else if (this == ClobDisplay) onClobDisplay();
        else otherwise(Value);
    }
}
