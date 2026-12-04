using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.AnyOf;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// A settled pick whose commitment is open: the nonce plus the exact payload the hash was taken over. Concatenate the payload bytes as received with the decoded nonce and sha256 them to reproduce commitment_hash.
/// </summary>
public record PickOfTheDayLedgerOpenedEntry
{
    [JsonPropertyName("state")]
    public string State { get; } = "opened";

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
    /// sha256(canonical_json(payload) || nonce), lowercase hex, no 0x prefix. Publishable the moment the pick releases: without the nonce it is not invertible.
    /// </summary>
    [JsonPropertyName("commitment_hash")]
    public required string CommitmentHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The 32-byte nonce the hash was taken over, lowercase hex, no 0x prefix. Secret while the pick is live: a pick payload is low entropy, so a published nonce on a live pick would hand out the backed side.
    /// </summary>
    [JsonPropertyName("commitment_nonce")]
    public required string CommitmentNonce
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The construction the hash was taken with, stated in the response so a verifier never has to guess the serialization.
    /// </summary>
    [JsonPropertyName("commitment_algo")]
    public string CommitmentAlgo { get; } = "sha256(canonical_json(payload)||nonce)";

    /// <summary>
    /// When the hash was frozen. Always strictly before kickoff: a pick that reaches kickoff unsealed stays unsealed forever, because a seal written after the game started would be a backdated proof.
    /// </summary>
    [JsonPropertyName("sealed_at")]
    public required DateTimeOffset SealedAt { get; init; }

    /// <summary>
    /// When outcome was LAST written to a settled value, or null when that instant is unknown. It moves with a corrected market re-mapping an already-settled pick, while commitment_hash stays untouched -- which is how a mirror that keeps history sees a correction.
    /// </summary>
    [JsonPropertyName("resolved_at")]
    public required DateTimeOffset? ResolvedAt { get; init; }

    /// <summary>
    /// The frozen provider kickoff in the canonical payload form: whole seconds, UTC, literal Z. This exact string reappears inside payload.kickoff when the pick opens.
    /// </summary>
    [JsonPropertyName("kickoff")]
    public required DateTimeOffset Kickoff { get; init; }

    /// <summary>
    /// Select using the entry commitment_version, never implicit payload shape. All historic v1 hashes remain unchanged.
    /// </summary>
    [JsonPropertyName("payload")]
    public required PickOfTheDayCommitmentPayload Payload
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How the pick settled. Never pending: a pending pick is a sealed entry.
    /// </summary>
    [JsonPropertyName("outcome")]
    public required OutcomePickOfTheDayLedgerOpenedEntry Outcome
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Why the site withdrew this pick from its track record, or null when the pick counts. provider_game_cancelled: Polymarket marked the game Cancelled while the pick was pending. published_after_kickoff: the pick was published at or after its game started, including a suspended match that resumed later, so it was never a pre-game pick; this can be set after the pick settled. A withdrawn pick keeps its commitment and its real outcome here, but the site's record leaves it out of every count and money figure. Not part of the hashed payload, so it never moves commitment_hash.
    /// </summary>
    [JsonPropertyName("withdrawal_reason")]
    public required WithdrawalReasonPickOfTheDayLedgerOpenedEntry? WithdrawalReason { get; init; }

    /// <summary>
    /// Frozen matchup, for a reader.
    /// </summary>
    [JsonPropertyName("matchup")]
    public required string Matchup
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Frozen canonical sport bucket (for example Basketball or MMA), not the exact public league identity; the archive owns that.
    /// </summary>
    [JsonPropertyName("category")]
    public required string Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    /// <summary>
    /// Explicit proof provenance: 1 retains historic eight-field canonical JSON; 2 binds stable pick_id and version without pick_rank.
    /// </summary>
    [JsonPropertyName("commitment_version")]
    public required CommitmentVersion CommitmentVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
