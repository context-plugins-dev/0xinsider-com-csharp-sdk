using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Deprecated since 2026-10-27 and never sent: its one member was the lossless counterpart of the retired pnl.realized (#29830).
/// </summary>
public record TraderPnlExactPnl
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
