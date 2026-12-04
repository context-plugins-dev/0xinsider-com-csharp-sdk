using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record MarketHolder
{
    /// <summary>
    /// Composite <c>pos_&lt;wallet&gt;:&lt;condition_id&gt;:&lt;outcome_index&gt;</c>, the same id <c>GET /api/v1/positions</c> gives this leg.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>trd_</c>-prefixed trader id, accepted by <c>GET /api/v1/trader/{address}</c>.
    /// </summary>
    [JsonPropertyName("trader_id")]
    public required string TraderId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Lowercased proxy wallet.
    /// </summary>
    [JsonPropertyName("address")]
    public required string Address
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Polymarket's public display name from the same holder snapshot; null for a private wallet, which the provider redacts at the source.
    /// </summary>
    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    /// <summary>
    /// The outcome this wallet nets to. A wallet holding both outcomes is listed once, on its net side; see <c>other_outcome_shares</c>.
    /// </summary>
    [JsonPropertyName("side")]
    public required SideMarketHolder Side
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Polymarket CLOB token id (ERC1155 asset id, decimal string) for <c>side</c>; null when the market has no stored token id.
    /// </summary>
    [JsonPropertyName("token_id")]
    public required string? TokenId { get; init; }

    /// <summary>
    /// All-time trader grade. This route lists the S/A/B cohort only, the same cohort a Pick of the Day roster lists.
    /// </summary>
    [JsonPropertyName("grade")]
    public required Grade0XinsiderComMarketsApi? Grade { get; init; }

    /// <summary>
    /// Shares held on <c>side</c>, from the complete provider scan.
    /// </summary>
    [JsonPropertyName("shares")]
    public required double Shares { get; init; }

    /// <summary>
    /// Polymarket's own currentValue for this leg, in USD. Null when the snapshot predates the value map.
    /// </summary>
    [JsonPropertyName("current_value_usd")]
    public required double? CurrentValueUsd { get; init; }

    /// <summary>
    /// Shares on the other outcome when the wallet holds both. Absent when the wallet is one-sided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("other_outcome_shares")]
    public double? OtherOutcomeShares { get; init; }

    /// <summary>
    /// The wallet's last recorded trade anywhere, null when unknown.
    /// </summary>
    [JsonPropertyName("last_traded_at")]
    public required DateTimeOffset? LastTradedAt { get; init; }

    /// <summary>
    /// This wallet's win rate in the market's canonical category (<c>market.category</c>): the share of its resolved markets in that category whose realized P&amp;L closed positive, as a 0..1 fraction. Present only with <c>category_win_rate_status</c> = <c>measured</c>. The same read <c>GET /api/v1/trader/{address}/categories</c> serves per wallet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category_win_rate")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public double? CategoryWinRate { get; init; }

    /// <summary>
    /// The two counts <c>category_win_rate</c> is the ratio of, from the same row: <c>wins / decided</c> equals the rate. Every resolved Polymarket market the wallet traded in the market's canonical category, at any position size, rebuilt daily. Present only with <c>category_win_rate_status</c> = <c>measured</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category_win_record")]
    public CategoryWinRecord? CategoryWinRecord { get; init; }

    /// <summary>
    /// The wallet's average entry price in the market's canonical category, as a 0..1 fraction of $1 (0.98 is 98 cents). Its sample is the wallet's settled markets in that category of $20 or more where it bought one side at a known price, so it can differ from the <c>category_win_record</c> sample. A wallet that buys near-certain outcomes wins almost every time, so read the win rate beside this price. Present only with <c>category_win_rate_status</c> = <c>measured</c>, and only when that sample has at least 5 markets. When <c>category_win_rate_game</c> is present the price is still the whole <c>category</c> bucket's: this field has no per-game or per-league price. Absent otherwise and on payloads predating the field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category_avg_price")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public double? CategoryAvgPrice { get; init; }

    /// <summary>
    /// Where <c>category_win_rate</c> and <c>category_win_record</c> were measured: for an esports market the game (<c>LoL</c>, <c>CS2</c>, <c>Dota 2</c>, <c>Valorant</c>, <c>Call of Duty</c>, <c>Honor of Kings</c>, <c>Mobile Legends: Bang Bang</c>, <c>Overwatch</c>, <c>Rainbow Six Siege</c>, <c>Rocket League</c> or <c>StarCraft II</c>), and for a market in a registered league that league, by the name Pick of the Day uses for it (<c>NBA</c>, <c>NFL</c>, <c>NHL</c>, <c>MLB</c>, <c>UFC</c>, <c>ATP</c>, <c>WTA</c>, <c>LaLiga</c>, <c>Premier League</c>, <c>Serie A</c>, <c>UEFA Champions League</c>, <c>MLS</c> and the other registered leagues). Present only when the wallet's record there clears the 5-resolved-market floor, in which case the rate and record are the game's or league's rather than the whole <c>category</c> bucket's. Absent when the rate is the bucket's (the wallet's history there is under the floor, or the competition is not a registered league), on every other market, and beside every non-measured status. Label the rate with this when present and with the market's <c>category</c> otherwise.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category_win_rate_game")]
    public string? CategoryWinRateGame { get; init; }

    /// <summary>
    /// Why <c>category_win_rate</c> is present or absent: <c>measured</c> (rate present), <c>not_enough_data</c> (under the floor of 5 decided markets in the category), or <c>unavailable</c> (the market has no canonical category, or the read failed; retry later). Always present on this route.
    /// </summary>
    [JsonPropertyName("category_win_rate_status")]
    public required CategoryWinRateStatus CategoryWinRateStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Current category evidence, independent of the global grade. Pick of the Day stamps only the served display roster; frozen entry snapshots remain unchanged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category_evidence")]
    public HolderCategoryEvidence? CategoryEvidence { get; init; }

    /// <summary>
    /// Whole days since this wallet's first trade, rounded down (3.6 days reads 3), so it changes once a day, not on every request. The five badge fields are present together, only for a wallet that draws at least one badge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("wallet_age_days")]
    public double? WalletAgeDays { get; init; }

    /// <summary>
    /// True when the wallet's first trade was under 30 days ago.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_new_wallet")]
    public bool? IsNewWallet { get; init; }

    /// <summary>
    /// Distinct markets the wallet has traded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("markets_traded")]
    public int? MarketsTraded { get; init; }

    /// <summary>
    /// True when the wallet is flagged as automated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_bot")]
    public bool? IsBot { get; init; }

    /// <summary>
    /// The wallet's X handle without the @, when linked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("x_username")]
    public string? XUsername { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
