using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1LargeTradesCounterpartiesExecutionsResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "counterparty_analysis";

    [JsonPropertyName("data")]
    public required CounterpartyAnalysis Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
