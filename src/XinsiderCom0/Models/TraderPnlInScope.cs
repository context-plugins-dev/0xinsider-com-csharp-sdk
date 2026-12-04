using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// A wallet's sports and esports record (#27311). basis names the rule behind realized_pnl (#29370): polymarket_sports_esports_v1 is Polymarket's own realized P&amp;L for the wallet in its sports and esports categories, plus the wallet's maker and taker rebates apportioned by its sports and esports share of its Polymarket volume (by cost while Polymarket reports no overall volume) and the in-scope part of any published neg-risk conversion correction; sports_esports_split_v1, used until both of the wallet's category figures are confirmed, is Polymarket's published wallet-wide realized P&amp;L (with any published correction) split into the part earned on sports and esports markets, with fees, refunds and rebates apportioned by cost. Refreshed after each wallet sync and each read of Polymarket's category leaderboards; as_of dates the market counts.
/// </summary>
public record TraderPnlInScope
{
    /// <summary>
    /// The rule behind realized_pnl: polymarket_sports_esports_v1 (Polymarket's sports and esports category figures plus apportioned rebates) or sports_esports_split_v1 (the published realized figure split by cost). A new value means the rule changed; compare figures only within one basis.
    /// </summary>
    [JsonPropertyName("basis")]
    public required string Basis
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Sports and esports realized P&amp;L in USD, display-safe. null when the split basis has no published realized figure to split.
    /// </summary>
    [JsonPropertyName("realized_pnl")]
    public required double? RealizedPnl { get; init; }

    /// <summary>
    /// Sports and esports markets the wallet has traded, any status.
    /// </summary>
    [JsonPropertyName("markets")]
    public required int Markets { get; init; }

    /// <summary>
    /// Of those, the markets that have resolved.
    /// </summary>
    [JsonPropertyName("markets_resolved")]
    public required int MarketsResolved { get; init; }

    /// <summary>
    /// Share of decided sports and esports markets the wallet won, 0 to 1. null with no decided market.
    /// </summary>
    [JsonPropertyName("win_rate")]
    public required double? WinRate { get; init; }

    /// <summary>
    /// The wallet's markets outside sports and esports, which 0xinsider no longer lists: those it still stores, those whose rows it deleted and counted, and those of other categories first traded since 2026-10-26, which it does not store and counts as the wallet syncs (#30165).
    /// </summary>
    [JsonPropertyName("markets_out_of_scope")]
    public required int MarketsOutOfScope { get; init; }

    /// <summary>
    /// When the record behind these figures was computed.
    /// </summary>
    [JsonPropertyName("as_of")]
    public required DateTimeOffset AsOf { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
