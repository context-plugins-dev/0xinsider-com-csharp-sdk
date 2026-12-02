using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// The monthly request quota (#16111): where the account stands against the requests the current Pro or Max plan includes per UTC calendar month. Reading it here spends nothing. null only when the month's count could not be read for this response.
/// </summary>
public record MonthlyQuota
{
    /// <summary>
    /// Admitted requests so far this UTC calendar month.
    /// </summary>
    [JsonPropertyName("used")]
    public required int Used { get; init; }

    /// <summary>
    /// Requests the account's plan includes per UTC calendar month: 500,000 for Pro, 2,000,000 for Max.
    /// </summary>
    [JsonPropertyName("limit")]
    public required int Limit { get; init; }

    [JsonPropertyName("remaining")]
    public required int Remaining { get; init; }

    /// <summary>
    /// Unix seconds: the first instant of the next UTC calendar month.
    /// </summary>
    [JsonPropertyName("reset_at")]
    public required int ResetAt { get; init; }

    /// <summary>
    /// Unix seconds: from when request limit + 1 is refused for an account the quota binds.
    /// </summary>
    [JsonPropertyName("enforced_from")]
    public required int EnforcedFrom { get; init; }

    /// <summary>
    /// Whether requests over this account's ceiling are refused right now: false before enforced_from and for an admin account.
    /// </summary>
    [JsonPropertyName("binding")]
    public required bool Binding { get; init; }

    /// <summary>
    /// Pay as you go is on: requests over the quota keep answering and bill on a monthly invoice, up to ceiling.
    /// </summary>
    [JsonPropertyName("pay_as_you_go")]
    public required bool PayAsYouGo { get; init; }

    /// <summary>
    /// The most requests this account is admitted in a UTC calendar month once enforcement has begun: limit, or four times limit with pay as you go on (2,000,000 for Pro). null for an admin account, which no number stops. Additive since 2026-09-22.
    /// </summary>
    [JsonPropertyName("ceiling")]
    public required int? Ceiling { get; init; }

    /// <summary>
    /// Why pay as you go is unavailable, or null. usage_price_reconciliation_required: the account's usage subscription carries a historical price whose included requests differ from its plan's, so pay as you go stays off (pay_as_you_go false) until billing reconciles it. Always sent since 2026-10-17.
    /// </summary>
    [JsonPropertyName("unavailable_reason")]
    public string UnavailableReason { get; } = "usage_price_reconciliation_required";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
