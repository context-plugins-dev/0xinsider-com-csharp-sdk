using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CohortGetEdgeHunter>))]
public sealed class CohortGetEdgeHunter : OpenStringEnum<CohortGetEdgeHunter>
{
    private CohortGetEdgeHunter(string value) : base(value)
    {
    }

    public static readonly CohortGetEdgeHunter WiderHolder = new("wider_holder");

    public static readonly CohortGetEdgeHunter InPlay = new("in_play");

    public static readonly CohortGetEdgeHunter EmergingPile = new("emerging_pile");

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
