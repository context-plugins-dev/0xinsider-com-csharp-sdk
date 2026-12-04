using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record LargeTradeHistoryMeta
{
    /// <summary>
    /// Unique request ID (req_ prefix). The same value as the X-Request-Id response header, the request's usage accounting row and its log lines.
    /// </summary>
    [JsonPropertyName("request_id")]
    public required string RequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("cached")]
    public required bool Cached { get; init; }

    /// <summary>
    /// Cache age in seconds; the key is absent when the response was not cached.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cache_age_s")]
    public int? CacheAgeS { get; init; }

    [JsonPropertyName("source")]
    public required Source0XinsiderComLargeTradesApi Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("completeness")]
    public required Completeness0XinsiderComLargeTradesApi Completeness
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
