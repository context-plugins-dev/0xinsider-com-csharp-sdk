using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// A single sports team or competitor in a Pick of the Day market's sports context. Identity and score fields are provider-owned and nullable. The structured score fields (<c>sets</c>, <c>format</c>, <c>sets_won</c>) and the tennis fields (<c>headshot</c>, <c>headshot_revision</c>, <c>tour</c>) are backend-owned and are OMITTED rather than null when they do not apply, so a consumer must treat an absent key and a null the same way.
/// </summary>
public record PickSportsTeam
{
    /// <summary>
    /// Team display label as it appears on the market outcome (e.g. "Portugal").
    /// </summary>
    [JsonPropertyName("label")]
    public required string? Label { get; init; }

    /// <summary>
    /// Abbreviated team label (e.g. "POR").
    /// </summary>
    [JsonPropertyName("short_label")]
    public required string? ShortLabel { get; init; }

    /// <summary>
    /// The name to show for this team or competitor, the same on every surface (e.g. "UCF Knights", "Oklahoma City Thunder", "Portugal"). <c>label</c> keeps the market outcome's own spelling.
    /// </summary>
    [JsonPropertyName("full_name")]
    public required string? FullName { get; init; }

    /// <summary>
    /// Provider team identifier (Polymarket /teams id).
    /// </summary>
    [JsonPropertyName("provider_id")]
    public required int? ProviderId { get; init; }

    /// <summary>
    /// Team crest or flag URL. Official NFL (32), WNBA (15), NBA (30), NHL (32), and MLB (30) club crests use same-origin relative paths (<c>/api/sports/team-logos/{league}/{abbr}.svg?v=&lt;content hash&gt;</c>); resolve relative URLs against the API origin. Vendored soccer club crests use the same path with <c>.png</c>. National teams in the registered national-team competitions use the same path with <c>.svg</c>: the official national flag, drawn whole at its own aspect. Other teams use provider artwork, including country flags for tennis players. Novelty rows, and national-team rows that are not exactly one country, retain provider artwork.
    /// </summary>
    [JsonPropertyName("logo")]
    public required string? Logo { get; init; }

    /// <summary>
    /// True when artwork measurements show that the team mark needs a light plate on a dark background. Vendored crest verdicts are tied to the exact asset bytes; provider artwork is measured by the teams sync. Always sent; false when no current measurement marks the logo dark.
    /// </summary>
    [JsonPropertyName("logo_mark_dark")]
    public required bool LogoMarkDark { get; init; }

    /// <summary>
    /// Team brand color as a hex string (provider-owned).
    /// </summary>
    [JsonPropertyName("color")]
    public required string? Color { get; init; }

    /// <summary>
    /// Win-loss record as a display string (e.g. "12-4").
    /// </summary>
    [JsonPropertyName("record")]
    public required string? Record { get; init; }

    /// <summary>
    /// Live or final score as a display string when the game is in play or settled.
    /// </summary>
    [JsonPropertyName("score")]
    public required string? Score { get; init; }

    /// <summary>
    /// Tennis player headshot URL, served same-origin. Present only for a tennis competitor the headshot resolver matched; absent for team sports and for unmatched players, where <c>logo</c> stays the fallback.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headshot")]
    public string? Headshot { get; init; }

    /// <summary>
    /// Tennis tour this competitor belongs to. Present for every tennis entry whether or not <c>headshot</c> resolved, so a consumer can tell a tennis player with no photo from a non-tennis team. Absent for every other sport. Only <c>atp</c> and <c>wta</c> name a gender; the ITF World Tennis Tour runs men's and women's events and the provider does not say which, so <c>itf</c> means tennis with gender unknown.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tour")]
    public Tour? Tour { get; init; }

    /// <summary>
    /// Per-set score cells for this side, in set order. Backend-owned: render these rather than parsing <c>score</c>. Omitted entirely when the provider score is not a structured multi-set match or could not be parsed, so an absent array and an empty one carry the same meaning.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sets")]
    public IReadOnlyList<ScoreCell>? Sets { get; init; }

    /// <summary>
    /// Shape the provider score string was parsed into. <c>two_side</c> is one aggregate per side (basketball <c>105-98</c>), <c>multi_set</c> is per-set columns (tennis <c>6-7(5-7), 6-0, 1-0</c>), <c>esports_series</c> is a maps/sets/format triplet (<c>000-000|2-0|Bo3</c>). Omitted when the score could not be parsed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("format")]
    public ScoreFormat? Format { get; init; }

    /// <summary>
    /// Completed sets won by this side. Present only when both sides expose the same set columns, so a partially parsed scoreline reports no tally rather than a misleading one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sets_won")]
    public int? SetsWon { get; init; }

    /// <summary>
    /// Optional monotonic photo revision for this tennis player, independent of the sports score revision. Legacy stored photos start at zero. Successful new or changed image bytes advance it; source checks and attribution changes do not. Compare only for the same tour and provider_id: a higher revision replaces the portrait, an equal revision may fill a missing portrait, and a lower revision must not replace a newer one. Absent when no photo resolved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headshot_revision")]
    [Minimum(0)]
    public long? HeadshotRevision { get; init; }

    /// <summary>
    /// Optional latest retrieved ATP/WTA singles rank for this player. Absent for unranked, ambiguous, doubles, expired, or unavailable identities. This is not rank at match time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ranking")]
    public TennisRanking? Ranking { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PickSportsTeam? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Label.ValueEquals(other.Label)
            && ShortLabel.ValueEquals(other.ShortLabel)
            && FullName.ValueEquals(other.FullName)
            && ProviderId.ValueEquals(other.ProviderId)
            && Logo.ValueEquals(other.Logo)
            && LogoMarkDark.ValueEquals(other.LogoMarkDark)
            && Color.ValueEquals(other.Color)
            && Record.ValueEquals(other.Record)
            && Score.ValueEquals(other.Score)
            && Headshot.ValueEquals(other.Headshot)
            && Tour.ValueEquals(other.Tour)
            && Sets.ValueEquals(other.Sets)
            && Format.ValueEquals(other.Format)
            && SetsWon.ValueEquals(other.SetsWon)
            && HeadshotRevision.ValueEquals(other.HeadshotRevision)
            && Ranking.ValueEquals(other.Ranking)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Label);
        hash.AddValue(ShortLabel);
        hash.AddValue(FullName);
        hash.AddValue(ProviderId);
        hash.AddValue(Logo);
        hash.AddValue(LogoMarkDark);
        hash.AddValue(Color);
        hash.AddValue(Record);
        hash.AddValue(Score);
        hash.AddValue(Headshot);
        hash.AddValue(Tour);
        hash.AddValue(Sets);
        hash.AddValue(Format);
        hash.AddValue(SetsWon);
        hash.AddValue(HeadshotRevision);
        hash.AddValue(Ranking);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
