using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1MarketIntelResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "market_intel";

    [JsonPropertyName("data")]
    public required MarketFlow Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
