using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// UTC-day usage count. Current V1 has no daily hard cap, so limit and remaining are null rather than synthesized.
/// </summary>
public record DailyUsage
{
    [JsonPropertyName("used")]
    public required int Used { get; init; }

    [JsonPropertyName("limit")]
    public required int? Limit { get; init; }

    [JsonPropertyName("remaining")]
    public required int? Remaining { get; init; }

    [JsonPropertyName("reset_at")]
    public required int ResetAt { get; init; }

    [JsonPropertyName("window_seconds")]
    public required int WindowSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
