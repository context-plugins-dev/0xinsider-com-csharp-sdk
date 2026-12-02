using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// One side's score line inside a <c>live_sports_updated</c> pulse.
/// </summary>
public record LiveSportsScoreEntry
{
    /// <summary>
    /// Team name, ordered for the league (away first where the league reads that way).
    /// </summary>
    [JsonPropertyName("team")]
    public required string Team { get; init; }

    /// <summary>
    /// This side's score as the provider sends it.
    /// </summary>
    [JsonPropertyName("score")]
    public required string Score { get; init; }

    /// <summary>
    /// Esports series only: this side's current-map score. Absent on other sports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("map_score")]
    public string? MapScore { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
