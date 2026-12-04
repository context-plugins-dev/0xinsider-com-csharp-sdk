using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Price and spread trust metadata returned only when GET /api/v1/market/{condition_id}/snapshot includes expand=trust.
/// </summary>
public record MarketSnapshotTrust
{
    /// <summary>
    /// Shared source/freshness/reconciliation/completeness metadata for public API values that may be cached, stale, partial, computed, or provider-unavailable. Unavailable provider values must be represented with explicit metadata instead of fabricated zeros or empty arrays.
    /// </summary>
    [JsonPropertyName("current_price")]
    public required TrustMetadata CurrentPrice
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Shared source/freshness/reconciliation/completeness metadata for public API values that may be cached, stale, partial, computed, or provider-unavailable. Unavailable provider values must be represented with explicit metadata instead of fabricated zeros or empty arrays.
    /// </summary>
    [JsonPropertyName("spread_bps")]
    public required TrustMetadata SpreadBps
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
