using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ScoreComponents
{
    [JsonPropertyName("volume_signal")]
    public required double? VolumeSignal { get; init; }

    /// <summary>
    /// Canonical key since #16304; whale_signal is its deprecated spelling, emitted beside it with the same value until its sunset on 2027-02-01 (#29352).
    /// </summary>
    [JsonPropertyName("large_trade_signal")]
    public required double? LargeTradeSignal { get; init; }

    /// <summary>
    /// Deprecated spelling of large_trade_signal, emitted beside it with the same value. Sunset 2027-02-01 (#29352): removed from V1 on that date; read large_trade_signal.
    /// </summary>
    [JsonPropertyName("whale_signal")]
    public required double? WhaleSignal { get; init; }

    [JsonPropertyName("liquidity_signal")]
    public required double? LiquiditySignal { get; init; }

    [JsonPropertyName("recency_signal")]
    public required double? RecencySignal { get; init; }

    /// <summary>
    /// Canonical key since #16308; smart_money_signal is its deprecated spelling, emitted beside it with the same value until its sunset on 2027-02-01 (#29352).
    /// </summary>
    [JsonPropertyName("sharp_money_signal")]
    public required double? SharpMoneySignal { get; init; }

    /// <summary>
    /// Deprecated spelling of sharp_money_signal; emitted beside it with the same value. Sunset 2027-02-01 (#29352): removed from V1 on that date; read sharp_money_signal.
    /// </summary>
    [JsonPropertyName("smart_money_signal")]
    public required double? SmartMoneySignal { get; init; }

    [JsonPropertyName("price_move_signal")]
    public required double? PriceMoveSignal { get; init; }

    [JsonPropertyName("missing_price_penalty")]
    public required double MissingPricePenalty { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
