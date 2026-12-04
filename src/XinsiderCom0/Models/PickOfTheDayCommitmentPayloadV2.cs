using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Version 2 rank-free canonical payload: sorted nine keys, unchanged string escaping, exact decimal text and whole-second UTC kickoff. pick_id is decimal text; version is JSON integer 2.
/// </summary>
public record PickOfTheDayCommitmentPayloadV2
{
    /// <summary>
    /// Frozen pre-game price of the backed side, 0..1, as the plain decimal text of the stored NUMERIC at full stored precision, trailing zeros included. A string, never a number: a float round-trip would change the bytes and break the hash. Deliberately not normalized -- 0.545000 stays "0.545000".
    /// </summary>
    [JsonPropertyName("backed_price")]
    public required string BackedPrice
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Provider condition id of the backed market.
    /// </summary>
    [JsonPropertyName("condition_id")]
    public required string ConditionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Frozen provider kickoff, whole seconds, UTC, literal Z. Fixed precision, never a shortest-lossless rendering.
    /// </summary>
    [JsonPropertyName("kickoff")]
    public required DateTimeOffset Kickoff { get; init; }

    /// <summary>
    /// ET product day (YYYY-MM-DD).
    /// </summary>
    [JsonPropertyName("pick_date")]
    public required DateTimeOffset PickDate { get; init; }

    /// <summary>
    /// Index of the backed outcome within the market.
    /// </summary>
    [JsonPropertyName("pick_outcome_index")]
    public required PickOutcomeIndex PickOutcomeIndex
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Frozen display label of the backed outcome.
    /// </summary>
    [JsonPropertyName("pick_outcome_label")]
    public required string PickOutcomeLabel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Provider platform. Always polymarket.
    /// </summary>
    [JsonPropertyName("platform")]
    public string Platform { get; } = "polymarket";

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

    [JsonPropertyName("version")]
    public int Version { get; } = 2;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
