using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record PositionTimelineEvent
{
    /// <summary>
    /// Prefixed ID (pe_...).
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO 8601 timestamp of the on-chain fill.
    /// </summary>
    [JsonPropertyName("event_timestamp")]
    public required DateTimeOffset EventTimestamp { get; init; }

    /// <summary>
    /// The wallet's own side of this fill: buy or sell.
    /// </summary>
    [JsonPropertyName("action")]
    public required Action0XinsiderComTradersApi Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("outcome_side")]
    public required OutcomeSide OutcomeSide
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Polymarket CLOB token id (ERC1155 asset id, decimal string) for this outcome; null when unavailable (e.g. unsynced markets).
    /// </summary>
    [JsonPropertyName("token_id")]
    public required string? TokenId { get; init; }

    /// <summary>
    /// Signed share delta (+ on buy, − on sell).
    /// </summary>
    [JsonPropertyName("amount_delta")]
    public required double AmountDelta { get; init; }

    /// <summary>
    /// Fill price in USDC per share, in [0,1].
    /// </summary>
    [JsonPropertyName("price")]
    public required double Price { get; init; }

    /// <summary>
    /// Positive USDC notional of the fill.
    /// </summary>
    [JsonPropertyName("usdc_notional")]
    public required double UsdcNotional { get; init; }

    /// <summary>
    /// Polygon transaction hash of the fill.
    /// </summary>
    [JsonPropertyName("tx_hash")]
    public required string TxHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Cumulative signed stored-fill amount for this outcome after this fill, including older pages. Stable across limits/cursors for unchanged source history. Excludes split, merge, redemption and neg-risk activity; not complete holdings. Incomplete fill history can also leave a negative amount.
    /// </summary>
    [JsonPropertyName("running_amount")]
    public required double RunningAmount { get; init; }

    /// <summary>
    /// Cumulative buy-weighted average of stored fills for this outcome, including older pages; not provider current-position avgPrice. Sells do not change this value. 0 when no stored buys have occurred yet.
    /// </summary>
    [JsonPropertyName("running_avg_price")]
    public required double RunningAvgPrice { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
