using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Models;

/// <summary>
/// One PUBLISHED same-day pick whose holder proof is not readable yet: its stable slot rank, the release and kickoff instants, and the instant before which a retry cannot succeed. Every item in <c>picks</c> carries its full required shape, so a pick that cannot meet it is listed here instead of being served with missing fields or a synthetic zero.
/// </summary>
public record ProofPendingPickSlot
{
    /// <summary>
    /// Deprecated compatibility daily release slot; use pick_id for identity and publication_order for scheduling.
    /// </summary>
    [JsonPropertyName("pick_rank")]
    [Minimum(1)]
    [Maximum(30)]
    public required int PickRank { get; init; }

    /// <summary>
    /// The pick's stored release instant.
    /// </summary>
    [JsonPropertyName("release_at")]
    public required DateTimeOffset ReleaseAt { get; init; }

    /// <summary>
    /// The backed game's frozen kickoff instant; absent for a legacy row without one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kickoff")]
    public DateTimeOffset? Kickoff { get; init; }

    /// <summary>
    /// Recommended next read: 30 seconds ahead while pre-game proof is warming, one hour ahead for a post-kickoff pending legacy row that only settlement can make readable. Schedule against it instead of polling.
    /// </summary>
    [JsonPropertyName("retry_at")]
    public required DateTimeOffset RetryAt { get; init; }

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
