using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record ComboFill
{
    /// <summary>
    /// Stable fill identity.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("block_number")]
    public required long BlockNumber { get; init; }

    [JsonPropertyName("log_index")]
    public required long LogIndex { get; init; }

    [JsonPropertyName("block_timestamp")]
    public required DateTimeOffset BlockTimestamp { get; init; }

    [JsonPropertyName("tx_hash")]
    public required string TxHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Taker wallet address.
    /// </summary>
    [JsonPropertyName("trader")]
    public required string? Trader { get; init; }

    [JsonPropertyName("trader_name")]
    public required string? TraderName { get; init; }

    [JsonPropertyName("trader_grade")]
    public required TraderGrade? TraderGrade { get; init; }

    /// <summary>
    /// Recorded wallet-wide trade time.
    /// </summary>
    [JsonPropertyName("last_traded_at")]
    public required DateTimeOffset? LastTradedAt { get; init; }

    [JsonPropertyName("action")]
    public required ActionEnum Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Combo identifier: 0x followed by 62 lowercase hex characters. This differs from a binary market condition ID.
    /// </summary>
    [JsonPropertyName("condition_id")]
    [RegularExpression("^0x[0-9a-f]{62}$")]
    public required string ConditionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// 0 is YES, 1 is NO.
    /// </summary>
    [JsonPropertyName("outcome_index")]
    public required long OutcomeIndex { get; init; }

    /// <summary>
    /// Exact decimal string from the stored chain or SQL value; preserve precision until display.
    /// </summary>
    [JsonPropertyName("shares")]
    public required string Shares
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exact decimal string from the stored chain or SQL value; preserve precision until display.
    /// </summary>
    [JsonPropertyName("collateral_usdc")]
    public required string CollateralUsdc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Execution price for the traded outcome; null for a zero-share event.
    /// </summary>
    [JsonPropertyName("price")]
    public required string? Price { get; init; }

    /// <summary>
    /// Execution price normalized to YES.
    /// </summary>
    [JsonPropertyName("price_yes")]
    public required string? PriceYes { get; init; }

    /// <summary>
    /// Exact decimal string from the stored chain or SQL value; preserve precision until display.
    /// </summary>
    [JsonPropertyName("fee_usdc")]
    public required string FeeUsdc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("leg_count")]
    public required long? LegCount { get; init; }

    /// <summary>
    /// Result of the YES conjunction, independent of the wallet side or its P&amp;L.
    /// </summary>
    [JsonPropertyName("status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status_reason")]
    public required string? StatusReason { get; init; }

    [JsonPropertyName("won_legs")]
    public required long WonLegs { get; init; }

    /// <summary>
    /// Shares per dollar at execution; not a forecast or guaranteed return.
    /// </summary>
    [JsonPropertyName("payout_multiplier")]
    public required string? PayoutMultiplier { get; init; }

    [JsonPropertyName("legs")]
    public required IReadOnlyList<ComboLeg> Legs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ComboFill? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && BlockNumber.ValueEquals(other.BlockNumber)
            && LogIndex.ValueEquals(other.LogIndex)
            && BlockTimestamp.ValueEquals(other.BlockTimestamp)
            && TxHash.ValueEquals(other.TxHash)
            && Trader.ValueEquals(other.Trader)
            && TraderName.ValueEquals(other.TraderName)
            && TraderGrade.ValueEquals(other.TraderGrade)
            && LastTradedAt.ValueEquals(other.LastTradedAt)
            && Action.ValueEquals(other.Action)
            && ConditionId.ValueEquals(other.ConditionId)
            && OutcomeIndex.ValueEquals(other.OutcomeIndex)
            && Shares.ValueEquals(other.Shares)
            && CollateralUsdc.ValueEquals(other.CollateralUsdc)
            && Price.ValueEquals(other.Price)
            && PriceYes.ValueEquals(other.PriceYes)
            && FeeUsdc.ValueEquals(other.FeeUsdc)
            && LegCount.ValueEquals(other.LegCount)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && WonLegs.ValueEquals(other.WonLegs)
            && PayoutMultiplier.ValueEquals(other.PayoutMultiplier)
            && Legs.ValueEquals(other.Legs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(BlockNumber);
        hash.AddValue(LogIndex);
        hash.AddValue(BlockTimestamp);
        hash.AddValue(TxHash);
        hash.AddValue(Trader);
        hash.AddValue(TraderName);
        hash.AddValue(TraderGrade);
        hash.AddValue(LastTradedAt);
        hash.AddValue(Action);
        hash.AddValue(ConditionId);
        hash.AddValue(OutcomeIndex);
        hash.AddValue(Shares);
        hash.AddValue(CollateralUsdc);
        hash.AddValue(Price);
        hash.AddValue(PriceYes);
        hash.AddValue(FeeUsdc);
        hash.AddValue(LegCount);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(WonLegs);
        hash.AddValue(PayoutMultiplier);
        hash.AddValue(Legs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
