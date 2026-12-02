using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1LargeTradesResponse1
{
    [JsonPropertyName("object")]
    public string Object { get; } = "large_trade";

    [JsonPropertyName("data")]
    public required LargeTradeDetail Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
