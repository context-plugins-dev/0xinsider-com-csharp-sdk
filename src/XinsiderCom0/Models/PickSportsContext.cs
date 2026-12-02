using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Provider-first sports context for a Pick of the Day market: team crests, league branding, and live score. Each team <c>logo</c> is a registered club crest or national flag as a same-origin path where one exists, and provider artwork otherwise.
/// </summary>
public record PickSportsContext
{
    /// <summary>
    /// League or competition display name (e.g. "Premier League").
    /// </summary>
    [JsonPropertyName("league_name")]
    public required string? LeagueName { get; init; }

    /// <summary>
    /// Provider-owned event taxonomy from Gamma eventMetadata, joined in league · serie · tournament order with blanks and case-insensitive duplicates removed. A tennis qualifying match ends in ", Qualification", including an ATP Challenger qualifying match, which Gamma marks only in eventMetadata.tennisFixtureSource. Separate from league_name; omitted when the provider does not supply the metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("competition_label")]
    public string? CompetitionLabel { get; init; }

    /// <summary>
    /// League logo URL (provider-owned).
    /// </summary>
    [JsonPropertyName("league_logo")]
    public required string? LeagueLogo { get; init; }

    /// <summary>
    /// The team mapped to the market's YES outcome, or the parent-event home/first team when event_matchup is true.
    /// </summary>
    [JsonPropertyName("yes_team")]
    public required PickSportsTeam? YesTeam { get; init; }

    /// <summary>
    /// The team mapped to the market's NO outcome, or the parent-event away/second team when event_matchup is true.
    /// </summary>
    [JsonPropertyName("no_team")]
    public required PickSportsTeam? NoTeam { get; init; }

    /// <summary>
    /// Provider game identifier (Polymarket Gamma gameId); omitted when the provider supplies none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("game_id")]
    public int? GameId { get; init; }

    /// <summary>
    /// Always present. True when the two teams are the parent-event match identity for a teamless binary leg (e.g. a draw, totals, or prop market), not the market's own outcomes.
    /// </summary>
    [JsonPropertyName("event_matchup")]
    public required bool EventMatchup { get; init; }

    /// <summary>
    /// Present only alongside event_matchup: the event team the binary leg is about (provider group_item_title matched to a matchup team, e.g. Belgium for "Will Belgium win?"), i.e. the winner on a Yes resolution. Omitted for teamless legs (draw, totals, prop).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("event_subject_team")]
    public PickSportsTeam? EventSubjectTeam { get; init; }

    /// <summary>
    /// The two teams as a single whole-game label, joined "&lt;home&gt; – &lt;away&gt;" (en-dash) in provider display order (e.g. "Portugal – Uzbekistan"). Composed server-side from the provider team names (no title/slug parsing). Present when both teams resolve a name; omitted for single-subject, teamless, or non-two-team contexts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchup_title")]
    public string? MatchupTitle { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
