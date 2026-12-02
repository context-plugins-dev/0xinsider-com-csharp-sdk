using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// What this game's read actually supplied, so a client branches on coverage instead of on a missing key.
/// </summary>
public record GameCoverage
{
    /// <summary>
    /// available when a live-score frame supplied this game's scores.
    /// </summary>
    [JsonPropertyName("scores")]
    public required Scores Scores { get; init; }

    /// <summary>
    /// provider_ids when every side carries a provider id, labels when only the provider's names identify them, unavailable when neither exists. Do not join on names when this reads labels.
    /// </summary>
    [JsonPropertyName("competitors")]
    public required Competitors Competitors { get; init; }

    /// <summary>
    /// available when the provider supplied a kickoff.
    /// </summary>
    [JsonPropertyName("schedule")]
    public required Schedule Schedule { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
