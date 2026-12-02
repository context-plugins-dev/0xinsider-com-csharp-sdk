using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.WebhooksApi;

/// <summary>
/// The inputs of the ListWebhookDeliveries operation.
/// </summary>
public sealed record ListWebhookDeliveriesRequest
{
    /// <summary>
    /// Webhook endpoint id owned by the authenticated API key user.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// Opaque pagination cursor returned as next_cursor by a prior response. Omit to fetch the newest page.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum delivery rows to return per page. Out-of-range values are clamped to 1..100.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }
}
