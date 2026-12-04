using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Models;

/// <summary>
/// An entitled same-day slot with a future scheduled release: stable identity and backend-owned release/kickoff instants. It leaves this list at its release instant; an unpublished slot is never a delayed recommendation. No matchup, category, platform, side, price, or holder fields appear before release. Unauthorized scheduled ranks appear only in locked_picks.
/// </summary>
public record ScheduledPickSlot
{
    /// <summary>
    /// Deprecated compatibility daily release slot; use pick_id for identity and publication_order for scheduling.
    /// </summary>
    [JsonPropertyName("pick_rank")]
    [Minimum(1)]
    [Maximum(30)]
    public required int PickRank { get; init; }

    /// <summary>
    /// The slot's future release instant. Remove this preview at that instant and read again for published picks; a scheduled slot does not guarantee publication.
    /// </summary>
    [JsonPropertyName("release_at")]
    public required DateTimeOffset ReleaseAt { get; init; }

    /// <summary>
    /// The backed game's current kickoff instant.
    /// </summary>
    [JsonPropertyName("kickoff")]
    public required DateTimeOffset Kickoff { get; init; }

    /// <summary>
    /// Stable pick row identity as decimal text. Never use a quality rank as identity.
    /// </summary>
    [JsonPropertyName("pick_id")]
    [RegularExpression("^[1-9][0-9]*$")]
    public required string PickId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Compatibility release slot. No quality claim; historic scheduling order is retained.
    /// </summary>
    [JsonPropertyName("publication_order")]
    public required int PublicationOrder { get; init; }

    /// <summary>
    /// Viewer-independent free selection designation. New rows store it explicitly; historic null storage uses the original free slot.
    /// </summary>
    [JsonPropertyName("is_free_selection")]
    public required bool IsFreeSelection { get; init; }

    /// <summary>
    /// Deprecated (#24157): always null. No replacement lineage was ever recorded in this field; the key stays so existing V1 clients keep parsing. Identify a pick by pick_id.
    /// </summary>
    [JsonPropertyName("supersedes_pick_id")]
    [RegularExpression("^[1-9][0-9]*$")]
    public required string? SupersedesPickId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
