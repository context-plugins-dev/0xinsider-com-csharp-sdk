using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1Response
{
    [JsonPropertyName("object")]
    public string Object { get; } = "api_discovery";

    [JsonPropertyName("data")]
    public required ApiDiscovery Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
