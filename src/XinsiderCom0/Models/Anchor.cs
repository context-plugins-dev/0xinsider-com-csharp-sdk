using System;
using System.Text.Json.Serialization;

namespace XinsiderCom0.Models;

/// <summary>
/// The last daily point strictly before <c>from</c>: the cumulative baseline the window was cut away from. null when the request set no lower bound, or when the window starts at or before the first stored point and the slice already begins at the start of the history. Cumulative values in <c>entries</c> and <c>drawdown</c> are never rebased to the window, so this is the figure to subtract for a window-relative change.
/// </summary>
public record Anchor
{
    [JsonPropertyName("date")]
    public required DateTimeOffset Date { get; init; }

    /// <summary>
    /// Cumulative profit carried into the window; null when the stored point has none, the same nullability entries[].cumulative_profit has.
    /// </summary>
    [JsonPropertyName("cumulative_profit")]
    public required double? CumulativeProfit { get; init; }

    /// <summary>
    /// Cumulative total P&amp;L carried into the window; null on the same terms.
    /// </summary>
    [JsonPropertyName("total_pnl")]
    public required double? TotalPnl { get; init; }

    /// <summary>
    /// Underwater value at the anchor date; null when that date has no drawdown point, which happens exactly when its cumulative_profit is null. The running peak behind the window is cumulative_profit minus drawdown (drawdown is zero or negative).
    /// </summary>
    [JsonPropertyName("drawdown")]
    public required double? Drawdown { get; init; }
}
