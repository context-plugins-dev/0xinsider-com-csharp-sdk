using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Reason0XinsiderComGamesApi>))]
public sealed record Reason0XinsiderComGamesApi : OpenStringEnum<Reason0XinsiderComGamesApi>
{
    private Reason0XinsiderComGamesApi(string value) : base(value)
    {
    }

    public static readonly Reason0XinsiderComGamesApi OutcomePricesMissing = new("outcome_prices_missing");

    public static readonly Reason0XinsiderComGamesApi OutcomePriceLegMissing = new("outcome_price_leg_missing");

    public static readonly Reason0XinsiderComGamesApi ZeroPriceSentinel = new("zero_price_sentinel");

    public static readonly Reason0XinsiderComGamesApi DisplayPricePairUnavailable = new(
        "display_price_pair_unavailable");

    public static readonly Reason0XinsiderComGamesApi OutcomeIdentityUnavailable = new("outcome_identity_unavailable");

    public static readonly Reason0XinsiderComGamesApi FinalScoreUnavailable = new("final_score_unavailable");

    public TResult Match<TResult>(Func<TResult> onOutcomePricesMissing,
        Func<TResult> onOutcomePriceLegMissing,
        Func<TResult> onZeroPriceSentinel,
        Func<TResult> onDisplayPricePairUnavailable,
        Func<TResult> onOutcomeIdentityUnavailable,
        Func<TResult> onFinalScoreUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OutcomePricesMissing => onOutcomePricesMissing(),
            _ when this == OutcomePriceLegMissing => onOutcomePriceLegMissing(),
            _ when this == ZeroPriceSentinel => onZeroPriceSentinel(),
            _ when this == DisplayPricePairUnavailable => onDisplayPricePairUnavailable(),
            _ when this == OutcomeIdentityUnavailable => onOutcomeIdentityUnavailable(),
            _ when this == FinalScoreUnavailable => onFinalScoreUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onOutcomePricesMissing,
        Action onOutcomePriceLegMissing,
        Action onZeroPriceSentinel,
        Action onDisplayPricePairUnavailable,
        Action onOutcomeIdentityUnavailable,
        Action onFinalScoreUnavailable,
        Action<string> otherwise)
    {
        if (this == OutcomePricesMissing) onOutcomePricesMissing();
        else if (this == OutcomePriceLegMissing) onOutcomePriceLegMissing();
        else if (this == ZeroPriceSentinel) onZeroPriceSentinel();
        else if (this == DisplayPricePairUnavailable) onDisplayPricePairUnavailable();
        else if (this == OutcomeIdentityUnavailable) onOutcomeIdentityUnavailable();
        else if (this == FinalScoreUnavailable) onFinalScoreUnavailable();
        else otherwise(Value);
    }
}
