using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Proof row when status is graded or ungraded. Null when history is unknown.
/// </summary>
public record Observation
{
    /// <summary>
    /// Immutable grade_forward_history observation id.
    /// </summary>
    [JsonPropertyName("id")]
    public required long Id { get; init; }

    /// <summary>
    /// Previous immutable observation id when retained. A later grade change supersedes that observation but never erases it; this link does not assert why the grade changed.
    /// </summary>
    [JsonPropertyName("previous_observation_id")]
    public required long? PreviousObservationId { get; init; }

    /// <summary>
    /// Lower bound: the grade writer had started the transition at this instant.
    /// </summary>
    [JsonPropertyName("observed_at")]
    public required DateTimeOffset ObservedAt { get; init; }

    /// <summary>
    /// Upper bound: a later snapshot confirmed the observation was committed. This is not an exact commit timestamp.
    /// </summary>
    [JsonPropertyName("published_by")]
    public required DateTimeOffset PublishedBy { get; init; }

    /// <summary>
    /// Writer-proven model family, such as grading. Null when unknown.
    /// </summary>
    [JsonPropertyName("model_version")]
    public required string? ModelVersion { get; init; }

    /// <summary>
    /// Exact writer build SHA when recorded. Null on old and non-model observations.
    /// </summary>
    [JsonPropertyName("model_build_sha")]
    public required string? ModelBuildSha { get; init; }

    /// <summary>
    /// Database-clock upper bound on when the grading pass read its cohort inputs. Not the event time or source freshness of every input; null when unknown.
    /// </summary>
    [JsonPropertyName("source_observed_by")]
    public required DateTimeOffset? SourceObservedBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
