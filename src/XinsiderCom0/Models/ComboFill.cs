using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record ComboFill
{
    /// <summary>
    /// Stable fill identity.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("block_number")]
    public required long BlockNumber { get; init; }

    [JsonPropertyName("log_index")]
    public required long LogIndex { get; init; }

    [JsonPropertyName("block_timestamp")]
    public required DateTimeOffset BlockTimestamp { get; init; }

    [JsonPropertyName("tx_hash")]
    public required string TxHash { get; init; }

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
    public required ActionEnum Action { get; init; }

    /// <summary>
    /// Combo identifier: 0x followed by 62 lowercase hex characters. This differs from a binary market condition ID.
    /// </summary>
    [JsonPropertyName("condition_id")]
    [RegularExpression("^0x[0-9a-f]{62}$")]
    public required string ConditionId { get; init; }

    /// <summary>
    /// 0 is YES, 1 is NO.
    /// </summary>
    [JsonPropertyName("outcome_index")]
    public required long OutcomeIndex { get; init; }

    /// <summary>
    /// Exact decimal string from the stored chain or SQL value; preserve precision until display.
    /// </summary>
    [JsonPropertyName("shares")]
    public required string Shares { get; init; }

    /// <summary>
    /// Exact decimal string from the stored chain or SQL value; preserve precision until display.
    /// </summary>
    [JsonPropertyName("collateral_usdc")]
    public required string CollateralUsdc { get; init; }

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
    public required string FeeUsdc { get; init; }

    [JsonPropertyName("leg_count")]
    public required long? LegCount { get; init; }

    /// <summary>
    /// Result of the YES conjunction, independent of the wallet side or its P&amp;L.
    /// </summary>
    [JsonPropertyName("status")]
    public required Status Status { get; init; }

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
    public required IReadOnlyList<ComboLeg> Legs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
