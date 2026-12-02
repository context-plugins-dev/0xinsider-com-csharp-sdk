using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1MarketsIntelBatchResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "market_intel_batch";

    [JsonPropertyName("data")]
    public required IReadOnlyList<BatchMarketFlowItem> Data { get; init; }

    [JsonPropertyName("meta")]
    public required BatchResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
