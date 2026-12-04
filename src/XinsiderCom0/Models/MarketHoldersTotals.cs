using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Roster totals BEFORE any <c>outcome</c> or <c>min_grade</c> filter, so a page always knows the whole market it was cut from.
/// </summary>
public record MarketHoldersTotals
{
    /// <summary>
    /// Distinct graded wallets with net exposure; a two-sided wallet counts once.
    /// </summary>
    [JsonPropertyName("graded_count")]
    public required int GradedCount { get; init; }

    [JsonPropertyName("yes_count")]
    public required int YesCount { get; init; }

    [JsonPropertyName("no_count")]
    public required int NoCount { get; init; }

    [JsonPropertyName("yes_shares")]
    public required double YesShares { get; init; }

    [JsonPropertyName("no_shares")]
    public required double NoShares { get; init; }

    /// <summary>
    /// Polymarket currentValue summed over the graded wallets netting YES.
    /// </summary>
    [JsonPropertyName("yes_usd")]
    public required double YesUsd { get; init; }

    /// <summary>
    /// Polymarket currentValue summed over the graded wallets netting NO.
    /// </summary>
    [JsonPropertyName("no_usd")]
    public required double NoUsd { get; init; }

    [JsonPropertyName("yes_grades")]
    public required MarketHoldersSideGrades YesGrades
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("no_grades")]
    public required MarketHoldersSideGrades NoGrades
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
