using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Models;

public record WhaleDatasetGeneration
{
    [JsonPropertyName("dataset_schema_version")]
    public string DatasetSchemaVersion { get; } = "whale_dataset_v1";

    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("selected_at")]
    public required DateTimeOffset SelectedAt { get; init; }

    [JsonPropertyName("consistency")]
    public string Consistency { get; } = "repeatable_read_commit_horizon";

    /// <summary>
    /// Normalized immutable request; [from, to), maximum 31 days; min_size rounded to cents like durable replay.
    /// </summary>
    [JsonPropertyName("filters")]
    public required WhaleDatasetFilters Filters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// All snapshot rows have a writer xid strictly below this closed visibility horizon. Decimal string preserves integer precision.
    /// </summary>
    [JsonPropertyName("commit_horizon_xid")]
    public required string CommitHorizonXid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("continuation")]
    public required WhaleDatasetContinuation Continuation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("source")]
    public string Source { get; } = "whale_alerts";

    /// <summary>
    /// Best-effort detected whale alerts only; not all provider fills. No trader or market enrichment.
    /// </summary>
    [JsonPropertyName("coverage")]
    public required string Coverage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("expires_at")]
    public required DateTimeOffset ExpiresAt { get; init; }

    [JsonPropertyName("extraction_elapsed_ms")]
    [Minimum(0)]
    public required int ExtractionElapsedMs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
