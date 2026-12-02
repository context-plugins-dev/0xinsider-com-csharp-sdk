using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record ComboCoverage
{
    [JsonPropertyName("state")]
    public required State1 State { get; init; }

    [JsonPropertyName("ingest_enabled")]
    public required bool IngestEnabled { get; init; }

    [JsonPropertyName("cursors")]
    public required IReadOnlyList<ComboCoverageCursor> Cursors { get; init; }

    [JsonPropertyName("max_lag_blocks")]
    public required long? MaxLagBlocks { get; init; }

    [JsonPropertyName("oldest_cursor_update")]
    public required DateTimeOffset? OldestCursorUpdate { get; init; }

    [JsonPropertyName("lifecycle_lag_blocks")]
    public required long? LifecycleLagBlocks { get; init; }

    [JsonPropertyName("lifecycle_backfilling")]
    public required bool LifecycleBackfilling { get; init; }

    /// <summary>
    /// Time the coverage state was evaluated; not a market-price timestamp.
    /// </summary>
    [JsonPropertyName("computed_at")]
    public required DateTimeOffset ComputedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
