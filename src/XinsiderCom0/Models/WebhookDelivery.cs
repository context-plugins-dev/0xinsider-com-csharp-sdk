using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Owner-scoped view of one webhook delivery attempt. Deliberately omits the request body and the endpoint signing secret: a delivery log never re-exposes the payload or any secret material.
/// </summary>
public record WebhookDelivery
{
    [JsonPropertyName("id")]
    public required long Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "webhook_delivery";

    /// <summary>
    /// Stable event id for this delivery; identical across retries of the same logical event.
    /// </summary>
    [JsonPropertyName("event_id")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("event_type")]
    public required WebhookEventType EventType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Delivery lifecycle state (e.g. pending, delivered, dead_letter).
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Number of delivery attempts made so far.
    /// </summary>
    [JsonPropertyName("attempt_count")]
    public required int AttemptCount { get; init; }

    /// <summary>
    /// HTTP status code of the most recent delivery attempt. Omitted until a response (or transport error) has been recorded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_response_status")]
    public int? LastResponseStatus { get; init; }

    /// <summary>
    /// Short description of the most recent delivery failure. Omitted when the last attempt succeeded or none has failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_error")]
    public string? LastError { get; init; }

    /// <summary>
    /// When the delivery was first accepted by the destination. Omitted until a delivery succeeds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("delivered_at")]
    public DateTimeOffset? DeliveredAt { get; init; }

    /// <summary>
    /// When the next delivery attempt is due, for a delivery whose status is pending or retry. null while an attempt is in flight (processing) and once the delivery is terminal (delivered or dead_letter).
    /// </summary>
    [JsonPropertyName("next_attempt_at")]
    public required DateTimeOffset? NextAttemptAt { get; init; }

    /// <summary>
    /// Why next_attempt_at was scheduled: receiver_retry_after for an accepted Retry-After on a 408, 429, or 5xx response; transient_failure for a network or ordinary transient retry; permanent_or_auth_failure for another non-2xx response; manual_redelivery or configuration_changed for those queue actions. null while an attempt is in flight or once the delivery is terminal.
    /// </summary>
    [JsonPropertyName("retry_schedule_reason")]
    public required RetryScheduleReason? RetryScheduleReason { get; init; }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
