using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record BatchResponseMeta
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

    [JsonPropertyName("total_items")]
    public required int TotalItems { get; init; }

    [JsonPropertyName("successful_items")]
    public required int SuccessfulItems { get; init; }

    [JsonPropertyName("failed_items")]
    public required int FailedItems { get; init; }

    /// <summary>
    /// Number of batch item units reserved before execution.
    /// </summary>
    [JsonPropertyName("request_cost")]
    public required int RequestCost { get; init; }

    [JsonPropertyName("rate_limit")]
    public required BatchRateLimitMeta RateLimit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
