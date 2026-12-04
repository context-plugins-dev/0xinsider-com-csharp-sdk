using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// A settled uncommitted pick's market, side and price. The same eight fields as PickOfTheDayCommitmentPayload, in the same key order, so a settled pick's side and price sit under payload whatever the entry's state. It is NOT a commitment: no hash was taken over it before the game, and it proves nothing about when the pick was made.
/// </summary>
public record PickOfTheDayUncommittedPayload
{
    /// <summary>
    /// Frozen pre-game price of the backed side, 0..1, as the plain decimal text of the stored NUMERIC at full stored precision, trailing zeros included -- rendered exactly as the commitment payload renders it.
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
    /// Frozen provider kickoff, UTC, literal Z; null when no kickoff was frozen. Whole seconds render exactly as the commitment payload does; a sub-second instant keeps its fraction rather than being truncated, since nothing here is hashed.
    /// </summary>
    [JsonPropertyName("kickoff")]
    public required DateTimeOffset? Kickoff { get; init; }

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
    /// 1-based daily slot.
    /// </summary>
    [JsonPropertyName("pick_rank")]
    public required int PickRank { get; init; }

    /// <summary>
    /// Provider platform. Always polymarket.
    /// </summary>
    [JsonPropertyName("platform")]
    public string Platform { get; } = "polymarket";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
