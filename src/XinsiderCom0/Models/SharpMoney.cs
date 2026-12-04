using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Outcome-aware flow from all tracked whale trades in the window, without a grade filter. BUY YES and SELL NO add net exposure; BUY NO and SELL YES subtract it. Gross buy/sell volumes count both outcomes. Top positions are separately graded. Direction uses unrounded net: negative is NO, otherwise YES; the zero tie-break is not conviction. Canonical; smart_money is a deprecated byte-identical alias.
/// </summary>
public record SharpMoney
{
    [JsonPropertyName("net_flow_usd")]
    public required double NetFlowUsd { get; init; }

    [JsonPropertyName("direction")]
    public required Direction Direction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Polymarket CLOB token id (ERC1155 asset id, decimal string) for the net-flow direction outcome; null when unavailable (e.g. unsynced markets).
    /// </summary>
    [JsonPropertyName("token_id")]
    public required string? TokenId { get; init; }

    /// <summary>
    /// Canonical key since #16304 (Polymarket's noun is large trade); whale_trade_count is its deprecated spelling, emitted beside it with the same value until its sunset on 2027-02-01 (#29352).
    /// </summary>
    [JsonPropertyName("large_trade_count")]
    public required int LargeTradeCount { get; init; }

    /// <summary>
    /// Deprecated spelling of large_trade_count, emitted beside it with the same value. Sunset 2027-02-01 (#29352): removed from V1 on that date; read large_trade_count.
    /// </summary>
    [JsonPropertyName("whale_trade_count")]
    public required int WhaleTradeCount { get; init; }

    [JsonPropertyName("buy_volume_usd")]
    public required double BuyVolumeUsd { get; init; }

    [JsonPropertyName("sell_volume_usd")]
    public required double SellVolumeUsd { get; init; }

    [JsonPropertyName("top_positions")]
    public required IReadOnlyList<TopPosition> TopPositions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Age of the oldest stored position snapshot behind top_positions: the minimum wallet sync clock over the positions this body publishes. The roster is a stored read rather than a live one, and graded wallets sit on different sync tiers, so this names how current the whole roster is; the response is no fresher than this timestamp. Null when the roster is empty or no published position carries a sync clock. It does not date net_flow_usd, the volumes or the trade counts, which come from large-trade event times.
    /// </summary>
    [JsonPropertyName("oldest_snapshot_as_of")]
    public required DateTimeOffset? OldestSnapshotAsOf { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SharpMoney? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetFlowUsd.ValueEquals(other.NetFlowUsd)
            && Direction.ValueEquals(other.Direction)
            && TokenId.ValueEquals(other.TokenId)
            && LargeTradeCount.ValueEquals(other.LargeTradeCount)
            && WhaleTradeCount.ValueEquals(other.WhaleTradeCount)
            && BuyVolumeUsd.ValueEquals(other.BuyVolumeUsd)
            && SellVolumeUsd.ValueEquals(other.SellVolumeUsd)
            && TopPositions.ValueEquals(other.TopPositions)
            && OldestSnapshotAsOf.ValueEquals(other.OldestSnapshotAsOf)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetFlowUsd);
        hash.AddValue(Direction);
        hash.AddValue(TokenId);
        hash.AddValue(LargeTradeCount);
        hash.AddValue(WhaleTradeCount);
        hash.AddValue(BuyVolumeUsd);
        hash.AddValue(SellVolumeUsd);
        hash.AddValue(TopPositions);
        hash.AddValue(OldestSnapshotAsOf);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
