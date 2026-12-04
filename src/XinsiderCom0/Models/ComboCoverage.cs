using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record ComboCoverage
{
    [JsonPropertyName("state")]
    public required StateComboCoverage State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("ingest_enabled")]
    public required bool IngestEnabled { get; init; }

    [JsonPropertyName("cursors")]
    public required IReadOnlyList<ComboCoverageCursor> Cursors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    public virtual bool Equals(ComboCoverage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return State.ValueEquals(other.State)
            && IngestEnabled.ValueEquals(other.IngestEnabled)
            && Cursors.ValueEquals(other.Cursors)
            && MaxLagBlocks.ValueEquals(other.MaxLagBlocks)
            && OldestCursorUpdate.ValueEquals(other.OldestCursorUpdate)
            && LifecycleLagBlocks.ValueEquals(other.LifecycleLagBlocks)
            && LifecycleBackfilling.ValueEquals(other.LifecycleBackfilling)
            && ComputedAt.ValueEquals(other.ComputedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(State);
        hash.AddValue(IngestEnabled);
        hash.AddValue(Cursors);
        hash.AddValue(MaxLagBlocks);
        hash.AddValue(OldestCursorUpdate);
        hash.AddValue(LifecycleLagBlocks);
        hash.AddValue(LifecycleBackfilling);
        hash.AddValue(ComputedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
