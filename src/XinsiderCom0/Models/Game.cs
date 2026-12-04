using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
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
    public required string EventSlug
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    public required GameStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Both sides, in the provider's own order. For a team league the provider lists the home side first. Empty when the provider identified neither side.
    /// </summary>
    [JsonPropertyName("competitors")]
    public required IReadOnlyList<GameCompetitor> Competitors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    public required IReadOnlyList<GameMarket> Markets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How current this game's facts are. Independent per source: the board half that produced the game, and the live-score frame that produced its scores.
    /// </summary>
    [JsonPropertyName("freshness")]
    public required GameFreshness Freshness
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// What this game's read actually supplied, so a client branches on coverage instead of on a missing key.
    /// </summary>
    [JsonPropertyName("coverage")]
    public required GameCoverage Coverage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The game's page on 0xinsider.
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Game? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && EventSlug.ValueEquals(other.EventSlug)
            && GameId.ValueEquals(other.GameId)
            && Sport.ValueEquals(other.Sport)
            && League.ValueEquals(other.League)
            && Title.ValueEquals(other.Title)
            && ScheduledAt.ValueEquals(other.ScheduledAt)
            && Status.ValueEquals(other.Status)
            && Competitors.ValueEquals(other.Competitors)
            && SeriesFormat.ValueEquals(other.SeriesFormat)
            && DrawOffered.ValueEquals(other.DrawOffered)
            && Markets.ValueEquals(other.Markets)
            && Freshness.ValueEquals(other.Freshness)
            && Coverage.ValueEquals(other.Coverage)
            && Url.ValueEquals(other.Url)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(EventSlug);
        hash.AddValue(GameId);
        hash.AddValue(Sport);
        hash.AddValue(League);
        hash.AddValue(Title);
        hash.AddValue(ScheduledAt);
        hash.AddValue(Status);
        hash.AddValue(Competitors);
        hash.AddValue(SeriesFormat);
        hash.AddValue(DrawOffered);
        hash.AddValue(Markets);
        hash.AddValue(Freshness);
        hash.AddValue(Coverage);
        hash.AddValue(Url);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
