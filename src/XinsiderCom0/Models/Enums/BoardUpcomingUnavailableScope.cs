using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BoardUpcomingUnavailableScope>))]
public sealed record BoardUpcomingUnavailableScope : OpenStringEnum<BoardUpcomingUnavailableScope>
{
    private BoardUpcomingUnavailableScope(string value) : base(value)
    {
    }

    public static readonly BoardUpcomingUnavailableScope Category = new("category");

    public static readonly BoardUpcomingUnavailableScope Nfl = new("nfl");

    public static readonly BoardUpcomingUnavailableScope Cfb = new("cfb");

    public static readonly BoardUpcomingUnavailableScope Nba = new("nba");

    public static readonly BoardUpcomingUnavailableScope Wnba = new("wnba");

    public static readonly BoardUpcomingUnavailableScope EuroleagueBasketball = new("euroleague-basketball");

    public static readonly BoardUpcomingUnavailableScope Nhl = new("nhl");

    public static readonly BoardUpcomingUnavailableScope Mls = new("mls");

    public static readonly BoardUpcomingUnavailableScope Valorant = new("valorant");

    public static readonly BoardUpcomingUnavailableScope LeagueOfLegends = new("league-of-legends");

    public static readonly BoardUpcomingUnavailableScope CounterStrike2 = new("counter-strike-2");

    public static readonly BoardUpcomingUnavailableScope Dota2 = new("dota-2");

    public static readonly BoardUpcomingUnavailableScope Registry = new("registry");

    public static readonly BoardUpcomingUnavailableScope Union = new("union");

    public static readonly BoardUpcomingUnavailableScope Wave = new("wave");

    public TResult Match<TResult>(Func<TResult> onCategory,
        Func<TResult> onNfl,
        Func<TResult> onCfb,
        Func<TResult> onNba,
        Func<TResult> onWnba,
        Func<TResult> onEuroleagueBasketball,
        Func<TResult> onNhl,
        Func<TResult> onMls,
        Func<TResult> onValorant,
        Func<TResult> onLeagueOfLegends,
        Func<TResult> onCounterStrike2,
        Func<TResult> onDota2,
        Func<TResult> onRegistry,
        Func<TResult> onUnion,
        Func<TResult> onWave,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Category => onCategory(),
            _ when this == Nfl => onNfl(),
            _ when this == Cfb => onCfb(),
            _ when this == Nba => onNba(),
            _ when this == Wnba => onWnba(),
            _ when this == EuroleagueBasketball => onEuroleagueBasketball(),
            _ when this == Nhl => onNhl(),
            _ when this == Mls => onMls(),
            _ when this == Valorant => onValorant(),
            _ when this == LeagueOfLegends => onLeagueOfLegends(),
            _ when this == CounterStrike2 => onCounterStrike2(),
            _ when this == Dota2 => onDota2(),
            _ when this == Registry => onRegistry(),
            _ when this == Union => onUnion(),
            _ when this == Wave => onWave(),
            _ => otherwise(Value)
        };

    public void Match(Action onCategory,
        Action onNfl,
        Action onCfb,
        Action onNba,
        Action onWnba,
        Action onEuroleagueBasketball,
        Action onNhl,
        Action onMls,
        Action onValorant,
        Action onLeagueOfLegends,
        Action onCounterStrike2,
        Action onDota2,
        Action onRegistry,
        Action onUnion,
        Action onWave,
        Action<string> otherwise)
    {
        if (this == Category) onCategory();
        else if (this == Nfl) onNfl();
        else if (this == Cfb) onCfb();
        else if (this == Nba) onNba();
        else if (this == Wnba) onWnba();
        else if (this == EuroleagueBasketball) onEuroleagueBasketball();
        else if (this == Nhl) onNhl();
        else if (this == Mls) onMls();
        else if (this == Valorant) onValorant();
        else if (this == LeagueOfLegends) onLeagueOfLegends();
        else if (this == CounterStrike2) onCounterStrike2();
        else if (this == Dota2) onDota2();
        else if (this == Registry) onRegistry();
        else if (this == Union) onUnion();
        else if (this == Wave) onWave();
        else otherwise(Value);
    }
}
