using System.Text.Json.Serialization;

namespace XinsiderCom0.Models;

/// <summary>
/// Deprecated since 2026-10-27 and never sent. These advanced risk and performance metrics covered every Polymarket market of the wallet, and wallet figures cover sports and esports markets only (#29589). expand=quant_metrics is still accepted and adds nothing. For the sports and esports record read pnl.in_scope here, and GET /api/v1/trader/{address}/pnl for its daily series. The member shape below is what the object held before; it is kept so existing type declarations still compile.
/// </summary>
public record QuantMetrics
{
    /// <summary>
    /// Trader smart score on a 0..100 display scale; higher is stronger. Null when unavailable.
    /// </summary>
    [JsonPropertyName("smart_score")]
    public required double? SmartScore { get; init; }

    /// <summary>
    /// Copyability score, 0-100. Same base as smart_score minus penalties for traits that make a strategy hard to replicate: -20 if fewer than 50 markets traded, -15 if positions are highly concentrated, -15 if position sizing exceeds about 2x Kelly, -10 if the largest loss on one settled market exceeds 30% of the capital the wallet deployed across all its positions, -10 if edge is inconsistent; result clamped to 0-100. Higher means easier to follow. null when insufficient history.
    /// </summary>
    [JsonPropertyName("copy_score")]
    public required double? CopyScore { get; init; }

    /// <summary>
    /// Sharpe ratio over the trailing 30 days (risk-adjusted return; higher is better). Magnitude can be large for small samples. null when insufficient history.
    /// </summary>
    [JsonPropertyName("sharpe_30d")]
    public required double? Sharpe30D { get; init; }

    /// <summary>
    /// Sharpe ratio over the trailing 7 days (risk-adjusted return; higher is better). null when insufficient history.
    /// </summary>
    [JsonPropertyName("sharpe_7d")]
    public required double? Sharpe7D { get; init; }

    /// <summary>
    /// Gross profit divided by gross loss; greater than 1 is profitable. Capped at 1000 when there are effectively no losses. null when insufficient history.
    /// </summary>
    [JsonPropertyName("profit_factor")]
    public required double? ProfitFactor { get; init; }

    /// <summary>
    /// Share of the trader's last 30 days with realized P&amp;L that closed positive, 0-1 (higher is more consistent). A day with no realized P&amp;L is not one of them, so the window can span months. null below 10 such days; null never means 0.
    /// </summary>
    [JsonPropertyName("edge_consistency")]
    public required double? EdgeConsistency { get; init; }

    /// <summary>
    /// Cross-sectional percentile rank of the trader's Sharpe ratio versus all traders, 0-100. null when insufficient history.
    /// </summary>
    [JsonPropertyName("sharpe_percentile")]
    public required double? SharpePercentile { get; init; }

    /// <summary>
    /// Cross-sectional percentile rank of profit factor versus all traders, 0-100. null when insufficient history.
    /// </summary>
    [JsonPropertyName("pf_percentile")]
    public required double? PfPercentile { get; init; }

    /// <summary>
    /// Cross-sectional percentile rank of edge consistency versus all traders, 0-100. null when insufficient history.
    /// </summary>
    [JsonPropertyName("consistency_percentile")]
    public required double? ConsistencyPercentile { get; init; }
}
