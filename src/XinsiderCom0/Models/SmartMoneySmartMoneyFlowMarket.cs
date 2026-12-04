using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Deprecated alias of sharp_money; byte-identical. Sunset 2027-02-01 (#29352): removed from V1 on that date; read sharp_money.
/// </summary>
public record SmartMoneySmartMoneyFlowMarket
{
    [JsonPropertyName("net_flow_usd")]
    public required double NetFlowUsd { get; init; }

    [JsonPropertyName("direction")]
    public required Direction Direction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Polymarket CLOB token id (ERC1155 asset id, decimal string) for the net-flow direction outcome; null when unavailable (e.g. unsynced markets).
    /// </summary>
    [JsonPropertyName("token_id")]
    public required string? TokenId { get; init; }

    /// <summary>
    /// Canonical key since #16304 (Polymarket's noun is large trade); whale_trade_count is its deprecated spelling, emitted beside it with the same value until its sunset on 2027-02-01 (#29352).
    /// </summary>
    [JsonPropertyName("large_trade_count")]
    public required int LargeTradeCount { get; init; }

    /// <summary>
    /// Deprecated spelling of large_trade_count, emitted beside it with the same value. Sunset 2027-02-01 (#29352): removed from V1 on that date; read large_trade_count.
    /// </summary>
    [JsonPropertyName("whale_trade_count")]
    public required int WhaleTradeCount { get; init; }

    [JsonPropertyName("buy_volume_usd")]
    public required double BuyVolumeUsd { get; init; }

    [JsonPropertyName("sell_volume_usd")]
    public required double SellVolumeUsd { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
