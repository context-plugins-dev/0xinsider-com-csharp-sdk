using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Shared source/freshness/reconciliation/completeness metadata for public API values that may be cached, stale, partial, computed, or provider-unavailable. Unavailable provider values must be represented with explicit metadata instead of fabricated zeros or empty arrays.
/// </summary>
public record TrustMetadata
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
