using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CategorySkillScope>))]
public sealed record CategorySkillScope : OpenStringEnum<CategorySkillScope>
{
    private CategorySkillScope(string value) : base(value)
    {
    }

    public static readonly CategorySkillScope ObservedGoldskyPrimaryTakerFill = new(
        "observed_goldsky_primary_taker_fill");

    public TResult Match<TResult>(Func<TResult> onObservedGoldskyPrimaryTakerFill, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ObservedGoldskyPrimaryTakerFill => onObservedGoldskyPrimaryTakerFill(),
            _ => otherwise(Value)
        };

    public void Match(Action onObservedGoldskyPrimaryTakerFill, Action<string> otherwise)
    {
        if (this == ObservedGoldskyPrimaryTakerFill) onObservedGoldskyPrimaryTakerFill();
        else otherwise(Value);
    }
}
