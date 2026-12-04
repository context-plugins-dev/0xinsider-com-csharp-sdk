using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record Source0XinsiderComLargeTradesApi
{
    [JsonPropertyName("kind")]
    public string Kind { get; } = "local_replay";

    [JsonPropertyName("table")]
    public string Table { get; } = "whale_alerts";

    [JsonPropertyName("provider_fetch_at_request_time")]
    public bool ProviderFetchAtRequestTime { get; } = false;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
