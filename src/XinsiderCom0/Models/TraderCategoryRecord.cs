using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record TraderCategoryRecord
{
    /// <summary>
    /// Canonical category bucket, for example Soccer, Esports, Tennis. Esports is one bucket, and the Esports record carries its per-game records in games.
    /// </summary>
    [JsonPropertyName("category")]
    public required string Category { get; init; }

    /// <summary>
    /// Markets in this category the wallet closed with a profit.
    /// </summary>
    [JsonPropertyName("wins")]
    public required int Wins { get; init; }

    /// <summary>
    /// Markets it closed with a profit or a loss. A market that resolved at exactly zero P&amp;L is in neither count, so this is not the wallet's market count in the category.
    /// </summary>
    [JsonPropertyName("decided")]
    public required int Decided { get; init; }

    /// <summary>
    /// wins / decided in [0,1], truncated to four decimals. Null when status is not_enough_data.
    /// </summary>
    [JsonPropertyName("win_rate")]
    public required double? WinRate { get; init; }

    /// <summary>
    /// measured: decided cleared min_decided_for_win_rate and win_rate carries the rate. not_enough_data: the counts are real but the sample is under the floor, so no percent is published. A failed read is an error response, never a status value.
    /// </summary>
    [JsonPropertyName("status")]
    public required Status4 Status { get; init; }

    /// <summary>
    /// The wallet's record per esports title, busiest first. Present only on the Esports record, and only when the wallet has a settled market in at least one title; absent on every other category and on an Esports record whose markets are all in series that are not games (skin-price indices, streamer props) or carry no series. Absent means no per-game record, the same rule as an absent category. Each entry's decided is a subset of the Esports record's, read in the same statement from the same daily rebuild.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("games")]
    public IReadOnlyList<TraderEsportsGameRecord>? Games { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
