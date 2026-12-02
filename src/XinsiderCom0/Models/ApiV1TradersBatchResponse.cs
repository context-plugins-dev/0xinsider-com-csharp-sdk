using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1TradersBatchResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "trader_batch";

    [JsonPropertyName("data")]
    public required IReadOnlyList<BatchTraderItem> Data { get; init; }

    [JsonPropertyName("meta")]
    public required BatchResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
