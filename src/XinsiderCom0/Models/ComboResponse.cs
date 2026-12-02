using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ComboResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "combo";

    /// <summary>
    /// One combo with its newest 100 fills and all-time lifecycle totals. Paid API callers receive full access.
    /// </summary>
    [JsonPropertyName("data")]
    public required ComboDetail Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
