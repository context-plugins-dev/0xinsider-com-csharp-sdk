using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Optional current-game tennis facts from API-Tennis, aligned with live_score.scores display order. These facts have their own revision and expiry; Polymarket remains the source of sets, match status, period, and the outer live-score revision. New observations require corroborated identity, current set/games, and live state. Where Polymarket publishes no score (tennis doubles, whose live_score reads one 0-0 set throughout), the group binds on both pairs' names, the tour, the date and API-Tennis's live flag, and carries set_games, the provider's set score for the match. Cached responses and replayed frames may still carry expired facts, so clients must enforce expires_at.
/// </summary>
public record TennisPoints
{
    [JsonPropertyName("source")]
    public string Source { get; } = "api_tennis";

    /// <summary>
    /// API-Tennis match ID. This is not a Polymarket market or event ID.
    /// </summary>
    [JsonPropertyName("match_key")]
    public required int MatchKey { get; init; }

    /// <summary>
    /// API-Tennis player IDs in the same first/second order as live_score.scores. These are not Polymarket team IDs.
    /// </summary>
    [JsonPropertyName("player_keys")]
    [MinLength(2)]
    [MaxLength(2)]
    public required IReadOnlyList<int> PlayerKeys
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Current-game point values in first/second order. Read strings, including A for advantage and numeric tiebreak points. Missing points are not zero.
    /// </summary>
    [JsonPropertyName("points")]
    [MinLength(2)]
    [MaxLength(2)]
    public required IReadOnlyList<string> Points
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The serving player in live_score.scores display order. Omitted when API-Tennis does not identify the server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serving_side")]
    public ServingSide? ServingSide { get; init; }

    /// <summary>
    /// Orders only the tennis_points group for the same match. Never compare this with live_score.source_revision.
    /// </summary>
    [JsonPropertyName("source_revision")]
    [Minimum(1)]
    public required int SourceRevision { get; init; }

    /// <summary>
    /// When 0xinsider observed these API-Tennis facts. This is not a timestamp from the court.
    /// </summary>
    [JsonPropertyName("observed_at")]
    public required DateTimeOffset ObservedAt { get; init; }

    /// <summary>
    /// Stop displaying the point group at this instant, even if the enclosing score remains fresh. The group expires 30 seconds after observed_at.
    /// </summary>
    [JsonPropertyName("expires_at")]
    public required DateTimeOffset ExpiresAt { get; init; }

    /// <summary>
    /// Current set number. Display points only while this matches the enclosing scoreboard, unless set_games is present.
    /// </summary>
    [JsonPropertyName("set_number")]
    [Minimum(1)]
    public required int SetNumber { get; init; }

    /// <summary>
    /// Current-set games in first/second order. Display points only while these match the enclosing scoreboard, unless set_games is present.
    /// </summary>
    [JsonPropertyName("games")]
    [MinLength(2)]
    [MaxLength(2)]
    public required IReadOnlyList<int> Games
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// API-Tennis games in every listed set, first set first, each in first/second order. Present only when Polymarket publishes no score for the match (tennis doubles): display these as the set score, and discard the group once live_score carries a nonzero game. A deciding match tie-break is listed as games, for example 9-5. Omitted for every other match.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("set_games")]
    public IReadOnlyList<IReadOnlyList<int>>? SetGames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TennisPoints? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Source.ValueEquals(other.Source)
            && MatchKey.ValueEquals(other.MatchKey)
            && PlayerKeys.ValueEquals(other.PlayerKeys)
            && Points.ValueEquals(other.Points)
            && ServingSide.ValueEquals(other.ServingSide)
            && SourceRevision.ValueEquals(other.SourceRevision)
            && ObservedAt.ValueEquals(other.ObservedAt)
            && ExpiresAt.ValueEquals(other.ExpiresAt)
            && SetNumber.ValueEquals(other.SetNumber)
            && Games.ValueEquals(other.Games)
            && SetGames.ValueEquals(other.SetGames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Source);
        hash.AddValue(MatchKey);
        hash.AddValue(PlayerKeys);
        hash.AddValue(Points);
        hash.AddValue(ServingSide);
        hash.AddValue(SourceRevision);
        hash.AddValue(ObservedAt);
        hash.AddValue(ExpiresAt);
        hash.AddValue(SetNumber);
        hash.AddValue(Games);
        hash.AddValue(SetGames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
