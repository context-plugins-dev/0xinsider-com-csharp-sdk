using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// A derived 0xinsider correction to Polymarket's P&amp;L, never a Polymarket value. Polymarket misbooks neg-risk conversions, in both directions: it puts cost on placeholder YES outcomes minted by a conversion and never books it as a loss (negative amount), and its position records leave out shares the wallet really got, such as YES minted by a conversion, so it books no P&amp;L on them (positive amount). Per neg-risk market the wallet converted in, 0xinsider measures Polymarket's own activity cash against the sum of its position P&amp;L, and sums the difference over every measured market whose shares did not move by direct transfer: transferred shares have no activity row, so such a market keeps Polymarket's figure and is counted in markets_excluded. It is published once every neg-risk market with a sports or esports event that the wallet converted in is measured and checked for transfers, and stays as last published until then; a market with no sports or esports event is not measured, and counts only when it was measured before (on the trader body, pnl.correction_pending says so); a sum under $1 either way publishes nothing. The body's own P&amp;L fields keep Polymarket's figures; this object adds the amount and the corrected figures. Money is truncated toward zero to cents.
/// </summary>
public record PnlCorrection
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
