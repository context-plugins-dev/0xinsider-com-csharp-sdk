using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// <c>suspicious_trade_flagged</c> data (Pro and Max): a trade's suspicion score crossed the flag threshold for the first time. The deprecated spelling <c>insider_radar_flag_raised</c> delivers the same object until its sunset on 2027-02-01 (#29352).
/// </summary>
public record SuspiciousTradeFlaggedData
{
    /// <summary>
    /// Numeric id of the flagged trade, a JSON number. It is the <c>id</c> that <c>GET /api/v1/large-trades/{id}</c> accepts.
    /// </summary>
    [JsonPropertyName("trade_id")]
    public required int TradeId { get; init; }

    /// <summary>
    /// Address of the wallet that made the trade.
    /// </summary>
    [JsonPropertyName("wallet")]
    public required string Wallet
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// 0xinsider's numeric id for the wallet.
    /// </summary>
    [JsonPropertyName("trader_id")]
    public required int TraderId { get; init; }

    /// <summary>
    /// Polymarket condition id of the market.
    /// </summary>
    [JsonPropertyName("condition_id")]
    public required string ConditionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The suspicion score, 0 to 100, that crossed the threshold.
    /// </summary>
    [JsonPropertyName("suspicion_score")]
    public required double SuspicionScore { get; init; }

    /// <summary>
    /// The scoring track that raised the flag.
    /// </summary>
    [JsonPropertyName("track")]
    public required Track Track
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Outcome side the flagged fill took.
    /// </summary>
    [JsonPropertyName("side")]
    public required SideSuspiciousTradeFlaggedData Side
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Share count of the flagged fill.
    /// </summary>
    [JsonPropertyName("size")]
    public required double Size { get; init; }

    /// <summary>
    /// Fill price of the flagged trade.
    /// </summary>
    [JsonPropertyName("price")]
    public required double Price { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
