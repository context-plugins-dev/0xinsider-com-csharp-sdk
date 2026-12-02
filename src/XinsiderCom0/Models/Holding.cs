using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record Holding
{
    /// <summary>
    /// 0 = Yes, 1 = No.
    /// </summary>
    [JsonPropertyName("outcome_index")]
    public required int OutcomeIndex { get; init; }

    /// <summary>
    /// The market's label for this outcome.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcome_label")]
    public string? OutcomeLabel { get; init; }

    /// <summary>
    /// Polymarket CLOB token id for this outcome; null for an unsynced market.
    /// </summary>
    [JsonPropertyName("token_id")]
    public required string? TokenId { get; init; }

    /// <summary>
    /// Shares held on this outcome.
    /// </summary>
    [JsonPropertyName("share_count")]
    public required double ShareCount { get; init; }

    /// <summary>
    /// Provider average entry price for this outcome.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("avg_entry_price")]
    public double? AvgEntryPrice { get; init; }

    /// <summary>
    /// Provider mark price for this outcome.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("current_price")]
    public double? CurrentPrice { get; init; }

    /// <summary>
    /// Provider currentValue for this outcome. An absent key means unavailable, not zero.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value_usd")]
    public double? ValueUsd { get; init; }

    /// <summary>
    /// Provider unrealized P&amp;L for this outcome. An absent key means unavailable, not break-even.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unrealized_pnl")]
    public double? UnrealizedPnl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
