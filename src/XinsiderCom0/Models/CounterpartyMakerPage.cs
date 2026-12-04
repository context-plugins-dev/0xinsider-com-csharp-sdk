using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record CounterpartyMakerPage
{
    [JsonPropertyName("analysis_id")]
    public required string AnalysisId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("snapshot_id")]
    public required string SnapshotId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("execution_id")]
    public required string ExecutionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("items")]
    public required IReadOnlyList<CounterpartyParticipant> Items
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Cursor bound to the analysis, execution, last full-denominator share total, and wallet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CounterpartyMakerPage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AnalysisId.ValueEquals(other.AnalysisId)
            && SnapshotId.ValueEquals(other.SnapshotId)
            && ExecutionId.ValueEquals(other.ExecutionId)
            && Items.ValueEquals(other.Items)
            && NextCursor.ValueEquals(other.NextCursor)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AnalysisId);
        hash.AddValue(SnapshotId);
        hash.AddValue(ExecutionId);
        hash.AddValue(Items);
        hash.AddValue(NextCursor);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
