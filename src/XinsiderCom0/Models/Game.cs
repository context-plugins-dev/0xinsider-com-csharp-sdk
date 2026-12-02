using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// One sports or esports game: both sides, its schedule, provider status, linked Polymarket markets and their available provider moneyline price states. Assembled from the same provider-first live and upcoming projections the site's boards use, with no request-time provider fan-out.
/// </summary>
public record Game
{
    [JsonPropertyName("object")]
    public string Object { get; } = "game";

    /// <summary>
    /// The game's identity, for example mlb-mil-cin-2026-06-22. The same key the live_sports_updated webhook pulse carries and the same key /api/v1/games/{event_slug} takes.
    /// </summary>
    [JsonPropertyName("event_slug")]
    public required string EventSlug { get; init; }

    /// <summary>
    /// The provider's Gamma gameId, as a string. Omitted when the canonical owner has no single value for this slug: the provider stamps one gameId across an event's derivative siblings, so an ambiguous read is reported as unknown rather than guessed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("game_id")]
    public string? GameId { get; init; }

    /// <summary>
    /// The canonical sport bucket, for example Soccer or Table Tennis. Omitted when neither the board scope nor the provider category names one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sport")]
    public string? Sport { get; init; }

    /// <summary>
    /// The league tag, for example nfl or epl. Omitted for a sport served as one whole bucket with no league scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("league")]
    public string? League { get; init; }

    /// <summary>
    /// The provider's event title. Omitted when the provider sent none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// Kickoff in UTC, as the provider supplied it. Omitted when the provider published none; coverage.schedule then reads unavailable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduled_at")]
    public DateTimeOffset? ScheduledAt { get; init; }

    /// <summary>
    /// Where the game is in its own life, as the provider reports it. A postponement, a cancellation and a suspension each keep their own state, so a client can tell a game that will be played later from one that never will be.
    /// </summary>
    [JsonPropertyName("status")]
    public required GameStatus Status { get; init; }

    /// <summary>
    /// Both sides, in the provider's own order. For a team league the provider lists the home side first. Empty when the provider identified neither side.
    /// </summary>
    [JsonPropertyName("competitors")]
    public required IReadOnlyList<GameCompetitor> Competitors { get; init; }

    /// <summary>
    /// The esports series length, for example Bo3. Omitted for everything else.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("series_format")]
    public string? SeriesFormat { get; init; }

    /// <summary>
    /// Whether this read includes a market classified as paying on a draw, including soccer's independent 1X2 draw leg. Read this instead of assuming a two-outcome moneyline.
    /// </summary>
    [JsonPropertyName("draw_offered")]
    public required bool DrawOffered { get; init; }

    /// <summary>
    /// Every market this read linked to the game, ordered by condition_id.
    /// </summary>
    [JsonPropertyName("markets")]
    public required IReadOnlyList<GameMarket> Markets { get; init; }

    /// <summary>
    /// How current this game's facts are. Independent per source: the board half that produced the game, and the live-score frame that produced its scores.
    /// </summary>
    [JsonPropertyName("freshness")]
    public required GameFreshness Freshness { get; init; }

    /// <summary>
    /// What this game's read actually supplied, so a client branches on coverage instead of on a missing key.
    /// </summary>
    [JsonPropertyName("coverage")]
    public required GameCoverage Coverage { get; init; }

    /// <summary>
    /// The game's page on 0xinsider.
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
