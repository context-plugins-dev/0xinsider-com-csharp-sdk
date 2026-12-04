using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record PickHolder
{
    [JsonPropertyName("address")]
    public required string Address
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    /// <summary>
    /// All-time trader grade (S, A, B, C, D, F).
    /// </summary>
    [JsonPropertyName("grade")]
    public required string? Grade { get; init; }

    /// <summary>
    /// The wallet's most recent recorded trade time, stamped at serve time from its current trader record rather than frozen with the pick. Always sent; null when no trade time is recorded.
    /// </summary>
    [JsonPropertyName("last_traded_at")]
    public required DateTimeOffset? LastTradedAt { get; init; }

    /// <summary>
    /// 0xinsider profile path segment this wallet links to: <c>@&lt;username&gt;</c> when that username resolves to this wallet alone, otherwise the lowercase wallet. Percent-encode the part after <c>@</c> and append to <c>https://0xinsider.com/profile/</c>. Stamped at serve time; absent on a body cached before the field shipped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profile_segment")]
    public string? ProfileSegment { get; init; }

    [JsonPropertyName("shares")]
    public required double Shares { get; init; }

    /// <summary>
    /// USD entry value of this wallet's position: <c>shares</c> times the pick's frozen <c>backed_price</c>. An entry valuation, never a live balance or the provider's current value. Omitted when the holder snapshot has no valid price.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entry_value_usd")]
    public double? EntryValueUsd { get; init; }

    /// <summary>
    /// This wallet's win rate in the pick's canonical category bucket (the pick's <c>category</c> field, e.g. Basketball -- label the rate with it, never with the narrower <c>display_category</c> league, except when <c>category_win_rate_game</c> is present, in which case the rate is that game's or league's and is labelled with it): the share of the wallet's resolved markets in that category whose realized P&amp;L closed positive, as a 0..1 fraction. Present only with <c>category_win_rate_status</c> = <c>measured</c>, on <c>display_holders</c> entries, and only when the wallet clears the resolved-market floor; recomputed at serve time from the current category read model, not frozen with the pick. Absent on <c>holders</c> entries, legacy rows, and payloads predating the field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category_win_rate")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public double? CategoryWinRate { get; init; }

    /// <summary>
    /// The two counts <c>category_win_rate</c> is the ratio of, read from the same row: <c>wins / decided</c> equals the rate. Counts every resolved Polymarket market the wallet traded in the pick's canonical category (or in its game or league, when <c>category_win_rate_game</c> is present), at any position size; the counts are rebuilt daily. Present only with <c>category_win_rate_status</c> = <c>measured</c>; absent otherwise and on payloads predating the field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category_win_record")]
    public CategoryWinRecord0XinsiderComPickOfTheDayApi? CategoryWinRecord { get; init; }

    /// <summary>
    /// The wallet's average entry price in the pick's canonical category, as a 0..1 fraction of $1 (0.98 is 98 cents). Its sample is the wallet's settled markets in that category of $20 or more where it bought one side at a known price, so it can differ from the <c>category_win_record</c> sample. A wallet that buys near-certain outcomes wins almost every time, so read the win rate beside this price. Present only with <c>category_win_rate_status</c> = <c>measured</c>, and only when that sample has at least 5 markets. When <c>category_win_rate_game</c> is present the price is still the whole <c>category</c> bucket's: this field has no per-game or per-league price. Absent otherwise and on payloads predating the field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category_avg_price")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public double? CategoryAvgPrice { get; init; }

    /// <summary>
    /// Where <c>category_win_rate</c> and <c>category_win_record</c> were measured, by the same name the pick's <c>display_category</c> uses for it: for an esports pick the game (<c>LoL</c>, <c>CS2</c>, <c>Dota 2</c>, <c>Valorant</c>, <c>Call of Duty</c>, <c>Honor of Kings</c>, <c>Mobile Legends: Bang Bang</c>, <c>Overwatch</c>, <c>Rainbow Six Siege</c>, <c>Rocket League</c> or <c>StarCraft II</c>), and for a pick in a registered league that league (<c>NBA</c>, <c>NFL</c>, <c>NHL</c>, <c>MLB</c>, <c>UFC</c>, <c>ATP</c>, <c>WTA</c>, <c>LaLiga</c>, <c>Premier League</c>, <c>Serie A</c>, <c>UEFA Champions League</c>, <c>MLS</c> and the other registered leagues). Present only when the wallet's record there clears the 5-resolved-market floor, in which case the rate and record are the game's or league's rather than the whole <c>category</c> bucket's. Absent when the rate is the bucket's (the wallet's history there is under the floor, or the competition is not a registered league), on every other pick, beside every non-measured status, and on payloads predating the field. Label the rate with this when present and with <c>category</c> otherwise.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category_win_rate_game")]
    public string? CategoryWinRateGame { get; init; }

    /// <summary>
    /// Why <c>category_win_rate</c> is present or absent on a <c>display_holders</c> entry: <c>measured</c> (rate present), <c>not_enough_data</c> (the wallet is below the resolved-market floor of 5 in the category), or <c>unavailable</c> (the annotation read failed; retry later). Absent entirely on <c>holders</c> entries, legacy rows, and payloads predating the field -- absence means the roster was never annotated, not a small sample.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category_win_rate_status")]
    public CategoryWinRateStatus0XinsiderComPickOfTheDayApi? CategoryWinRateStatus { get; init; }

    /// <summary>
    /// Whole days since this wallet's first trade, rounded down (3.6 days reads 3), so it changes once a day, not on every request, and the pick's ETag holds between requests. Stamped at serve time from the wallet's current trader record, never frozen with the pick. The five badge fields are present together, and only for a wallet that carries at least one badge; all absent means no badge, or a body cached before the fields shipped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("wallet_age_days")]
    public double? WalletAgeDays { get; init; }

    /// <summary>
    /// True when the wallet's first trade was under 30 days ago. Stamped at serve time from the wallet's current trader record, never frozen with the pick. The five badge fields are present together, and only for a wallet that carries at least one badge; all absent means no badge, or a body cached before the fields shipped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_new_wallet")]
    public bool? IsNewWallet { get; init; }

    /// <summary>
    /// Distinct markets this wallet has traded. Stamped at serve time from the wallet's current trader record, never frozen with the pick. The five badge fields are present together, and only for a wallet that carries at least one badge; all absent means no badge, or a body cached before the fields shipped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("markets_traded")]
    public int? MarketsTraded { get; init; }

    /// <summary>
    /// True when the wallet has traded 10,000 or more distinct markets, the breadth floor 0xinsider uses to mark automated wallets. It is a breadth rule, not proof of automation. Stamped at serve time from the wallet's current trader record, never frozen with the pick. The five badge fields are present together, and only for a wallet that carries at least one badge; all absent means no badge, or a body cached before the fields shipped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_bot")]
    public bool? IsBot { get; init; }

    /// <summary>
    /// The wallet's X handle from its Polymarket profile, normalized to 1-15 characters of [A-Za-z0-9_] with no <c>@</c>. Link it as <c>https://x.com/&lt;handle&gt;</c>. Stamped at serve time from the wallet's current trader record, never frozen with the pick. The five badge fields are present together, and only for a wallet that carries at least one badge; all absent means no badge, or a body cached before the fields shipped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("x_username")]
    public string? XUsername { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
