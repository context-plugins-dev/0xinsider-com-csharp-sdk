using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ExploreGroup
{
    [JsonPropertyName("type")]
    public string Type { get; } = "group";

    [JsonPropertyName("event_slug")]
    public required string EventSlug { get; init; }

    [JsonPropertyName("parent_title")]
    public required string ParentTitle { get; init; }

    [JsonPropertyName("image")]
    public required string? Image { get; init; }

    /// <summary>
    /// Provider platform. Always polymarket, or null when the row carries no stored value.
    /// </summary>
    [JsonPropertyName("platform")]
    public string Platform { get; } = "polymarket";

    [JsonPropertyName("category")]
    public required string? Category { get; init; }

    /// <summary>
    /// Markets in the event cluster, ranked by volume with condition_id as the tie-breaker. The selected representative is retained within the 12-market cap.
    /// </summary>
    [JsonPropertyName("markets")]
    [MaxLength(12)]
    public required IReadOnlyList<ExploreMarket> Markets { get; init; }

    /// <summary>
    /// The volume of the group's highest-volume market, which is markets[0]: the same figure as that market's volume, Polymarket's cumulative taker volume in shares rather than cash. Null when unavailable.
    /// </summary>
    [JsonPropertyName("rep_volume")]
    public required double? RepVolume { get; init; }

    /// <summary>
    /// Canonical key since #16304; rep_whales is its deprecated spelling, emitted beside it with the same value until its sunset on 2027-02-01 (#29352).
    /// </summary>
    [JsonPropertyName("rep_large_trades")]
    public required int? RepLargeTrades { get; init; }

    /// <summary>
    /// Deprecated spelling of rep_large_trades, emitted beside it with the same value. Sunset 2027-02-01 (#29352): removed from V1 on that date; read rep_large_trades.
    /// </summary>
    [JsonPropertyName("rep_whales")]
    public required int? RepWhales { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
