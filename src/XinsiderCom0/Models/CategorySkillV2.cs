using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Forward-only category evidence from observed Polymarket taker fills. Status is category eligibility, not a global letter grade or a guarantee of positive edge. Scores are probability differences. Unknown and degraded rows withhold scores. Coverage is partial; observation counts are not lifetime market counts.
/// </summary>
public record CategorySkillV2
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

    [JsonPropertyName("canonical_category")]
    public required string CanonicalCategory
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("as_of")]
    public required DateTimeOffset AsOf { get; init; }

    [JsonPropertyName("source_last_success_at")]
    public required DateTimeOffset? SourceLastSuccessAt { get; init; }

    [JsonPropertyName("observation_started_at")]
    public required DateTimeOffset ObservationStartedAt { get; init; }

    [JsonPropertyName("latest_observation_at")]
    public required DateTimeOffset? LatestObservationAt { get; init; }

    [JsonPropertyName("independent_event_count")]
    [Minimum(0)]
    public required int IndependentEventCount { get; init; }

    [JsonPropertyName("resolved_condition_count")]
    [Minimum(0)]
    public required int ResolvedConditionCount { get; init; }

    [JsonPropertyName("unresolved_observation_count")]
    [Minimum(0)]
    public required int UnresolvedObservationCount { get; init; }

    [JsonPropertyName("edge_mean")]
    public required double? EdgeMean { get; init; }

    [JsonPropertyName("edge_sd")]
    public required double? EdgeSd { get; init; }

    [JsonPropertyName("edge_se")]
    public required double? EdgeSe { get; init; }

    [JsonPropertyName("edge_lower_95")]
    public required double? EdgeLower95 { get; init; }

    [JsonPropertyName("brier_event_avg")]
    public required double? BrierEventAvg { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
