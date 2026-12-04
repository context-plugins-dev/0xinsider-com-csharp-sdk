using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Models;

/// <summary>
/// What the event announces. Every field is present on every event; a field added later is additive, so a client tolerates keys it does not know.
/// </summary>
public record Payload
{
    /// <summary>
    /// Whale trades this event announces. One event is minted per stored whale trade, so this is 1.
    /// </summary>
    [JsonPropertyName("count")]
    [Minimum(1)]
    public required int Count { get; init; }

    /// <summary>
    /// The raw whale_alerts.id of the trade, the same number as sequence. GET /api/v1/whale-trades/{id} accepts it and returns the trade with its wallet, grade, size, price and market.
    /// </summary>
    [JsonPropertyName("whale_alert_id")]
    [Minimum(1)]
    public required int WhaleAlertId { get; init; }

    /// <summary>
    /// The Polymarket condition id of the market the trade was in.
    /// </summary>
    [JsonPropertyName("condition_id")]
    public required string ConditionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// 0xinsider's numeric id for the wallet's trader row. It is not the trd_ id, which is derived from the address; read the address and grade from the whale trade.
    /// </summary>
    [JsonPropertyName("trader_id")]
    public required int TraderId { get; init; }

    /// <summary>
    /// Provider discriminator. Polymarket only.
    /// </summary>
    [JsonPropertyName("platform")]
    public string Platform { get; } = "polymarket";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
