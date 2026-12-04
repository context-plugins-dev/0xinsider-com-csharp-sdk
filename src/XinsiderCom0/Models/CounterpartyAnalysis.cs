using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record CounterpartyAnalysis
{
    [JsonPropertyName("status")]
    public required StatusCounterpartyAnalysis Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unavailable_reason")]
    public string? UnavailableReason { get; init; }

    /// <summary>
    /// Deterministic immutable membership snapshot for this detail response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snapshot_id")]
    public string? SnapshotId { get; init; }

    /// <summary>
    /// Stable digest binding page cursors to one snapshot and execution set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analysis_id")]
    public string? AnalysisId { get; init; }

    [JsonPropertyName("execution_count")]
    public required int ExecutionCount { get; init; }

    [JsonPropertyName("available_execution_count")]
    public required int AvailableExecutionCount { get; init; }

    [JsonPropertyName("unavailable_execution_count")]
    public required int UnavailableExecutionCount { get; init; }

    [JsonPropertyName("executions")]
    public required IReadOnlyList<CounterpartyExecution> Executions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Stable cursor after the last execution included in the bounded inline page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executions_next_cursor")]
    public string? ExecutionsNextCursor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CounterpartyAnalysis? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && UnavailableReason.ValueEquals(other.UnavailableReason)
            && SnapshotId.ValueEquals(other.SnapshotId)
            && AnalysisId.ValueEquals(other.AnalysisId)
            && ExecutionCount.ValueEquals(other.ExecutionCount)
            && AvailableExecutionCount.ValueEquals(other.AvailableExecutionCount)
            && UnavailableExecutionCount.ValueEquals(other.UnavailableExecutionCount)
            && Executions.ValueEquals(other.Executions)
            && ExecutionsNextCursor.ValueEquals(other.ExecutionsNextCursor)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(UnavailableReason);
        hash.AddValue(SnapshotId);
        hash.AddValue(AnalysisId);
        hash.AddValue(ExecutionCount);
        hash.AddValue(AvailableExecutionCount);
        hash.AddValue(UnavailableExecutionCount);
        hash.AddValue(Executions);
        hash.AddValue(ExecutionsNextCursor);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
