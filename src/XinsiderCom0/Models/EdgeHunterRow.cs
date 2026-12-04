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
/// One full Max row from Edge Hunter. signal is populated on every row this endpoint returns. Identity and quotes preserve provider values; unknown values stay null.
/// </summary>
public record EdgeHunterRow
{
    [JsonPropertyName("rank")]
    [Minimum(1)]
    public required int Rank { get; init; }

    [JsonPropertyName("state")]
    public string State { get; } = "full";

    [JsonPropertyName("free")]
    public bool Free { get; } = false;

    [JsonPropertyName("condition_id")]
    public required string ConditionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("event_slug")]
    public required string? EventSlug { get; init; }

    [JsonPropertyName("title")]
    public required string? Title { get; init; }

    [JsonPropertyName("category")]
    public required CategoryEdgeHunterRow? Category { get; init; }

    [JsonPropertyName("raw_category")]
    public required string? RawCategory { get; init; }

    [JsonPropertyName("game_start_time")]
    public required DateTimeOffset? GameStartTime { get; init; }

    /// <summary>
    /// Cumulative provider taker volume in shares, not cash in USD. Null when unavailable.
    /// </summary>
    [JsonPropertyName("volume")]
    public required double? Volume { get; init; }

    [JsonPropertyName("participants")]
    public required IReadOnlyList<EdgeHunterParticipant> Participants
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("image")]
    public required string? Image { get; init; }

    [JsonPropertyName("outcomes")]
    [MinLength(2)]
    [MaxLength(2)]
    public required IReadOnlyList<EdgeHunterOutcome> Outcomes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("signal")]
    public required EdgeHunterSignal? Signal { get; init; }

    /// <summary>
    /// Required nullable frozen metadata context. Null only during the legacy-generation transition; selected reads require sidecar readiness and fail closed with 503 instead.
    /// </summary>
    [JsonPropertyName("market_context")]
    public required EdgeHunterMarketContext? MarketContext { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EdgeHunterRow? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Rank.ValueEquals(other.Rank)
            && State.ValueEquals(other.State)
            && Free.ValueEquals(other.Free)
            && ConditionId.ValueEquals(other.ConditionId)
            && EventSlug.ValueEquals(other.EventSlug)
            && Title.ValueEquals(other.Title)
            && Category.ValueEquals(other.Category)
            && RawCategory.ValueEquals(other.RawCategory)
            && GameStartTime.ValueEquals(other.GameStartTime)
            && Volume.ValueEquals(other.Volume)
            && Participants.ValueEquals(other.Participants)
            && Image.ValueEquals(other.Image)
            && Outcomes.ValueEquals(other.Outcomes)
            && Signal.ValueEquals(other.Signal)
            && MarketContext.ValueEquals(other.MarketContext)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Rank);
        hash.AddValue(State);
        hash.AddValue(Free);
        hash.AddValue(ConditionId);
        hash.AddValue(EventSlug);
        hash.AddValue(Title);
        hash.AddValue(Category);
        hash.AddValue(RawCategory);
        hash.AddValue(GameStartTime);
        hash.AddValue(Volume);
        hash.AddValue(Participants);
        hash.AddValue(Image);
        hash.AddValue(Outcomes);
        hash.AddValue(Signal);
        hash.AddValue(MarketContext);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
