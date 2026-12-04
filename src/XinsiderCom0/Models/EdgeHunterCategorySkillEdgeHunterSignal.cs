using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Existing aggregate category evidence copied from the same ranked snapshot. Read its status, coverage and own clocks; it never changes admission or ordering and is not a predicted return.
/// </summary>
public record EdgeHunterCategorySkillEdgeHunterSignal
{
    [JsonPropertyName("status")]
    public required StatusLive Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("model_version")]
    public required string ModelVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("taxonomy_version")]
    public required string? TaxonomyVersion { get; init; }

    [JsonPropertyName("platform")]
    public string Platform { get; } = "polymarket";

    [JsonPropertyName("scope")]
    public string Scope { get; } = "observed_goldsky_primary_taker_fill";

    [JsonPropertyName("source_coverage")]
    public required SourceCoverage SourceCoverage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("observation_started_at")]
    public required DateTimeOffset ObservationStartedAt { get; init; }

    [JsonPropertyName("as_of")]
    public required DateTimeOffset AsOf { get; init; }

    [JsonPropertyName("canonical_category")]
    public required string? CanonicalCategory { get; init; }

    [JsonPropertyName("eligible_holders")]
    [Minimum(0)]
    public required int EligibleHolders { get; init; }

    [JsonPropertyName("covered_holders")]
    [Minimum(0)]
    public required int CoveredHolders { get; init; }

    [JsonPropertyName("backed_sharp_usd")]
    [Minimum(0.0)]
    public required double? BackedSharpUsd { get; init; }

    [JsonPropertyName("covered_backed_usd")]
    [Minimum(0.0)]
    public required double? CoveredBackedUsd { get; init; }

    [JsonPropertyName("coverage_pct")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public required double? CoveragePct { get; init; }

    [JsonPropertyName("weighted_edge_mean")]
    [Minimum(-1.0)]
    [Maximum(1.0)]
    public required double? WeightedEdgeMean { get; init; }

    [JsonPropertyName("weighted_holder_lower_mean")]
    public required double? WeightedHolderLowerMean { get; init; }

    [JsonPropertyName("specialist_backed_usd")]
    [Minimum(0.0)]
    public required double? SpecialistBackedUsd { get; init; }

    [JsonPropertyName("specialist_backed_usd_pct")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public required double? SpecialistBackedUsdPct { get; init; }

    [JsonPropertyName("largest_holder_backed_usd_pct")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public required double? LargestHolderBackedUsdPct { get; init; }

    [JsonPropertyName("minimum_holder_event_count")]
    [Minimum(0)]
    public required int? MinimumHolderEventCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
