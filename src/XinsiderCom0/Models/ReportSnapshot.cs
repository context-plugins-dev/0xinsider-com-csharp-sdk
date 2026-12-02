using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record ReportSnapshot
{
    [JsonPropertyName("kind")]
    public required Kind0XinsiderComReportsApi Kind { get; init; }

    [JsonPropertyName("generated_at")]
    public required DateTimeOffset GeneratedAt { get; init; }

    [JsonPropertyName("source_range")]
    public required ReportSourceRange SourceRange { get; init; }

    [JsonPropertyName("snapshot")]
    public required SnapshotState Snapshot { get; init; }

    [JsonPropertyName("completeness")]
    public required SnapshotCompleteness Completeness { get; init; }

    [JsonPropertyName("reconciliation")]
    public required ReportReconciliation Reconciliation { get; init; }

    [JsonPropertyName("report")]
    public required ReportPayload Report { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
