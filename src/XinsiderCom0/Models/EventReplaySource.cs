using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record EventReplaySource
{
    [JsonPropertyName("kind")]
    public string Kind { get; } = "local_durable_replay";

    [JsonPropertyName("producer_family")]
    public string ProducerFamily { get; } = "whale_trades";

    [JsonPropertyName("owner")]
    public string Owner { get; } = "whale_alerts";

    [JsonPropertyName("provider_fetch_at_request_time")]
    public string ProviderFetchAtRequestTime { get; } = "False";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
