using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record LargeExportPolicy
{
    [JsonPropertyName("mode")]
    public string Mode { get; } = "v1_async_export";

    [JsonPropertyName("current_internal_route")]
    public required string CurrentInternalRoute { get; init; }

    /// <summary>
    /// Programmatic API-key-gated export routes (submit/status/download/cancel) and supported formats (json, ndjson, csv).
    /// </summary>
    [JsonPropertyName("v1_async")]
    public required V1Async V1Async { get; init; }

    [JsonPropertyName("direct_streaming")]
    public required object DirectStreaming { get; init; }

    [JsonPropertyName("async_job")]
    public required object AsyncJob { get; init; }

    [JsonPropertyName("rate_limit")]
    public required object RateLimit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
