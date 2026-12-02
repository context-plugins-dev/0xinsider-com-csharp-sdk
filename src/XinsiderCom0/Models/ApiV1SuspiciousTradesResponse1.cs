using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1SuspiciousTradesResponse1
{
    [JsonPropertyName("object")]
    public string Object { get; } = "suspicious_trade";

    [JsonPropertyName("data")]
    public required SuspiciousTrade Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
