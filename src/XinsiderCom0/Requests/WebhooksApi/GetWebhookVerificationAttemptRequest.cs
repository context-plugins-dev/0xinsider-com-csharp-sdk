using System;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.WebhooksApi;

/// <summary>
/// The inputs of the GetWebhookVerificationAttempt operation.
/// </summary>
public sealed record GetWebhookVerificationAttemptRequest
{
    /// <summary>
    /// Webhook endpoint id owned by the authenticated API key user.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// Verification attempt UUID returned by admission. Must belong to this webhook and account.
    /// </summary>
    public required Guid AttemptId { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }
}
