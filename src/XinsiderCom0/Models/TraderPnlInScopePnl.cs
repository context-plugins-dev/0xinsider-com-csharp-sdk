using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Additive (#27311): the wallet's sports and esports record, the figure the 0xinsider profile headlines, dated by the sports_record data_quality group. Omitted until 0xinsider has computed the wallet's record; absent means not computed yet, never zero. Also omitted for a wallet that traded no sports or esports market, which never gets a record: then stats.markets_traded is 0 and the sports_record group is partial with owner traders.last_synced (since 2026-10-29, #30589, #30657). Also omitted for a wallet that trades only combos and holds no single sports or esports market: the record counts single markets, so it has none, stats.markets_traded and stats.win_rate are omitted, and the sports_record group is partial with owner traders.last_synced (since 2026-10-29, #30637). Since 2026-10-27 it is the wallet's only P&amp;L figure besides pnl.unrealized (#29830).
/// </summary>
public record TraderPnlInScopePnl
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
