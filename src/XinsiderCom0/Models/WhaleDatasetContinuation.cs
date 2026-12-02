using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record WhaleDatasetContinuation
{
    [JsonPropertyName("path")]
    public string Path { get; } = "/api/v1/events/feed/since";

    /// <summary>
    /// Opaque commit-safe replay cursor; replay the same condition_id and min_size.
    /// </summary>
    [JsonPropertyName("cursor")]
    public required string Cursor { get; init; }

    /// <summary>
    /// Writer floor included by the replay cursor. It can precede the snapshot horizon to include arrivals after the finite window end.
    /// </summary>
    [JsonPropertyName("from_commit_xid")]
    public required string FromCommitXid { get; init; }

    [JsonPropertyName("condition_id")]
    public required string? ConditionId { get; init; }

    /// <summary>
    /// Normalized USD threshold; pass it to the replay query.
    /// </summary>
    [JsonPropertyName("min_size")]
    public required string? MinSize { get; init; }

    [JsonPropertyName("deduplication_identity")]
    public required string DeduplicationIdentity { get; init; }

    [JsonPropertyName("time_window_applies_to_deltas")]
    public string TimeWindowAppliesToDeltas { get; } = "False";

    [JsonPropertyName("delivery")]
    public required string Delivery { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
