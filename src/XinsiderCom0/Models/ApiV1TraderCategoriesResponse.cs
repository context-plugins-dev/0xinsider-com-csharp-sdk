using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1TraderCategoriesResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "trader_category_records";

    [JsonPropertyName("data")]
    public required TraderCategoryRecords Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
