using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CategoryEdgeHunterRow>))]
public sealed class CategoryEdgeHunterRow : OpenStringEnum<CategoryEdgeHunterRow>
{
    private CategoryEdgeHunterRow(string value) : base(value)
    {
    }

    public static readonly CategoryEdgeHunterRow Basketball = new("Basketball");

    public static readonly CategoryEdgeHunterRow Football = new("Football");

    public static readonly CategoryEdgeHunterRow Baseball = new("Baseball");

    public static readonly CategoryEdgeHunterRow Hockey = new("Hockey");

    public static readonly CategoryEdgeHunterRow Mma = new("MMA");

    public static readonly CategoryEdgeHunterRow Boxing = new("Boxing");

    public static readonly CategoryEdgeHunterRow Soccer = new("Soccer");

    public static readonly CategoryEdgeHunterRow Cricket = new("Cricket");

    public static readonly CategoryEdgeHunterRow Golf = new("Golf");

    public static readonly CategoryEdgeHunterRow Tennis = new("Tennis");

    public static readonly CategoryEdgeHunterRow Esports = new("Esports");

    public static readonly CategoryEdgeHunterRow Racing = new("Racing");

    public static readonly CategoryEdgeHunterRow TableTennis = new("Table Tennis");

    public static readonly CategoryEdgeHunterRow Pickleball = new("Pickleball");

    public TResult Match<TResult>(Func<TResult> onBasketball,
        Func<TResult> onFootball,
        Func<TResult> onBaseball,
        Func<TResult> onHockey,
        Func<TResult> onMma,
        Func<TResult> onBoxing,
        Func<TResult> onSoccer,
        Func<TResult> onCricket,
        Func<TResult> onGolf,
        Func<TResult> onTennis,
        Func<TResult> onEsports,
        Func<TResult> onRacing,
        Func<TResult> onTableTennis,
        Func<TResult> onPickleball,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Basketball => onBasketball(),
            _ when this == Football => onFootball(),
            _ when this == Baseball => onBaseball(),
            _ when this == Hockey => onHockey(),
            _ when this == Mma => onMma(),
            _ when this == Boxing => onBoxing(),
            _ when this == Soccer => onSoccer(),
            _ when this == Cricket => onCricket(),
            _ when this == Golf => onGolf(),
            _ when this == Tennis => onTennis(),
            _ when this == Esports => onEsports(),
            _ when this == Racing => onRacing(),
            _ when this == TableTennis => onTableTennis(),
            _ when this == Pickleball => onPickleball(),
            _ => otherwise(Value)
        };

    public void Match(Action onBasketball,
        Action onFootball,
        Action onBaseball,
        Action onHockey,
        Action onMma,
        Action onBoxing,
        Action onSoccer,
        Action onCricket,
        Action onGolf,
        Action onTennis,
        Action onEsports,
        Action onRacing,
        Action onTableTennis,
        Action onPickleball,
        Action<string> otherwise)
    {
        if (this == Basketball) onBasketball();
        else if (this == Football) onFootball();
        else if (this == Baseball) onBaseball();
        else if (this == Hockey) onHockey();
        else if (this == Mma) onMma();
        else if (this == Boxing) onBoxing();
        else if (this == Soccer) onSoccer();
        else if (this == Cricket) onCricket();
        else if (this == Golf) onGolf();
        else if (this == Tennis) onTennis();
        else if (this == Esports) onEsports();
        else if (this == Racing) onRacing();
        else if (this == TableTennis) onTableTennis();
        else if (this == Pickleball) onPickleball();
        else otherwise(Value);
    }
}
