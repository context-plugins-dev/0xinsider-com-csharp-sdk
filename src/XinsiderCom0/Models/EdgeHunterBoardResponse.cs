using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record EdgeHunterBoardResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "edge_hunter";

    /// <summary>
    /// The full Max-only Edge Hunter board. Defaults cover all sports and esports with B grade floor, 48-hour horizon and at most 30 rows; common selections, legacy category, min_grade and limit narrow that projection. No pagination or ETag. Rows add frozen market_context discovery metadata.
    /// </summary>
    [JsonPropertyName("data")]
    public required EdgeHunterBoard Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    /// <summary>
    /// Normalized axes requested with a selector or category; omitted on an unselected default read.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selection")]
    public EdgeHunterSelection1? Selection { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
