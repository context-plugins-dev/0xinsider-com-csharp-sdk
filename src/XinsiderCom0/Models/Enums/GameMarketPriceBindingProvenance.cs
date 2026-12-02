using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// How the existing sports-board writer bound prices to competitors.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GameMarketPriceBindingProvenance>))]
public sealed record GameMarketPriceBindingProvenance : OpenStringEnum<GameMarketPriceBindingProvenance>
{
    private GameMarketPriceBindingProvenance(string value) : base(value)
    {
    }

    public static readonly GameMarketPriceBindingProvenance ProviderIds = new("provider_ids");

    public static readonly GameMarketPriceBindingProvenance ExactLabels = new("exact_labels");

    public static readonly GameMarketPriceBindingProvenance ContainmentLabels = new("containment_labels");

    public static readonly GameMarketPriceBindingProvenance Elimination = new("elimination");

    public TResult Match<TResult>(Func<TResult> onProviderIds,
        Func<TResult> onExactLabels,
        Func<TResult> onContainmentLabels,
        Func<TResult> onElimination,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ProviderIds => onProviderIds(),
            _ when this == ExactLabels => onExactLabels(),
            _ when this == ContainmentLabels => onContainmentLabels(),
            _ when this == Elimination => onElimination(),
            _ => otherwise(Value)
        };

    public void Match(Action onProviderIds,
        Action onExactLabels,
        Action onContainmentLabels,
        Action onElimination,
        Action<string> otherwise)
    {
        if (this == ProviderIds) onProviderIds();
        else if (this == ExactLabels) onExactLabels();
        else if (this == ContainmentLabels) onContainmentLabels();
        else if (this == Elimination) onElimination();
        else otherwise(Value);
    }
}
