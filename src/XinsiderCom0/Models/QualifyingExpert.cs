using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Optional recorded specialist facts on a full response. These describe the trader, not the pick's win probability. Omitted when no recorded specialist is available.
/// </summary>
public record QualifyingExpert
{
    /// <summary>
    /// Trader wallet address.
    /// </summary>
    [JsonPropertyName("address")]
    public required string Address
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Provider display name, or null for an unnamed wallet.
    /// </summary>
    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    /// <summary>
    /// Recorded trader grade. Public V1 preserves its S/A compatibility projection.
    /// </summary>
    [JsonPropertyName("grade")]
    public required string? Grade { get; init; }

    /// <summary>
    /// The canonical sport bucket the win rate was measured over (for example Basketball). Can be BROADER than the pick's display_category, which names an exact league such as NBA — label the rate with this field, never with display_category.
    /// </summary>
    [JsonPropertyName("canonical_category")]
    public required string CanonicalCategory
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Share of the trader’s resolved markets in canonical_category with positive realized P&amp;L, as a 0..1 fraction. Null when not measured. This is a trader statistic, not the pick’s probability of winning.
    /// </summary>
    [JsonPropertyName("win_rate")]
    public required double? WinRate { get; init; }

    /// <summary>
    /// Number of resolved markets behind win_rate; null when not measured.
    /// </summary>
    [JsonPropertyName("n_resolved")]
    public required int? NResolved { get; init; }

    /// <summary>
    /// Recorded Polymarket position value on the backed outcome, in USD. It can change after this snapshot.
    /// </summary>
    [JsonPropertyName("position_usd")]
    public required double PositionUsd { get; init; }

    /// <summary>
    /// Recorded position value on the other outcome of this market, in USD. Omitted when not recorded; zero is a measured value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("opposite_position_usd")]
    public double? OppositePositionUsd { get; init; }

    /// <summary>
    /// Timestamp of the recorded trader statistics.
    /// </summary>
    [JsonPropertyName("stats_computed_at")]
    public required DateTimeOffset StatsComputedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
