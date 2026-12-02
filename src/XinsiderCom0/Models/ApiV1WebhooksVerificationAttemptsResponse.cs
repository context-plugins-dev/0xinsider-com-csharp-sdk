using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1WebhooksVerificationAttemptsResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "webhook_verification_attempt";

    [JsonPropertyName("data")]
    public required WebhookVerificationAttempt Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
