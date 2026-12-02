using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record EventReplayMeta
{
    /// <summary>
    /// Unique request ID (req_ prefix). The same value as the X-Request-Id response header, the request's usage accounting row and its log lines.
    /// </summary>
    [JsonPropertyName("request_id")]
    public required string RequestId { get; init; }

    [JsonPropertyName("cached")]
    public required bool Cached { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cache_age_s")]
    public int? CacheAgeS { get; init; }

    /// <summary>
    /// Advisory request weight (relative compute cost). 1 for simple reads; higher for heavier endpoints. Not a credit/price.
    /// </summary>
    [JsonPropertyName("cost")]
    public required int Cost { get; init; }

    [JsonPropertyName("replay")]
    public required Replay Replay { get; init; }

    [JsonPropertyName("retention")]
    public required Retention Retention { get; init; }

    [JsonPropertyName("completeness")]
    public required Completeness Completeness { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
