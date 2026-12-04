using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record LargePosition
{
    /// <summary>
    /// Composite prefixed ID <c>pos_&lt;wallet&gt;:&lt;condition_id&gt;:&lt;outcome_index&gt;</c>.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    public required IReadOnlyList<Holding> Holdings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    public required Trader0XinsiderComLargePositionsApi Trader
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("market")]
    public required Market0XinsiderComLargePositionsApi Market
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LargePosition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Platform.ValueEquals(other.Platform)
            && TotalSizeUsd.ValueEquals(other.TotalSizeUsd)
            && PositionUnrealizedPnl.ValueEquals(other.PositionUnrealizedPnl)
            && CombinedValueUsd.ValueEquals(other.CombinedValueUsd)
            && CombinedUnrealizedPnl.ValueEquals(other.CombinedUnrealizedPnl)
            && IsTwoSided.ValueEquals(other.IsTwoSided)
            && Holdings.ValueEquals(other.Holdings)
            && ShareCount.ValueEquals(other.ShareCount)
            && AvgEntryPrice.ValueEquals(other.AvgEntryPrice)
            && CurrentPrice.ValueEquals(other.CurrentPrice)
            && OutcomeLabel.ValueEquals(other.OutcomeLabel)
            && TokenId.ValueEquals(other.TokenId)
            && EventLegCount.ValueEquals(other.EventLegCount)
            && EventTotalValueUsd.ValueEquals(other.EventTotalValueUsd)
            && FirstSeenAt.ValueEquals(other.FirstSeenAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && Trader.ValueEquals(other.Trader)
            && Market.ValueEquals(other.Market)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Platform);
        hash.AddValue(TotalSizeUsd);
        hash.AddValue(PositionUnrealizedPnl);
        hash.AddValue(CombinedValueUsd);
        hash.AddValue(CombinedUnrealizedPnl);
        hash.AddValue(IsTwoSided);
        hash.AddValue(Holdings);
        hash.AddValue(ShareCount);
        hash.AddValue(AvgEntryPrice);
        hash.AddValue(CurrentPrice);
        hash.AddValue(OutcomeLabel);
        hash.AddValue(TokenId);
        hash.AddValue(EventLegCount);
        hash.AddValue(EventTotalValueUsd);
        hash.AddValue(FirstSeenAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(Trader);
        hash.AddValue(Market);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
