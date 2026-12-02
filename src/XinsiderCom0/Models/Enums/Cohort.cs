using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Source cohort or additive projection view. emerging_pile is projected from wider_holder after source computation, overlaps its funnel denominator, and uses the source row's directional evidence.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Cohort>))]
public sealed record Cohort : OpenStringEnum<Cohort>
{
    private Cohort(string value) : base(value)
    {
    }

    public static readonly Cohort WiderHolder = new("wider_holder");

    public static readonly Cohort InPlay = new("in_play");

    public static readonly Cohort EmergingPile = new("emerging_pile");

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
