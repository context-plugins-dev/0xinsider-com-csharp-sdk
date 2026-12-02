using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Deprecated since 2026-10-27 and never sent. It was the neg-risk conversion correction to the wallet-wide pnl.net_total and pnl.realized (#29830). Its sports and esports part is inside pnl.in_scope.realized_pnl.
/// </summary>
public record PnlCorrection20XinsiderComTradersApi
{
    /// <summary>
    /// The correction method.
    /// </summary>
    [JsonPropertyName("basis")]
    public string Basis { get; } = "neg_risk_conversion_v1";

    /// <summary>
    /// The correction in USD. Negative when Polymarket overstates the wallet.
    /// </summary>
    [JsonPropertyName("amount")]
    public required double Amount { get; init; }

    /// <summary>
    /// Polymarket's net realized P&amp;L plus amount. Since 2026-10-22 the grade reads this figure's sports and esports share. Omitted when Polymarket's figure is.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("realized")]
    public double? Realized { get; init; }

    /// <summary>
    /// Polymarket's net total P&amp;L over every Polymarket market of the wallet, plus amount. Omitted when Polymarket's figure is, and on leaderboard entries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("net_total")]
    public double? NetTotal { get; init; }

    /// <summary>
    /// The newest measurement among the measured markets.
    /// </summary>
    [JsonPropertyName("as_of")]
    public required DateTimeOffset AsOf { get; init; }

    /// <summary>
    /// Neg-risk markets whose measurement amount sums.
    /// </summary>
    [JsonPropertyName("markets_measured")]
    public required int MarketsMeasured { get; init; }

    /// <summary>
    /// Measured neg-risk markets left out because shares moved in or out of the wallet by direct transfer; they keep Polymarket's figure. Omitted when none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("markets_excluded")]
    public int? MarketsExcluded { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
