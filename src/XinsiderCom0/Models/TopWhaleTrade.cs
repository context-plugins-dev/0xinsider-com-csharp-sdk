using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record TopWhaleTrade
{
    /// <summary>
    /// Provider outcome label for the traded side.
    /// </summary>
    [JsonPropertyName("outcome")]
    public required string? Outcome { get; init; }

    /// <summary>
    /// Trade direction (BUY or SELL), not the outcome side.
    /// </summary>
    [JsonPropertyName("side")]
    public required string? Side { get; init; }

    /// <summary>
    /// Market title.
    /// </summary>
    [JsonPropertyName("title")]
    public required string? Title { get; init; }

    /// <summary>
    /// Trade size in USD.
    /// </summary>
    [JsonPropertyName("size")]
    public required double? Size { get; init; }

    /// <summary>
    /// Trade price in provider [0, 1] units.
    /// </summary>
    [JsonPropertyName("price")]
    public required double? Price { get; init; }

    /// <summary>
    /// The Polymarket CLOB token id (ERC1155 asset id, decimal string) for the traded outcome; null when unavailable (e.g. unsynced markets).
    /// </summary>
    [JsonPropertyName("token_id")]
    public required string? TokenId { get; init; }

    /// <summary>
    /// Whale trade id.
    /// </summary>
    [JsonPropertyName("id")]
    public required long? Id { get; init; }

    /// <summary>
    /// Trade timestamp (UTC).
    /// </summary>
    [JsonPropertyName("trade_time")]
    public required DateTimeOffset? TradeTime { get; init; }

    /// <summary>
    /// Provider market category.
    /// </summary>
    [JsonPropertyName("market_category")]
    public required string? MarketCategory { get; init; }

    /// <summary>
    /// Always polymarket, or null when the row carries no stored value.
    /// </summary>
    [JsonPropertyName("platform")]
    public string Platform { get; } = "polymarket";

    /// <summary>
    /// Trader display name, when known.
    /// </summary>
    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    /// <summary>
    /// Trader pseudonym, when no display name is known.
    /// </summary>
    [JsonPropertyName("pseudonym")]
    public required string? Pseudonym { get; init; }

    /// <summary>
    /// Trader grade (S-F) at snapshot time.
    /// </summary>
    [JsonPropertyName("trader_grade")]
    public required string? TraderGrade { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
