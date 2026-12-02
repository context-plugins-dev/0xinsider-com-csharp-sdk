using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1TraderExportResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "trader_export_snapshot";

    [JsonPropertyName("data")]
    public required TraderExportSnapshot Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
