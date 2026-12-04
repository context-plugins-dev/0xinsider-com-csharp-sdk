using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Since 2026-10-27 always not_computed: stats.daily_win_rate is retired and never sent (#29830). The key stays so the object keeps its shape.
/// </summary>
public record TrustMetadataTraderTrustVariantQvrawz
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
