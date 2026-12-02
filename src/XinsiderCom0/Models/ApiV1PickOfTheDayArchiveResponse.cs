using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1PickOfTheDayArchiveResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "pick_of_the_day_archive";

    [JsonPropertyName("data")]
    public required PickOfTheDayArchive Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
