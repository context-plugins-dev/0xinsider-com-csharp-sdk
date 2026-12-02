using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1TraderResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "trader";

    [JsonPropertyName("data")]
    public required Trader0XinsiderComTradersApi Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
