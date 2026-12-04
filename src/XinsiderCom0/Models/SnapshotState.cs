using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record SnapshotState
{
    /// <summary>
    /// Immutable content version for a durable report identity; 0 for an ephemeral explicit weekly from/to range.
    /// </summary>
    [JsonPropertyName("version")]
    public required long Version { get; init; }

    /// <summary>
    /// durable for canonical daily, ISO-week, and monthly snapshot identities; ephemeral for explicit weekly from/to ranges, which are recomputed within a bounded 31-day window and never persisted.
    /// </summary>
    [JsonPropertyName("storage")]
    public required Storage Storage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// final only for a body whose source read started at or after final_after (the UTC close of the range plus the whale-trade ingestion budget). rolling for a live range and for a closed range still inside that budget: such a body refreshes every five minutes, is rebuilt once after final_after, and is then frozen. Before 2026-09-22 a closed range read final from the calendar alone, even for a body built before the range ended (#16225).
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusSnapshotState Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("generated_at")]
    public required DateTimeOffset GeneratedAt { get; init; }

    /// <summary>
    /// For a rolling body, the UTC date on which a final body can first be built (the date of final_after); null once final.
    /// </summary>
    [JsonPropertyName("mutable_until")]
    public required DateTimeOffset? MutableUntil { get; init; }

    /// <summary>
    /// Whether the source range has ended on the UTC calendar. Closing is not finality: a closed range is rolling until final_after.
    /// </summary>
    [JsonPropertyName("period_closed")]
    public required bool PeriodClosed { get; init; }

    /// <summary>
    /// The instant a source read must start at or after to produce a final body: the range's UTC close plus 7,530 s, the whale-trade ingestion budget (p95 block lag gate plus the projection retry budget).
    /// </summary>
    [JsonPropertyName("final_after")]
    public required DateTimeOffset FinalAfter { get; init; }

    /// <summary>
    /// When this body's source read started, the clock finality is judged on. null for a body stored before that clock was recorded.
    /// </summary>
    [JsonPropertyName("source_read_started_at")]
    public required DateTimeOffset? SourceReadStartedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
