using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record ReportPayload
{
    /// <summary>
    /// Canonical key since #16304; total_whale_trades is its deprecated spelling, emitted beside it with the same value until its sunset on 2027-02-01 (#29352).
    /// </summary>
    [JsonPropertyName("total_large_trades")]
    public required int? TotalLargeTrades { get; init; }

    [JsonPropertyName("total_whale_trades")]
    public required int? TotalWhaleTrades { get; init; }

    /// <summary>
    /// Canonical key since #16304; total_whale_volume is its deprecated spelling, emitted beside it with the same value until its sunset on 2027-02-01 (#29352).
    /// </summary>
    [JsonPropertyName("total_large_trade_volume")]
    public required double? TotalLargeTradeVolume { get; init; }

    [JsonPropertyName("total_whale_volume")]
    public required double? TotalWhaleVolume { get; init; }

    [JsonPropertyName("biggest_trade_size")]
    public required double? BiggestTradeSize { get; init; }

    [JsonPropertyName("active_traders")]
    public required int? ActiveTraders { get; init; }

    /// <summary>
    /// Canonical key since #16304; top_whale_trades is its deprecated spelling, emitted beside it with the same value until its sunset on 2027-02-01 (#29352).
    /// </summary>
    [JsonPropertyName("top_large_trades")]
    public required IReadOnlyList<TopLargeTrade>? TopLargeTrades { get; init; }

    [JsonPropertyName("top_whale_trades")]
    public required IReadOnlyList<TopWhaleTrade>? TopWhaleTrades { get; init; }

    [JsonPropertyName("categories")]
    public required IReadOnlyList<object>? Categories { get; init; }

    /// <summary>
    /// Counts of current grades for distinct Polymarket traders with at least one whale alert in the report's source date range. The grade is the current projection at snapshot materialization time, not a historical grade at trade time. Traders without a current ranking projection are omitted; a null grade entry means the active trader's current grade is unavailable.
    /// </summary>
    [JsonPropertyName("grade_distribution")]
    public required IReadOnlyList<object>? GradeDistribution { get; init; }

    /// <summary>
    /// Which markets the report counts. sports_and_esports for a period that ends on or after 2026-10-21: totals, categories, top trades and the grade cohort cover sports and esports markets only. all_markets for an earlier period, whose stored report keeps every Polymarket market it published.
    /// </summary>
    [JsonPropertyName("market_scope")]
    public required MarketScope MarketScope { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
