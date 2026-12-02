using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record CounterpartyAnalysis
{
    [JsonPropertyName("status")]
    public required Status2 Status { get; init; }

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
    public required IReadOnlyList<CounterpartyExecution> Executions { get; init; }

    /// <summary>
    /// Stable cursor after the last execution included in the bounded inline page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executions_next_cursor")]
    public string? ExecutionsNextCursor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
