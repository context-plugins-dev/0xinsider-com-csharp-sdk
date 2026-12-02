using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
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
    public string Free { get; } = "False";

    [JsonPropertyName("condition_id")]
    public required string ConditionId { get; init; }

    [JsonPropertyName("event_slug")]
    public required string? EventSlug { get; init; }

    [JsonPropertyName("title")]
    public required string? Title { get; init; }

    [JsonPropertyName("category")]
    public required Category1? Category { get; init; }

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
    public required IReadOnlyList<EdgeHunterParticipant> Participants { get; init; }

    [JsonPropertyName("image")]
    public required string? Image { get; init; }

    [JsonPropertyName("outcomes")]
    [MinLength(2)]
    [MaxLength(2)]
    public required IReadOnlyList<EdgeHunterOutcome> Outcomes { get; init; }

    [JsonPropertyName("signal")]
    public required EdgeHunterSignal? Signal { get; init; }

    /// <summary>
    /// Required nullable frozen metadata context. Null only during the legacy-generation transition; selected reads require sidecar readiness and fail closed with 503 instead.
    /// </summary>
    [JsonPropertyName("market_context")]
    public required EdgeHunterMarketContext? MarketContext { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
