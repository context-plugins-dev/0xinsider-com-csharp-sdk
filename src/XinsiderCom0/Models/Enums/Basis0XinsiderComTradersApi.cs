using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// The rule behind realized_pnl, the same basis as pnl.in_scope.basis on GET /api/v1/trader/{address}.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Basis0XinsiderComTradersApi>))]
public sealed record Basis0XinsiderComTradersApi : OpenStringEnum<Basis0XinsiderComTradersApi>
{
    private Basis0XinsiderComTradersApi(string value) : base(value)
    {
    }

    public static readonly Basis0XinsiderComTradersApi PolymarketSportsEsportsV1 = new("polymarket_sports_esports_v1");

    public static readonly Basis0XinsiderComTradersApi SportsEsportsSplitV1 = new("sports_esports_split_v1");

    public TResult Match<TResult>(Func<TResult> onPolymarketSportsEsportsV1,
        Func<TResult> onSportsEsportsSplitV1,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PolymarketSportsEsportsV1 => onPolymarketSportsEsportsV1(),
            _ when this == SportsEsportsSplitV1 => onSportsEsportsSplitV1(),
            _ => otherwise(Value)
        };

    public void Match(Action onPolymarketSportsEsportsV1, Action onSportsEsportsSplitV1, Action<string> otherwise)
    {
        if (this == PolymarketSportsEsportsV1) onPolymarketSportsEsportsV1();
        else if (this == SportsEsportsSplitV1) onSportsEsportsSplitV1();
        else otherwise(Value);
    }
}
