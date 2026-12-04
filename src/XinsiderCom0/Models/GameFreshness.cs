using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// How current this game's facts are. Independent per source: the board half that produced the game, and the live-score frame that produced its scores.
/// </summary>
public record GameFreshness
{
    /// <summary>
    /// Which board half produced this game.
    /// </summary>
    [JsonPropertyName("source")]
    public required Source0XinsiderComGamesApi Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether that half returned a truthful source body for this read.
    /// </summary>
    [JsonPropertyName("source_status")]
    public required SourceStatus SourceStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether that half had a source body at all. not_applicable means the sport has no configured source for that half.
    /// </summary>
    [JsonPropertyName("source_availability")]
    public required SourceAvailability SourceAvailability
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Freshness of the cached source body, never inferred from the response clock or the row count.
    /// </summary>
    [JsonPropertyName("source_freshness")]
    public required SourceFreshness SourceFreshness
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The source body's data vintage. Omitted when the read has no vintage anchor, which is not age zero.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source_observed_at")]
    public DateTimeOffset? SourceObservedAt { get; init; }

    /// <summary>
    /// Age of source_observed_at in seconds, capped at 600. Omitted past the cap or with no anchor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source_age_seconds")]
    public int? SourceAgeSeconds { get; init; }

    /// <summary>
    /// Whether a reader should be told these rows are behind. This applies the half's own servable-age bar (15 s live, 120 s upcoming), which is not the same as source_freshness: a live board whose scores are seconds old reads stale for about half of every publish cycle and is not delayed.
    /// </summary>
    [JsonPropertyName("delayed")]
    public required bool Delayed { get; init; }

    /// <summary>
    /// When this game's live-score frame was observed. Omitted when there is no frame.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scores_observed_at")]
    public DateTimeOffset? ScoresObservedAt { get; init; }

    /// <summary>
    /// The provider's own frame clock. Omitted when the frame carries none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scores_source_at")]
    public DateTimeOffset? ScoresSourceAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
