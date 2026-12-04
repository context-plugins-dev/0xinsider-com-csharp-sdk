using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record Liquidity
{
    [JsonPropertyName("source")]
    public required string Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Polymarket's traded-volume figure for the market, as last stored: cumulative taker volume in shares, each counted at its $1 settlement value, not the cash that changed hands (100 shares bought at $0.40 add 100, not 40). It can lag Polymarket's current figure. The name ends in _usd because Polymarket prints this figure with a dollar sign; it is a share count. Null when unavailable.
    /// </summary>
    [JsonPropertyName("volume_usd")]
    public required double? VolumeUsd { get; init; }

    [JsonPropertyName("liquidity_usd")]
    public required double? LiquidityUsd { get; init; }

    /// <summary>
    /// Polymarket's taker volume over the 24 hours before volume_24h_as_of, in shares, each counted at its $1 settlement value, not the cash that changed hands (100 shares bought at $0.40 add 100, not 40). The name ends in _usd because Polymarket prints volume with a dollar sign; it is a share count. Null when Polymarket does not report one: it omits the figure on closed markets and on open markets with no trades in the last 24 hours.
    /// </summary>
    [JsonPropertyName("volume_24h_usd")]
    public required double? Volume24HUsd { get; init; }

    /// <summary>
    /// When 0xinsider read volume_24h_usd from Polymarket; the figure covers the 24 hours before this time. Null exactly when volume_24h_usd is null.
    /// </summary>
    [JsonPropertyName("volume_24h_as_of")]
    public required DateTimeOffset? Volume24HAsOf { get; init; }

    /// <summary>
    /// Always null. Polymarket snapshot prices come from outcome top-of-book midpoints.
    /// </summary>
    [JsonPropertyName("last_price")]
    public required double? LastPrice { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
