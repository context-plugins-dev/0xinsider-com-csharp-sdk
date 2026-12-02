using System.ComponentModel.DataAnnotations;

namespace XinsiderCom0.Requests.WebhooksApi;

/// <summary>
/// The inputs of the ActivateWebhookSecret operation.
/// </summary>
public sealed record ActivateWebhookSecretRequest
{
    /// <summary>
    /// Webhook endpoint id owned by the authenticated API key user.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// Optional safe-retry key. Reuse the same value only when retrying the exact same mutation request body; a different body returns 422 and an in-flight matching request returns 409.
    /// </summary>
    [StringLength(255, MinimumLength = 1)]
    public string? IdempotencyKey { get; init; }
}
