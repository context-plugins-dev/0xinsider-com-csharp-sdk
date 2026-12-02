using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record Series
{
    /// <summary>
    /// The decided pick's publish date (YYYY-MM-DD).
    /// </summary>
    [JsonPropertyName("date")]
    public required DateTimeOffset Date { get; init; }

    /// <summary>
    /// Running cumulative stake_usd-per-pick profit (USD) through this pick; valued losses and priced wins are booked, while a non-valued decided row carries profit forward unchanged.
    /// </summary>
    [JsonPropertyName("net_profit_usd")]
    public required double NetProfitUsd { get; init; }

    /// <summary>
    /// Running rolling hit rate (wins / decided * 100, to 1 decimal) through this pick.
    /// </summary>
    [JsonPropertyName("hit_rate_pct")]
    public required double HitRatePct { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
