using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record Usage
{
    [JsonPropertyName("object")]
    public string Object { get; } = "usage";

    [JsonPropertyName("data")]
    public required Data0XinsiderComUsageApi Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
