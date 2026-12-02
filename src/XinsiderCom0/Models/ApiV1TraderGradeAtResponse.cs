using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1TraderGradeAtResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "trader_grade_at";

    [JsonPropertyName("data")]
    public required TraderGradeAt Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
