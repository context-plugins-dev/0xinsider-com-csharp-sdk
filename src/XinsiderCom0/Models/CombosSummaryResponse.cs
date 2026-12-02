using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record CombosSummaryResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "combos_summary";

    /// <summary>
    /// Stored live combo count. Null means the first count is unavailable, never zero.
    /// </summary>
    [JsonPropertyName("data")]
    public required CombosSummary Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
