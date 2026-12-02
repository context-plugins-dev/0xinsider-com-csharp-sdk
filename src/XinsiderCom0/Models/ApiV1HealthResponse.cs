using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1HealthResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "health";

    [JsonPropertyName("data")]
    public required Data0XinsiderComSystemApi Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
