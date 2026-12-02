using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Metadata frozen with the read generation. Values are nullable when the provider/canonical source has no value; no title-based inference or current-clock fallback.
/// </summary>
public record EdgeHunterMarketContext
{
    /// <summary>
    /// Normalized machine/provider league identity. Known wire/tag aliases normalize; other provider identities match exact lowercase keys.
    /// </summary>
    [JsonPropertyName("league")]
    public required string? League { get; init; }

    /// <summary>
    /// Exact provider series slug, usable in series_slugs selection.
    /// </summary>
    [JsonPropertyName("series_slug")]
    public required string? SeriesSlug { get; init; }

    /// <summary>
    /// Exact provider sports_market_type, usable in market_types selection.
    /// </summary>
    [JsonPropertyName("market_type")]
    public required string? MarketType { get; init; }

    /// <summary>
    /// Exact local canonical metadata writer market_canonical.updated_at. This is not a provider observation clock; null means unavailable.
    /// </summary>
    [JsonPropertyName("metadata_updated_at")]
    public required DateTimeOffset? MetadataUpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
