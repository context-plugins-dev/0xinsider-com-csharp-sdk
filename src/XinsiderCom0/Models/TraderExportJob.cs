using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record TraderExportJob
{
    [JsonPropertyName("object")]
    public string Object { get; } = "trader_export_job";

    [JsonPropertyName("data")]
    public required Data0XinsiderComTradersApi Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
