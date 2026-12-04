using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Computed, owned by trader_product_scope_records (markets) and dated by the record's computed_at, since 2026-10-27 (#29830). For a wallet that traded no sports or esports market, which never gets a record, owned by traders (last_synced), the completed sync that found none, and dated by it, since 2026-10-29 (#30589, #30657; owned by traders (markets_traded) until #30657).
/// </summary>
public record TrustMetadataTraderTrustVariantRetkza
{
    /// <summary>
    /// Source metadata for a trust-critical value. Providers and DB/read models own business truth; clients should not infer missing provider facts from titles, slugs, zeros, or empty arrays.
    /// </summary>
    [JsonPropertyName("source")]
    public required TrustSource Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Freshness metadata for a trust-critical value. This is separate from transport cache fields in ResponseMeta.
    /// </summary>
    [JsonPropertyName("freshness")]
    public required TrustFreshness Freshness
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How provider-owned facts were reconciled with stored/read-model values.
    /// </summary>
    [JsonPropertyName("reconciliation")]
    public required TrustReconciliation Reconciliation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether the described value or result set is complete for its stated contract.
    /// </summary>
    [JsonPropertyName("completeness")]
    public required TrustCompleteness Completeness
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
