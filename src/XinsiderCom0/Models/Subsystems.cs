using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record Subsystems
{
    /// <summary>
    /// Whether the webhook outbox schema validated on this probe. false lowers status to degraded. true during a maintenance window, when nothing is probed.
    /// </summary>
    [JsonPropertyName("webhook_compatibility")]
    public required bool WebhookCompatibility { get; init; }

    /// <summary>
    /// Public-safe aggregate status for expected background job successful-completion heartbeats. Does not expose Redis keys, job names, raw errors, provider payloads, wallet addresses, or condition IDs.
    /// </summary>
    [JsonPropertyName("background_jobs")]
    public required BackgroundJobs BackgroundJobs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
