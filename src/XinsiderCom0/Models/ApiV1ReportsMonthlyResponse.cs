using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1ReportsMonthlyResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "report_snapshot";

    [JsonPropertyName("data")]
    public required ReportSnapshot Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
