using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record LargePosition
{
    /// <summary>
    /// Composite prefixed ID <c>pos_&lt;wallet&gt;:&lt;condition_id&gt;:&lt;outcome_index&gt;</c>.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// Provider discriminator. Always polymarket.
    /// </summary>
    [JsonPropertyName("platform")]
    public string Platform { get; } = "polymarket";

    /// <summary>
    /// Provider currentValue in USD for the outcome named by outcome_label / token_id, and for that outcome only. An absent key means the provider supplied no value for this leg, not a zero position. combined_value_usd carries the wallet's whole-market total.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_size_usd")]
    public double? TotalSizeUsd { get; init; }

    /// <summary>
    /// Provider unrealized mark-to-market P&amp;L (Polymarket cashPnl) for that same one outcome. An absent key means unavailable, not break-even.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("position_unrealized_pnl")]
    public double? PositionUnrealizedPnl { get; init; }

    /// <summary>
    /// The wallet's currentValue across every outcome it holds in this market. Equals total_size_usd unless is_two_sided is true, and is the value the feed ranked this row by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("combined_value_usd")]
    public double? CombinedValueUsd { get; init; }

    /// <summary>
    /// The wallet's unrealized P&amp;L across every outcome it holds in this market. Equals position_unrealized_pnl unless is_two_sided is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("combined_unrealized_pnl")]
    public double? CombinedUnrealizedPnl { get; init; }

    /// <summary>
    /// Whether the wallet holds shares on both outcomes of this market.
    /// </summary>
    [JsonPropertyName("is_two_sided")]
    public required bool IsTwoSided { get; init; }

    /// <summary>
    /// Every outcome the wallet holds, primary first. holdings[0] restates the top-level per-outcome fields; a further entry is a leg those fields do not describe. No amount here is a share-proportional slice of a both-sides total.
    /// </summary>
    [JsonPropertyName("holdings")]
    public required IReadOnlyList<Holding> Holdings { get; init; }

    /// <summary>
    /// Live share count for this position.
    /// </summary>
    [JsonPropertyName("share_count")]
    public required double ShareCount { get; init; }

    /// <summary>
    /// Volume-weighted entry price.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("avg_entry_price")]
    public double? AvgEntryPrice { get; init; }

    /// <summary>
    /// Latest provider mark price for the position's token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("current_price")]
    public double? CurrentPrice { get; init; }

    /// <summary>
    /// Backend-resolved outcome label (provider outcome, else Yes/No from the binary index).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcome_label")]
    public string? OutcomeLabel { get; init; }

    /// <summary>
    /// The Polymarket CLOB token id (ERC1155 asset id, decimal string) for this outcome; null when unavailable (e.g. unsynced markets).
    /// </summary>
    [JsonPropertyName("token_id")]
    public required string? TokenId { get; init; }

    /// <summary>
    /// Legs collapsed into this representative row for one (wallet, event, outcome side) group. 1 means standalone.
    /// </summary>
    [JsonPropertyName("event_leg_count")]
    public required int EventLegCount { get; init; }

    /// <summary>
    /// Sum of the collapsed sibling legs' own holding values for this (wallet, event) group; equals total_size_usd when event_leg_count = 1, and omitted when any member's value is unknown.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("event_total_value_usd")]
    public double? EventTotalValueUsd { get; init; }

    [JsonPropertyName("first_seen_at")]
    public required DateTimeOffset FirstSeenAt { get; init; }

    [JsonPropertyName("last_updated_at")]
    public required DateTimeOffset LastUpdatedAt { get; init; }

    [JsonPropertyName("trader")]
    public required Trader0XinsiderComLargePositionsApi Trader { get; init; }

    [JsonPropertyName("market")]
    public required Market0XinsiderComLargePositionsApi Market { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
