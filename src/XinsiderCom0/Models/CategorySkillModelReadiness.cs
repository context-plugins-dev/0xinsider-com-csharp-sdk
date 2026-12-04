using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Model-wide readiness, read in the same database snapshot as category_records. Individual category rows retain their own status.
/// </summary>
public record CategorySkillModelReadiness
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
    public required string TaxonomyVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("observation_started_at")]
    public required DateTimeOffset ObservationStartedAt { get; init; }

    [JsonPropertyName("as_of")]
    public required DateTimeOffset AsOf { get; init; }

    [JsonPropertyName("source_last_success_at")]
    public required DateTimeOffset? SourceLastSuccessAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
