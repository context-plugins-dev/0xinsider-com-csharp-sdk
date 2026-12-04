using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// An unresolved published pick. Carries only date, rank, hash, algorithm, seal instant and permalink. Kickoff and game identity are withheld; seal time remains public commitment provenance.
/// </summary>
public record PickOfTheDayLedgerSealedEntry
{
    [JsonPropertyName("state")]
    public string State { get; } = "sealed";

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
