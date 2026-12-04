using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Backed-side analytics, token identity, frozen ranked_at and aggregate category evidence from the ranked snapshot, plus a separately dated current quote. Scores rank attention; they are not probabilities or order instructions.
/// </summary>
public record EdgeHunterSignal
{
    [JsonPropertyName("piled_side")]
    public required string? PiledSide { get; init; }

    [JsonPropertyName("piled_outcome_index")]
    public required PiledOutcomeIndexEdgeHunterSignal PiledOutcomeIndex
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fraction of graded money on the backed side, not a percentage from 0 to 100.
    /// </summary>
    [JsonPropertyName("sharp_pct")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public required double? SharpPct { get; init; }

    [JsonPropertyName("backed_sharp_usd")]
    public required double BackedSharpUsd { get; init; }

    [JsonPropertyName("s_count")]
    public required int SCount { get; init; }

    [JsonPropertyName("a_count")]
    public required int ACount { get; init; }

    [JsonPropertyName("b_count")]
    public required int BCount { get; init; }

    [JsonPropertyName("graded_holders")]
    public required int GradedHolders { get; init; }

    [JsonPropertyName("top_grade")]
    public required TopGrade? TopGrade { get; init; }

    [JsonPropertyName("smart_score")]
    public required double? SmartScore { get; init; }

    [JsonPropertyName("net_side")]
    public required string? NetSide { get; init; }

    [JsonPropertyName("conviction_score")]
    public required double ConvictionScore { get; init; }

    [JsonPropertyName("one_way_holder_count")]
    public required int? OneWayHolderCount { get; init; }

    [JsonPropertyName("hedged_holder_count")]
    public required int? HedgedHolderCount { get; init; }

    [JsonPropertyName("one_way_graded_usd")]
    public required double? OneWayGradedUsd { get; init; }

    [JsonPropertyName("directional_confidence")]
    public required double? DirectionalConfidence { get; init; }

    [JsonPropertyName("directional_rank_score")]
    public required double DirectionalRankScore { get; init; }

    [JsonPropertyName("current_price")]
    public required EdgeHunterPrice? CurrentPrice { get; init; }

    /// <summary>
    /// Frozen provider CLOB token ID for the backed outcome. Null when unavailable; matches outcomes[piled_outcome_index].token_id when the shared provider context is available.
    /// </summary>
    [JsonPropertyName("token_id")]
    public required string? TokenId { get; init; }

    /// <summary>
    /// UTC computation time copied from this ranked row's frozen signal_created_at. It dates the ranking, not the separately observed quote, metadata writer, or wallet entry.
    /// </summary>
    [JsonPropertyName("ranked_at")]
    public required DateTimeOffset RankedAt { get; init; }

    /// <summary>
    /// Existing aggregate category evidence copied from the same ranked snapshot. Read its status, coverage and own clocks; it never changes admission or ordering and is not a predicted return.
    /// </summary>
    [JsonPropertyName("category_skill")]
    public required EdgeHunterCategorySkillEdgeHunterSignal CategorySkill
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
