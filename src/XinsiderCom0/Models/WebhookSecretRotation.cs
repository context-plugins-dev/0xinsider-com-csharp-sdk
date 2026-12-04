using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record WebhookSecretRotation
{
    /// <summary>
    /// idle when no staged rotation exists, pending after prepare, and overlap after activate while both signing secrets are accepted.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusWebhookSecretRotation Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When the previous signing secret stops being emitted and accepted. null outside the overlap phase.
    /// </summary>
    [JsonPropertyName("overlap_expires_at")]
    public required DateTimeOffset? OverlapExpiresAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
