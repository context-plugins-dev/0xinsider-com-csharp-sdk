using System.ComponentModel.DataAnnotations;
using XinsiderCom0.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.WebhooksApi;

/// <summary>
/// The inputs of the CreateWebhookVerificationAttempt operation.
/// </summary>
public sealed record CreateWebhookVerificationAttemptOperationRequest
{
    /// <summary>
    /// Webhook endpoint id owned by the authenticated API key user.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// Optional safe-retry key. Reuse the same value only when retrying the exact same mutation request body; a different body returns 422 and an in-flight matching request returns 409.
    /// </summary>
    [StringLength(255, MinimumLength = 1)]
    public string? IdempotencyKey { get; init; }

    /// <summary>
    /// Original verification token; never use the signing secret here.
    /// </summary>
    public required CreateWebhookVerificationAttemptRequest Body { get; init; }
}
