using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CategorySkillSourceCoverage>))]
public sealed record CategorySkillSourceCoverage : OpenStringEnum<CategorySkillSourceCoverage>
{
    private CategorySkillSourceCoverage(string value) : base(value)
    {
    }

    public static readonly CategorySkillSourceCoverage PartialWhaleThresholdFills = new(
        "partial_whale_threshold_fills");

    public static readonly CategorySkillSourceCoverage GradedWalletFills = new("graded_wallet_fills");

    public TResult Match<TResult>(Func<TResult> onPartialWhaleThresholdFills,
        Func<TResult> onGradedWalletFills,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PartialWhaleThresholdFills => onPartialWhaleThresholdFills(),
            _ when this == GradedWalletFills => onGradedWalletFills(),
            _ => otherwise(Value)
        };

    public void Match(Action onPartialWhaleThresholdFills, Action onGradedWalletFills, Action<string> otherwise)
    {
        if (this == PartialWhaleThresholdFills) onPartialWhaleThresholdFills();
        else if (this == GradedWalletFills) onGradedWalletFills();
        else otherwise(Value);
    }
}
