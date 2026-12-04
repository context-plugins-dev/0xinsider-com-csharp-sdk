using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// A pick without a commitment, retained so the record cannot omit unprovable entries. Unresolved entries omit game identity; once resolved, matchup, category and payload become public. Existing opened canonical payload bytes and hashes are unchanged.
/// </summary>
public record PickOfTheDayLedgerUncommittedEntry
{
    [JsonPropertyName("state")]
    public string State { get; } = "uncommitted";

    /// <summary>
    /// ET product day the pick belongs to (YYYY-MM-DD).
    /// </summary>
    [JsonPropertyName("pick_date")]
    public required DateTimeOffset PickDate { get; init; }

    /// <summary>
    /// Deprecated compatibility daily release slot; use pick_id for identity and publication_order for scheduling.
    /// </summary>
    [JsonPropertyName("pick_rank")]
    public required int PickRank { get; init; }

    /// <summary>
    /// Always true: this pick has no commitment and never will.
    /// </summary>
    [JsonPropertyName("pre_commitment")]
    public bool PreCommitment { get; } = true;

    /// <summary>
    /// How the pick settled, or pending.
    /// </summary>
    [JsonPropertyName("outcome")]
    public required OutcomePickOfTheDayLedgerUncommittedEntry Outcome
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Omitted while the pick is pending; once it settles, why the site withdrew it from its track record, or null when the pick counts. provider_game_cancelled: Polymarket marked the game Cancelled while the pick was pending. published_after_kickoff: the pick was published at or after its game started, including a suspended match that resumed later, so it was never a pre-game pick; this can be set after the pick settled. A withdrawn pick stays here with its real outcome, but the site's record leaves it out of every count and money figure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("withdrawal_reason")]
    public WithdrawalReason? WithdrawalReason { get; init; }

    /// <summary>
    /// Frozen matchup, for a reader.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchup")]
    public string? Matchup { get; init; }

    /// <summary>
    /// Frozen canonical sport bucket (for example Basketball or MMA), not the exact public league identity; the archive owns that.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public string? Category { get; init; }

    /// <summary>
    /// When outcome was LAST written to a settled value, or null when that instant is unknown. It moves with a corrected market re-mapping an already-settled pick, while commitment_hash stays untouched -- which is how a mirror that keeps history sees a correction.
    /// </summary>
    [JsonPropertyName("resolved_at")]
    public required DateTimeOffset? ResolvedAt { get; init; }

    /// <summary>
    /// The pick's market, side and price once it has settled; null while it is pending, and null for a settled pick whose stored row lacks one of these columns. Not hashed: nothing was committed over these values, which is what pre_commitment: true says.
    /// </summary>
    [JsonPropertyName("payload")]
    public required PickOfTheDayUncommittedPayload? Payload { get; init; }

    /// <summary>
    /// The pick's stable public page, <c>https://0xinsider.com/pick-of-the-day/picks/{pick_id}</c>.
    /// </summary>
    [JsonPropertyName("permalink")]
    [Format(FormatKind.Uri)]
    public required string Permalink
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
