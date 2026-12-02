using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Which markets the report counts. sports_and_esports for a period that ends on or after 2026-10-21: totals, categories, top trades and the grade cohort cover sports and esports markets only. all_markets for an earlier period, whose stored report keeps every Polymarket market it published.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MarketScope>))]
public sealed record MarketScope : OpenStringEnum<MarketScope>
{
    private MarketScope(string value) : base(value)
    {
    }

    public static readonly MarketScope AllMarkets = new("all_markets");

    public static readonly MarketScope SportsAndEsports = new("sports_and_esports");

    public TResult Match<TResult>(Func<TResult> onAllMarkets,
        Func<TResult> onSportsAndEsports,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AllMarkets => onAllMarkets(),
            _ when this == SportsAndEsports => onSportsAndEsports(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllMarkets, Action onSportsAndEsports, Action<string> otherwise)
    {
        if (this == AllMarkets) onAllMarkets();
        else if (this == SportsAndEsports) onSportsAndEsports();
        else otherwise(Value);
    }
}
