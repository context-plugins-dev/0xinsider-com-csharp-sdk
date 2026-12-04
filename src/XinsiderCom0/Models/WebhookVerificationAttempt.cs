using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record WebhookVerificationAttempt
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "webhook_verification_attempt";

    [JsonPropertyName("webhook_id")]
    public required long WebhookId { get; init; }

    /// <summary>
    /// queued/running are pending consent. verified means the same endpoint revision answered 2xx and activated atomically. failed/cancelled/expired are terminal and do not restart on polling or replay.
    /// </summary>
    [JsonPropertyName("state")]
    public required State0XinsiderComWebhooksApi State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Sanitized last observation. Null before an observation; queued retries may retain their previous failure outcome.
    /// </summary>
    [JsonPropertyName("outcome")]
    public required Outcome0XinsiderComWebhooksApi? Outcome { get; init; }

    [JsonPropertyName("attempt_count")]
    [Minimum(0)]
    [Maximum(4)]
    public required int AttemptCount { get; init; }

    [JsonPropertyName("max_attempts")]
    public int MaxAttempts { get; } = 4;

    /// <summary>
    /// Earlier of the verification-token deadline and 15 minutes after admission. Activation is forbidden at or after this instant.
    /// </summary>
    [JsonPropertyName("expires_at")]
    public required DateTimeOffset ExpiresAt { get; init; }

    /// <summary>
    /// Scheduled retry/admission time while queued; null while running or terminal.
    /// </summary>
    [JsonPropertyName("next_attempt_at")]
    public required DateTimeOffset? NextAttemptAt { get; init; }

    /// <summary>
    /// Actual receiver HTTP status, when one arrived. No receiver response body or resolved address is returned.
    /// </summary>
    [JsonPropertyName("last_response_status")]
    [Minimum(100)]
    [Maximum(599)]
    public required int? LastResponseStatus { get; init; }

    [JsonPropertyName("started_at")]
    public required DateTimeOffset? StartedAt { get; init; }

    [JsonPropertyName("completed_at")]
    public required DateTimeOffset? CompletedAt { get; init; }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// Relative authorized API path for this attempt. Uses the same bearer credential as admission.
    /// </summary>
    [JsonPropertyName("status_url")]
    public required string StatusUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
