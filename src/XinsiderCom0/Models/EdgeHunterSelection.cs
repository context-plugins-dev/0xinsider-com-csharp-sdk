using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Normalized requested selection axes. Only requested axes appear; omitted for unselected defaults. Arrays are nonempty, sorted and deduplicated. OR within an axis, AND across axes.
/// </summary>
public record EdgeHunterSelection
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kind")]
    public KindSports? Kind { get; init; }

    /// <summary>
    /// Resolved legacy canonical bucket or non_sport for an unmappable category.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public string? Category { get; init; }

    /// <summary>
    /// Canonical sport buckets, including Esports and Table Tennis, matched case-insensitively. Unknown names and league aliases such as NFL are rejected in sports; use category for legacy bucket aliases or leagues for exact league selection. Omission covers every sport admitted by the selected view.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sports")]
    [MinLength(1)]
    [MaxLength(100)]
    public IReadOnlyList<string>? Sports { get; init; }

    /// <summary>
    /// Normalized machine/provider league identities, such as nfl, cfb, nba, epl, cs2, lol, dota2 or valorant. Known wire/tag aliases normalize; other provider keys match exact lowercase identity. This is separate from category: category=NFL selects Football, while leagues=nfl selects NFL only. Read market_context.league for authoritative values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("leagues")]
    [MinLength(1)]
    [MaxLength(100)]
    public IReadOnlyList<string>? Leagues { get; init; }

    /// <summary>
    /// Exact provider sports_market_type values. This is an open provider taxonomy, distinct from exact market IDs. Read market_context.market_type; missing selected metadata excludes the row.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_types")]
    [MinLength(1)]
    [MaxLength(100)]
    public IReadOnlyList<string>? MarketTypes { get; init; }

    /// <summary>
    /// Exact market selections. Raw provider condition IDs and the existing mkt_-prefixed aliases normalize to raw IDs. Unknown well-formed IDs return an empty result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("condition_ids")]
    [MinLength(1)]
    [MaxLength(100)]
    public IReadOnlyList<string>? ConditionIds { get; init; }

    /// <summary>
    /// Exact provider event slugs. Use event_slug returned on the row; no title or slug-prefix guessing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("event_slugs")]
    [MinLength(1)]
    [MaxLength(100)]
    public IReadOnlyList<string>? EventSlugs { get; init; }

    /// <summary>
    /// Exact provider series slugs. Read market_context.series_slug; a missing selected series excludes the row.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("series_slugs")]
    [MinLength(1)]
    [MaxLength(100)]
    public IReadOnlyList<string>? SeriesSlugs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EdgeHunterSelection? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Kind.ValueEquals(other.Kind)
            && Category.ValueEquals(other.Category)
            && Sports.ValueEquals(other.Sports)
            && Leagues.ValueEquals(other.Leagues)
            && MarketTypes.ValueEquals(other.MarketTypes)
            && ConditionIds.ValueEquals(other.ConditionIds)
            && EventSlugs.ValueEquals(other.EventSlugs)
            && SeriesSlugs.ValueEquals(other.SeriesSlugs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Kind);
        hash.AddValue(Category);
        hash.AddValue(Sports);
        hash.AddValue(Leagues);
        hash.AddValue(MarketTypes);
        hash.AddValue(ConditionIds);
        hash.AddValue(EventSlugs);
        hash.AddValue(SeriesSlugs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
