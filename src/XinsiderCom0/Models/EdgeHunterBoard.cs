using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// The full Max-only Edge Hunter board. Defaults cover all sports and esports with B grade floor, 48-hour horizon and at most 30 rows; common selections, legacy category, min_grade and limit narrow that projection. No pagination or ETag. Rows add frozen market_context discovery metadata.
/// </summary>
public record EdgeHunterBoard
{
    /// <summary>
    /// When the ranked snapshot was computed. Date current quotes with their own ts values.
    /// </summary>
    [JsonPropertyName("as_of")]
    public required DateTimeOffset AsOf { get; init; }

    [JsonPropertyName("horizon_hours")]
    [Minimum(1)]
    [Maximum(48)]
    public required int HorizonHours { get; init; }

    /// <summary>
    /// Requested holder-presence grade floor, S/A/B. A holder at that grade or better admits the row; other holders remain visible.
    /// </summary>
    [JsonPropertyName("min_grade")]
    public MinGrade0XinsiderComMarketsApi MinGrade { get; init; } = MinGrade0XinsiderComMarketsApi.B;

    /// <summary>
    /// live uses the current graded holder pile; db_only is a weaker stored-data fallback.
    /// </summary>
    [JsonPropertyName("ranking_source")]
    public required RankingSource1 RankingSource { get; init; }

    /// <summary>
    /// degraded means directional enrichment was unavailable.
    /// </summary>
    [JsonPropertyName("directional_source")]
    public required DirectionalSource1 DirectionalSource { get; init; }

    [JsonPropertyName("cached_age_seconds")]
    [Minimum(0)]
    public required int? CachedAgeSeconds { get; init; }

    [JsonPropertyName("viewer")]
    public string Viewer { get; } = "max";

    /// <summary>
    /// Always null: Edge Hunter has no free signal slot.
    /// </summary>
    [JsonPropertyName("free_rank")]
    public required int? FreeRank { get; init; }

    /// <summary>
    /// Ranked rows after normalized selections and grade filtering, before the view-specific limit cap.
    /// </summary>
    [JsonPropertyName("total")]
    [Minimum(0)]
    public required int Total { get; init; }

    [JsonPropertyName("rows")]
    [MaxLength(30)]
    public required IReadOnlyList<EdgeHunterRow> Rows { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
