using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// All present fields narrow large_trade_inserted_v2 delivery. Grade is observed at publication; ungraded trades do not match min_grade. An empty object matches every large trade.
/// </summary>
public record LargeTradeSubscriptionFilters
{
    /// <summary>
    /// Raw provider condition ID or mkt_-prefixed market ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("condition_id")]
    public string? ConditionId { get; init; }

    /// <summary>
    /// Polymarket wallet address; matching is case-insensitive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("wallet")]
    [RegularExpression("^0x[a-fA-F0-9]{40}$")]
    public string? Wallet { get; init; }

    /// <summary>
    /// S is best; ungraded trades do not match.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("min_grade")]
    public MinGrade0XinsiderComWebhooksApi? MinGrade { get; init; }

    /// <summary>
    /// Positive USD notional as an exact decimal string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("min_size_usd")]
    [RegularExpression("^[0-9]+(\\.[0-9]{1,6})?$")]
    public string? MinSizeUsd { get; init; }
}
