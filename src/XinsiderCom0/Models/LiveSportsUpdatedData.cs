using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// <c>live_sports_updated</c> data: one bounded pulse for one live game. A pulse fires when a material field moved since this game's previous delivered pulse (<c>scores</c>, <c>status</c>, <c>period</c>, <c>live</c>, <c>ended</c>), at most once per game per 20 seconds. A <c>live</c> or <c>ended</c> transition is exempt from that interval, and the game clock alone never fires a pulse. Suppressed frames are folded into the next pulse's <c>changed</c>, and its body carries the current state.
/// </summary>
public record LiveSportsUpdatedData
{
    /// <summary>
    /// The Polymarket event slug this game trades under.
    /// </summary>
    [JsonPropertyName("event_slug")]
    public required string EventSlug
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Provider game id, or <c>null</c> when the frame carried none.
    /// </summary>
    [JsonPropertyName("game_id")]
    public required string? GameId { get; init; }

    /// <summary>
    /// League abbreviation, or <c>null</c>.
    /// </summary>
    [JsonPropertyName("league")]
    public required string? League { get; init; }

    /// <summary>
    /// Durable per-game pulse ordinal, increasing by one per delivered pulse. Deliveries are not ordered, so drop a pulse whose version you already saw.
    /// </summary>
    [JsonPropertyName("version")]
    public required int Version { get; init; }

    /// <summary>
    /// Material fields that moved since this game's previous delivered pulse.
    /// </summary>
    [JsonPropertyName("changed")]
    public required IReadOnlyList<Changed> Changed
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Provider frame time, or <c>null</c> when the frame carried none. Never replaced with a local clock.
    /// </summary>
    [JsonPropertyName("observed_at")]
    public required DateTimeOffset? ObservedAt { get; init; }

    /// <summary>
    /// When the pulse was admitted.
    /// </summary>
    [JsonPropertyName("published_at")]
    public required DateTimeOffset PublishedAt { get; init; }

    /// <summary>
    /// Provider status text, or <c>null</c>.
    /// </summary>
    [JsonPropertyName("status")]
    public required string? Status { get; init; }

    /// <summary>
    /// Provider period text ("Q3", "Map 2/3"), or <c>null</c>.
    /// </summary>
    [JsonPropertyName("period")]
    public required string? Period { get; init; }

    /// <summary>
    /// Game clock, or <c>null</c>. Not a material field: it never fires a pulse on its own.
    /// </summary>
    [JsonPropertyName("clock")]
    public required string? Clock { get; init; }

    /// <summary>
    /// Provider live flag, or <c>null</c> when the frame carried none.
    /// </summary>
    [JsonPropertyName("live")]
    public required bool? Live { get; init; }

    /// <summary>
    /// Whether the provider has marked this game final.
    /// </summary>
    [JsonPropertyName("ended")]
    public required bool Ended { get; init; }

    /// <summary>
    /// Per-side scores, one line per team.
    /// </summary>
    [JsonPropertyName("scores")]
    public required IReadOnlyList<LiveSportsScoreEntry> Scores
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Esports <c>BoN</c> series token, or <c>null</c> on every other sport.
    /// </summary>
    [JsonPropertyName("series_format")]
    public required string? SeriesFormat { get; init; }

    /// <summary>
    /// Public game page. Re-read it after a gap instead of replaying pulses.
    /// </summary>
    [JsonPropertyName("snapshot_url")]
    public required string SnapshotUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LiveSportsUpdatedData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventSlug.ValueEquals(other.EventSlug)
            && GameId.ValueEquals(other.GameId)
            && League.ValueEquals(other.League)
            && Version.ValueEquals(other.Version)
            && Changed.ValueEquals(other.Changed)
            && ObservedAt.ValueEquals(other.ObservedAt)
            && PublishedAt.ValueEquals(other.PublishedAt)
            && Status.ValueEquals(other.Status)
            && Period.ValueEquals(other.Period)
            && Clock.ValueEquals(other.Clock)
            && Live.ValueEquals(other.Live)
            && Ended.ValueEquals(other.Ended)
            && Scores.ValueEquals(other.Scores)
            && SeriesFormat.ValueEquals(other.SeriesFormat)
            && SnapshotUrl.ValueEquals(other.SnapshotUrl)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventSlug);
        hash.AddValue(GameId);
        hash.AddValue(League);
        hash.AddValue(Version);
        hash.AddValue(Changed);
        hash.AddValue(ObservedAt);
        hash.AddValue(PublishedAt);
        hash.AddValue(Status);
        hash.AddValue(Period);
        hash.AddValue(Clock);
        hash.AddValue(Live);
        hash.AddValue(Ended);
        hash.AddValue(Scores);
        hash.AddValue(SeriesFormat);
        hash.AddValue(SnapshotUrl);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
