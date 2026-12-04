using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// <c>trader_synced</c> data: a tracked wallet finished a sync pass and has a fresh grade. The deprecated spelling <c>whale_trader_synced</c> delivers the same object until its sunset on 2027-02-01 (#29352).
/// </summary>
public record TraderSyncedData
{
    /// <summary>
    /// 0xinsider's numeric id for the wallet.
    /// </summary>
    [JsonPropertyName("trader_id")]
    public required int TraderId { get; init; }

    /// <summary>
    /// Proxy wallet address.
    /// </summary>
    [JsonPropertyName("wallet")]
    public required string Wallet
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
