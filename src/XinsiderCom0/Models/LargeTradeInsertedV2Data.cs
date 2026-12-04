using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// <c>large_trade_inserted_v2</c> data (Pro and Max): one large trade, with the trade itself. The three amounts are decimal strings that keep the stored precision: parse them with a decimal library when the exact value matters. The endpoint's <c>trade_filters</c> decide which trades it receives.
/// </summary>
public record LargeTradeInsertedV2Data
{
    /// <summary>
    /// Stable identity of this trade's event. It equals the envelope <c>id</c>, and the <c>id</c> of the same event on <c>GET /api/v1/events/feed/since</c>.
    /// </summary>
    [JsonPropertyName("event_id")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Numeric id of the trade. <c>GET /api/v1/large-trades/{id}</c> accepts it.
    /// </summary>
    [JsonPropertyName("whale_alert_id")]
    public required int WhaleAlertId { get; init; }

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
    /// 0xinsider's numeric id for the wallet.
    /// </summary>
    [JsonPropertyName("trader_id")]
    public required int TraderId { get; init; }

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
    /// The wallet's grade when the event was published; <c>null</c> when it has none.
    /// </summary>
    [JsonPropertyName("grade")]
    public required Grade0XinsiderComWebhooksApi? Grade { get; init; }

    /// <summary>
    /// USD notional of the trade; decimal string.
    /// </summary>
    [JsonPropertyName("size_usd")]
    public required string SizeUsd
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Shares traded; decimal string.
    /// </summary>
    [JsonPropertyName("shares")]
    public required string Shares
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Price paid per share; decimal string.
    /// </summary>
    [JsonPropertyName("price")]
    public required string Price
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("side")]
    public required Side Side
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Polymarket's index of the outcome traded.
    /// </summary>
    [JsonPropertyName("outcome_index")]
    public required int OutcomeIndex { get; init; }

    /// <summary>
    /// When the trade filled on Polymarket. The envelope's <c>created_at</c> is this instant.
    /// </summary>
    [JsonPropertyName("traded_at")]
    public required DateTimeOffset TradedAt { get; init; }

    [JsonPropertyName("platform")]
    public string Platform { get; } = "polymarket";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
