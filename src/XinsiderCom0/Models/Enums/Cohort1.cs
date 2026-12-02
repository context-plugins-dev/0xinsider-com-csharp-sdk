using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Cohort1>))]
public sealed record Cohort1 : OpenStringEnum<Cohort1>
{
    private Cohort1(string value) : base(value)
    {
    }

    public static readonly Cohort1 WiderHolder = new("wider_holder");

    public static readonly Cohort1 InPlay = new("in_play");

    public static readonly Cohort1 EmergingPile = new("emerging_pile");

    public TResult Match<TResult>(Func<TResult> onWiderHolder,
        Func<TResult> onInPlay,
        Func<TResult> onEmergingPile,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == WiderHolder => onWiderHolder(),
            _ when this == InPlay => onInPlay(),
            _ when this == EmergingPile => onEmergingPile(),
            _ => otherwise(Value)
        };

    public void Match(Action onWiderHolder, Action onInPlay, Action onEmergingPile, Action<string> otherwise)
    {
        if (this == WiderHolder) onWiderHolder();
        else if (this == InPlay) onInPlay();
        else if (this == EmergingPile) onEmergingPile();
        else otherwise(Value);
    }
}
