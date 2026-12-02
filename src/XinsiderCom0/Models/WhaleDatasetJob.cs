using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record WhaleDatasetJob
{
    [JsonPropertyName("object")]
    public string Object { get; } = "whale_dataset_job";

    [JsonPropertyName("data")]
    public required Data1 Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
