using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1WebhooksDeliveriesRedeliverResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "webhook_delivery";

    /// <summary>
    /// Owner-scoped view of one webhook delivery attempt. Deliberately omits the request body and the endpoint signing secret: a delivery log never re-exposes the payload or any secret material.
    /// </summary>
    [JsonPropertyName("data")]
    public required WebhookDelivery Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
