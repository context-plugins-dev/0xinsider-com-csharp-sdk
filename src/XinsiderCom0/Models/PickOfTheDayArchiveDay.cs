using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record PickOfTheDayArchiveDay
{
    /// <summary>
    /// The product day (YYYY-MM-DD).
    /// </summary>
    [JsonPropertyName("date")]
    public required DateTimeOffset Date { get; init; }

    /// <summary>
    /// Published picks on the day: wins + losses + void + pending.
    /// </summary>
    [JsonPropertyName("picks")]
    [Minimum(1)]
    public required int Picks { get; init; }

    /// <summary>
    /// Picks on the day that resolved as a win, counted by the same pass as hit_rate.wins, so the day entries sum to the headline record.
    /// </summary>
    [JsonPropertyName("wins")]
    [Minimum(0)]
    public required int Wins { get; init; }

    /// <summary>
    /// Picks on the day that resolved as a loss, counted by the same pass as hit_rate.losses.
    /// </summary>
    [JsonPropertyName("losses")]
    [Minimum(0)]
    public required int Losses { get; init; }

    /// <summary>
    /// Picks on the day that resolved void: the market settled with no winner, or the game was suspended or postponed and not completed within 72 hours of kickoff. A void is neither a win nor a loss and is not staked, so it enters no money figure.
    /// </summary>
    [JsonPropertyName("void")]
    [Minimum(0)]
    public required int Void { get; init; }

    /// <summary>
    /// Picks on the day not yet resolved. A day whose picks are all pending is a real 0-0 day with pending &gt; 0, not a missing record.
    /// </summary>
    [JsonPropertyName("pending")]
    [Minimum(0)]
    public required int Pending { get; init; }

    /// <summary>
    /// Net units over the day's visible, valued, staked (win or loss) picks: the same population staked_usd runs over. Omitted when the day has not scored -- every pick still pending or void, or a price-gated current row -- which is not the same as a real 0.0 day.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unit_score")]
    public double? UnitScore { get; init; }

    /// <summary>
    /// unit_score pre-formatted as signed units to two decimals (for example +1.24u or -2.00u), by the same formatter the per-pick unit_score_display and hit_rate.unit_score_display use. Present exactly when unit_score is; unit_score is the source value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unit_score_display")]
    public string? UnitScoreDisplay { get; init; }

    /// <summary>
    /// win when every decided pick on the day won, loss when every one lost, over at least three decided (win or loss) picks with nothing pending. Omitted for every other day. A void is not a result: it neither lifts a day over the floor nor spoils a sweep.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sweep")]
    public Sweep? Sweep { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
