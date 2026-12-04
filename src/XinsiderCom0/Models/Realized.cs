using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// How the daily series adds up to the wallet's Sports P&amp;L, full precision: dated_pnl + undated_pnl = realized_pnl. null while series_status is pending, and for a wallet that traded no sports or esports market or trades only combos, which has no record (#30589, #30657, #30637).
/// </summary>
public record Realized
{
    /// <summary>
    /// The rule behind realized_pnl, the same basis as pnl.in_scope.basis on GET /api/v1/trader/{address}.
    /// </summary>
    [JsonPropertyName("basis")]
    public required Basis0XinsiderComTradersApi Basis
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The wallet's Sports P&amp;L: pnl.in_scope.realized_pnl on GET /api/v1/trader/{address}. null when the wallet has no published realized figure.
    /// </summary>
    [JsonPropertyName("realized_pnl")]
    public required double? RealizedPnl { get; init; }

    /// <summary>
    /// The sum of every day's daily_change over the full history, whatever from/to say.
    /// </summary>
    [JsonPropertyName("dated_pnl")]
    public required double DatedPnl { get; init; }

    /// <summary>
    /// realized_pnl less dated_pnl. realized_pnl starts from Polymarket's figures under either basis (its sports and esports figures, or its published figure for the whole wallet split by cost) and the days from the per-market record, so undated_pnl holds the wallet's share of Polymarket rebates, the in-scope part of the neg-risk conversion correction, any market with no trade date, and the difference between Polymarket's figure and the per-market record, which on some wallets is most of it. null exactly when realized_pnl is.
    /// </summary>
    [JsonPropertyName("undated_pnl")]
    public required double? UndatedPnl { get; init; }
}
