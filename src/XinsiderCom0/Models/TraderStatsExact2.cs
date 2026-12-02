using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Additive lossless counterpart to <c>total_volume</c>, present exactly when it is.
/// </summary>
public record TraderStatsExact2
{
    /// <summary>
    /// stats.total_volume as an exact decimal: the sports and esports USD volume, the sum of every stored trade day's <c>trader_trade_daily_rollups.in_scope_volume_total</c> (#29830). Polymarket's full-history wallet-wide user volume before 2026-10-27.
    /// </summary>
    [JsonPropertyName("total_volume")]
    public required ExactDecimal10XinsiderComTradersApi TotalVolume { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
