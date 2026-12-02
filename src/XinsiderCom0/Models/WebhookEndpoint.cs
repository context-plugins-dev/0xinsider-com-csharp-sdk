using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record WebhookEndpoint
{
    [JsonPropertyName("id")]
    public required long Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "webhook";

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url { get; init; }

    [JsonPropertyName("event_types")]
    public required IReadOnlyList<WebhookEventType> EventTypes { get; init; }

    /// <summary>
    /// All present fields narrow large_trade_inserted_v2 delivery. Grade is observed at publication; ungraded trades do not match min_grade. An empty object matches every large trade.
    /// </summary>
    [JsonPropertyName("trade_filters")]
    public required LargeTradeSubscriptionFilters TradeFilters { get; init; }

    [JsonPropertyName("status")]
    public required WebhookStatus Status { get; init; }

    [JsonPropertyName("verified_at")]
    public required DateTimeOffset? VerifiedAt { get; init; }

    [JsonPropertyName("verification_token_expires_at")]
    public required DateTimeOffset VerificationTokenExpiresAt { get; init; }

    [JsonPropertyName("failure_count")]
    public required int FailureCount { get; init; }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonPropertyName("retry_policy")]
    public required WebhookRetryPolicy RetryPolicy { get; init; }

    [JsonPropertyName("secret_rotation")]
    public required WebhookSecretRotation SecretRotation { get; init; }

    /// <summary>
    /// Returned only on create, immediate rotate-secret, staged rotate-secret/prepare, or staged rotate-secret/activate. Never returned by list, get, update, delete, verify, or retire.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signing_secret")]
    public string? SigningSecret { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verification")]
    public WebhookVerification? Verification { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
