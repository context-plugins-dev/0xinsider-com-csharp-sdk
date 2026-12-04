using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Deprecated since 2026-10-27 and never sent: pnl.exact held the lossless counterpart of the retired wallet-wide pnl.realized (#29830). The member shape below is what the object held before; it is kept so existing type declarations still compile.
/// </summary>
public record TraderPnlExact
{
    /// <summary>
    /// Native Polymarket realized P&amp;L plus credited maker and taker rebates, with fees included, from the trusted matching <c>trader_trading_pnl.net_realized_pnl</c> snapshot.
    /// </summary>
    [JsonPropertyName("realized")]
    public required ExactDecimalTraderPnlExact Realized
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
