using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Computed, owned by trader_trade_daily_rollups (in_scope_volume_total) and dated by traders.last_synced, since 2026-10-27 (#29830).
/// </summary>
public record TrustMetadata8
{
    /// <summary>
    /// Source metadata for a trust-critical value. Providers and DB/read models own business truth; clients should not infer missing provider facts from titles, slugs, zeros, or empty arrays.
    /// </summary>
    [JsonPropertyName("source")]
    public required TrustSource Source { get; init; }

    /// <summary>
    /// Freshness metadata for a trust-critical value. This is separate from transport cache fields in ResponseMeta.
    /// </summary>
    [JsonPropertyName("freshness")]
    public required TrustFreshness Freshness { get; init; }

    /// <summary>
    /// How provider-owned facts were reconciled with stored/read-model values.
    /// </summary>
    [JsonPropertyName("reconciliation")]
    public required TrustReconciliation Reconciliation { get; init; }

    /// <summary>
    /// Whether the described value or result set is complete for its stated contract.
    /// </summary>
    [JsonPropertyName("completeness")]
    public required TrustCompleteness Completeness { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
