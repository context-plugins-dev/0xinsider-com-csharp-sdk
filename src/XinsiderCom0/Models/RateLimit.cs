using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record RateLimit
{
    [JsonPropertyName("used")]
    public required int Used { get; init; }

    /// <summary>
    /// The per-minute window's limit for the caller's plan: 100 requests on Pro, 200 on Max. The same number RateLimit-Limit reports on a counted request.
    /// </summary>
    [JsonPropertyName("limit")]
    public required int Limit { get; init; }

    [JsonPropertyName("remaining")]
    public required int Remaining { get; init; }

    [JsonPropertyName("reset_at")]
    public required int ResetAt { get; init; }

    [JsonPropertyName("window_seconds")]
    public required int WindowSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
