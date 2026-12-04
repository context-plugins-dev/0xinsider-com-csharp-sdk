using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ReasonGameMarketPriceInvalid>))]
public sealed class ReasonGameMarketPriceInvalid : OpenStringEnum<ReasonGameMarketPriceInvalid>
{
    private ReasonGameMarketPriceInvalid(string value) : base(value)
    {
    }

    public static readonly ReasonGameMarketPriceInvalid TeamCardinality = new("team_cardinality");

    public static readonly ReasonGameMarketPriceInvalid OutcomeCardinality = new("outcome_cardinality");

    public static readonly ReasonGameMarketPriceInvalid PriceCardinality = new("price_cardinality");

    public static readonly ReasonGameMarketPriceInvalid NonFinitePrice = new("non_finite_price");

    public static readonly ReasonGameMarketPriceInvalid OutOfRangePrice = new("out_of_range_price");

    public static readonly ReasonGameMarketPriceInvalid NonComplementaryPrices = new("non_complementary_prices");

    public static readonly ReasonGameMarketPriceInvalid AmbiguousIdentity = new("ambiguous_identity");

    public static readonly ReasonGameMarketPriceInvalid FinalIdentityMismatch = new("final_identity_mismatch");

    public TResult Match<TResult>(Func<TResult> onTeamCardinality,
        Func<TResult> onOutcomeCardinality,
        Func<TResult> onPriceCardinality,
        Func<TResult> onNonFinitePrice,
        Func<TResult> onOutOfRangePrice,
        Func<TResult> onNonComplementaryPrices,
        Func<TResult> onAmbiguousIdentity,
        Func<TResult> onFinalIdentityMismatch,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TeamCardinality => onTeamCardinality(),
            _ when this == OutcomeCardinality => onOutcomeCardinality(),
            _ when this == PriceCardinality => onPriceCardinality(),
            _ when this == NonFinitePrice => onNonFinitePrice(),
            _ when this == OutOfRangePrice => onOutOfRangePrice(),
            _ when this == NonComplementaryPrices => onNonComplementaryPrices(),
            _ when this == AmbiguousIdentity => onAmbiguousIdentity(),
            _ when this == FinalIdentityMismatch => onFinalIdentityMismatch(),
            _ => otherwise(Value)
        };

    public void Match(Action onTeamCardinality,
        Action onOutcomeCardinality,
        Action onPriceCardinality,
        Action onNonFinitePrice,
        Action onOutOfRangePrice,
        Action onNonComplementaryPrices,
        Action onAmbiguousIdentity,
        Action onFinalIdentityMismatch,
        Action<string> otherwise)
    {
        if (this == TeamCardinality) onTeamCardinality();
        else if (this == OutcomeCardinality) onOutcomeCardinality();
        else if (this == PriceCardinality) onPriceCardinality();
        else if (this == NonFinitePrice) onNonFinitePrice();
        else if (this == OutOfRangePrice) onOutOfRangePrice();
        else if (this == NonComplementaryPrices) onNonComplementaryPrices();
        else if (this == AmbiguousIdentity) onAmbiguousIdentity();
        else if (this == FinalIdentityMismatch) onFinalIdentityMismatch();
        else otherwise(Value);
    }
}
