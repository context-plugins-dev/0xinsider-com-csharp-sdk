using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record ExploreMarket
{
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("condition_id")]
    public required string ConditionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Non-empty market title.
    /// </summary>
    [JsonPropertyName("title")]
    [MinLength(1)]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Provider-native market slug.
    /// </summary>
    [JsonPropertyName("slug")]
    public required string? Slug { get; init; }

    /// <summary>
    /// First-party market page slug used for internal links.
    /// </summary>
    [JsonPropertyName("url_slug")]
    public required string? UrlSlug { get; init; }

    [JsonPropertyName("image")]
    public required string? Image { get; init; }

    [JsonPropertyName("icon")]
    public required string? Icon { get; init; }

    [JsonPropertyName("category")]
    public required string? Category { get; init; }

    /// <summary>
    /// Provider platform. Always polymarket, or null when the row carries no stored value.
    /// </summary>
    [JsonPropertyName("platform")]
    public string Platform { get; } = "polymarket";

    /// <summary>
    /// closed once Polymarket has closed trading or the market has resolved; active otherwise. The same rule labels a market on markets/search, markets/explore and market/{condition_id}/snapshot.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusActive Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Polymarket's traded-volume figure for the market, as last stored: cumulative taker volume in shares, each counted at its $1 settlement value, not the cash that changed hands (100 shares bought at $0.40 add 100, not 40). It can lag Polymarket's current figure. sort=volume orders by it. Null when unavailable.
    /// </summary>
    [JsonPropertyName("volume")]
    public required double? Volume { get; init; }

    [JsonPropertyName("liquidity")]
    public required double? Liquidity { get; init; }

    /// <summary>
    /// Canonical key since #16304 (Polymarket's noun is large trade); whale_trade_count is its deprecated spelling, emitted beside it with the same value until its sunset on 2027-02-01 (#29352).
    /// </summary>
    [JsonPropertyName("large_trade_count")]
    public required int? LargeTradeCount { get; init; }

    /// <summary>
    /// Deprecated spelling of large_trade_count, emitted beside it with the same value. Sunset 2027-02-01 (#29352): removed from V1 on that date; read large_trade_count.
    /// </summary>
    [JsonPropertyName("whale_trade_count")]
    public required int? WhaleTradeCount { get; init; }

    /// <summary>
    /// Canonical key since #16304; whale_distinct_wallets is its deprecated spelling, emitted beside it with the same value until its sunset on 2027-02-01 (#29352).
    /// </summary>
    [JsonPropertyName("large_trade_distinct_wallets")]
    public required int? LargeTradeDistinctWallets { get; init; }

    /// <summary>
    /// Deprecated spelling of large_trade_distinct_wallets, emitted beside it with the same value. Sunset 2027-02-01 (#29352): removed from V1 on that date; read large_trade_distinct_wallets.
    /// </summary>
    [JsonPropertyName("whale_distinct_wallets")]
    public required int? WhaleDistinctWallets { get; init; }

    /// <summary>
    /// Canonical key since #16304; whale_total_usd is its deprecated spelling, emitted beside it with the same value until its sunset on 2027-02-01 (#29352).
    /// </summary>
    [JsonPropertyName("large_trade_total_usd")]
    public required double? LargeTradeTotalUsd { get; init; }

    /// <summary>
    /// Deprecated spelling of large_trade_total_usd, emitted beside it with the same value. Sunset 2027-02-01 (#29352): removed from V1 on that date; read large_trade_total_usd.
    /// </summary>
    [JsonPropertyName("whale_total_usd")]
    public required double? WhaleTotalUsd { get; init; }

    /// <summary>
    /// Canonical key since #16304; whale_last_trade_at is its deprecated spelling, emitted beside it with the same value until its sunset on 2027-02-01 (#29352).
    /// </summary>
    [JsonPropertyName("large_trade_last_at")]
    public required DateTimeOffset? LargeTradeLastAt { get; init; }

    /// <summary>
    /// Deprecated spelling of large_trade_last_at, emitted beside it with the same value. Sunset 2027-02-01 (#29352): removed from V1 on that date; read large_trade_last_at.
    /// </summary>
    [JsonPropertyName("whale_last_trade_at")]
    public required DateTimeOffset? WhaleLastTradeAt { get; init; }

    [JsonPropertyName("end_date")]
    public required DateTimeOffset? EndDate { get; init; }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset? CreatedAt { get; init; }

    [JsonPropertyName("outcome_yes")]
    public required string? OutcomeYes { get; init; }

    /// <summary>
    /// The Polymarket CLOB token id (ERC1155 asset id, decimal string) for the YES outcome; null when unavailable (e.g. unsynced markets).
    /// </summary>
    [JsonPropertyName("token_id_yes")]
    public required string? TokenIdYes { get; init; }

    [JsonPropertyName("outcome_no")]
    public required string? OutcomeNo { get; init; }

    /// <summary>
    /// The Polymarket CLOB token id (ERC1155 asset id, decimal string) for the NO outcome; null when unavailable (e.g. unsynced markets).
    /// </summary>
    [JsonPropertyName("token_id_no")]
    public required string? TokenIdNo { get; init; }

    [JsonPropertyName("event_slug")]
    public required string? EventSlug { get; init; }

    [JsonPropertyName("smart_score")]
    public required double? SmartScore { get; init; }

    [JsonPropertyName("smart_count")]
    public required int? SmartCount { get; init; }

    /// <summary>
    /// The outcome graded money leans toward RELATIVE TO THE PRICE: named only when the graded money's share of a side diverges from that side's price-implied share by at least 10 points, with at least $500 on the leaning side and outside the crowded-side guard. Null when the money sits with the price (no lean), when there is no graded money, or when the price is unavailable. The same rule as the market page.
    /// </summary>
    [JsonPropertyName("smart_label")]
    public required string? SmartLabel { get; init; }

    /// <summary>
    /// When the oldest stored smart-money wallet behind this split (smart_score, smart_count and smart_label) last finished syncing. Graded wallets sync on different schedules, so this is often hours or days ago. Some holdings in the split can come from a Polymarket holder read cached for up to 3 minutes, which this time does not describe. Null when there is no split or a wallet's sync time is unknown.
    /// </summary>
    [JsonPropertyName("sharp_money_as_of")]
    public required DateTimeOffset? SharpMoneyAsOf { get; init; }

    /// <summary>
    /// Display label for the YES/outcome_index=0 side, enriched from provider outcome metadata when available.
    /// </summary>
    [JsonPropertyName("outcome_yes_label")]
    public required string? OutcomeYesLabel { get; init; }

    /// <summary>
    /// Display label for the NO/outcome_index=1 side, enriched from provider outcome metadata when available.
    /// </summary>
    [JsonPropertyName("outcome_no_label")]
    public required string? OutcomeNoLabel { get; init; }

    /// <summary>
    /// Provider-owned YES/outcome_index=0 identifier when available for trade-ticket wiring.
    /// </summary>
    [JsonPropertyName("outcome_yes_provider_id")]
    public required int? OutcomeYesProviderId { get; init; }

    /// <summary>
    /// Provider-owned NO/outcome_index=1 identifier when available for trade-ticket wiring.
    /// </summary>
    [JsonPropertyName("outcome_no_provider_id")]
    public required int? OutcomeNoProviderId { get; init; }

    [JsonPropertyName("open_interest")]
    public required double? OpenInterest { get; init; }

    [JsonPropertyName("oi_change_pct")]
    public required double? OiChangePct { get; init; }

    [JsonPropertyName("price_points")]
    public required IReadOnlyList<IReadOnlyList<double>>? PricePoints { get; init; }

    [JsonPropertyName("no_price_points")]
    public required IReadOnlyList<IReadOnlyList<double>>? NoPricePoints { get; init; }

    [JsonPropertyName("last_price")]
    public required double? LastPrice { get; init; }

    [JsonPropertyName("no_last_price")]
    public required double? NoLastPrice { get; init; }

    [JsonPropertyName("change_pct_24h")]
    public required double? ChangePct24H { get; init; }

    [JsonPropertyName("no_change_pct_24h")]
    public required double? NoChangePct24H { get; init; }

    /// <summary>
    /// Backend-owned deterministic market discovery score used by the hot sort.
    /// </summary>
    [JsonPropertyName("discover_score")]
    public required double? DiscoverScore { get; init; }

    [JsonPropertyName("score_components")]
    public required ScoreComponents ScoreComponents
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("freshness")]
    public required Freshness Freshness
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExploreMarket? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && ConditionId.ValueEquals(other.ConditionId)
            && Title.ValueEquals(other.Title)
            && Slug.ValueEquals(other.Slug)
            && UrlSlug.ValueEquals(other.UrlSlug)
            && Image.ValueEquals(other.Image)
            && Icon.ValueEquals(other.Icon)
            && Category.ValueEquals(other.Category)
            && Platform.ValueEquals(other.Platform)
            && Status.ValueEquals(other.Status)
            && Volume.ValueEquals(other.Volume)
            && Liquidity.ValueEquals(other.Liquidity)
            && LargeTradeCount.ValueEquals(other.LargeTradeCount)
            && WhaleTradeCount.ValueEquals(other.WhaleTradeCount)
            && LargeTradeDistinctWallets.ValueEquals(other.LargeTradeDistinctWallets)
            && WhaleDistinctWallets.ValueEquals(other.WhaleDistinctWallets)
            && LargeTradeTotalUsd.ValueEquals(other.LargeTradeTotalUsd)
            && WhaleTotalUsd.ValueEquals(other.WhaleTotalUsd)
            && LargeTradeLastAt.ValueEquals(other.LargeTradeLastAt)
            && WhaleLastTradeAt.ValueEquals(other.WhaleLastTradeAt)
            && EndDate.ValueEquals(other.EndDate)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && OutcomeYes.ValueEquals(other.OutcomeYes)
            && TokenIdYes.ValueEquals(other.TokenIdYes)
            && OutcomeNo.ValueEquals(other.OutcomeNo)
            && TokenIdNo.ValueEquals(other.TokenIdNo)
            && EventSlug.ValueEquals(other.EventSlug)
            && SmartScore.ValueEquals(other.SmartScore)
            && SmartCount.ValueEquals(other.SmartCount)
            && SmartLabel.ValueEquals(other.SmartLabel)
            && SharpMoneyAsOf.ValueEquals(other.SharpMoneyAsOf)
            && OutcomeYesLabel.ValueEquals(other.OutcomeYesLabel)
            && OutcomeNoLabel.ValueEquals(other.OutcomeNoLabel)
            && OutcomeYesProviderId.ValueEquals(other.OutcomeYesProviderId)
            && OutcomeNoProviderId.ValueEquals(other.OutcomeNoProviderId)
            && OpenInterest.ValueEquals(other.OpenInterest)
            && OiChangePct.ValueEquals(other.OiChangePct)
            && PricePoints.ValueEquals(other.PricePoints)
            && NoPricePoints.ValueEquals(other.NoPricePoints)
            && LastPrice.ValueEquals(other.LastPrice)
            && NoLastPrice.ValueEquals(other.NoLastPrice)
            && ChangePct24H.ValueEquals(other.ChangePct24H)
            && NoChangePct24H.ValueEquals(other.NoChangePct24H)
            && DiscoverScore.ValueEquals(other.DiscoverScore)
            && ScoreComponents.ValueEquals(other.ScoreComponents)
            && Freshness.ValueEquals(other.Freshness)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(ConditionId);
        hash.AddValue(Title);
        hash.AddValue(Slug);
        hash.AddValue(UrlSlug);
        hash.AddValue(Image);
        hash.AddValue(Icon);
        hash.AddValue(Category);
        hash.AddValue(Platform);
        hash.AddValue(Status);
        hash.AddValue(Volume);
        hash.AddValue(Liquidity);
        hash.AddValue(LargeTradeCount);
        hash.AddValue(WhaleTradeCount);
        hash.AddValue(LargeTradeDistinctWallets);
        hash.AddValue(WhaleDistinctWallets);
        hash.AddValue(LargeTradeTotalUsd);
        hash.AddValue(WhaleTotalUsd);
        hash.AddValue(LargeTradeLastAt);
        hash.AddValue(WhaleLastTradeAt);
        hash.AddValue(EndDate);
        hash.AddValue(CreatedAt);
        hash.AddValue(OutcomeYes);
        hash.AddValue(TokenIdYes);
        hash.AddValue(OutcomeNo);
        hash.AddValue(TokenIdNo);
        hash.AddValue(EventSlug);
        hash.AddValue(SmartScore);
        hash.AddValue(SmartCount);
        hash.AddValue(SmartLabel);
        hash.AddValue(SharpMoneyAsOf);
        hash.AddValue(OutcomeYesLabel);
        hash.AddValue(OutcomeNoLabel);
        hash.AddValue(OutcomeYesProviderId);
        hash.AddValue(OutcomeNoProviderId);
        hash.AddValue(OpenInterest);
        hash.AddValue(OiChangePct);
        hash.AddValue(PricePoints);
        hash.AddValue(NoPricePoints);
        hash.AddValue(LastPrice);
        hash.AddValue(NoLastPrice);
        hash.AddValue(ChangePct24H);
        hash.AddValue(NoChangePct24H);
        hash.AddValue(DiscoverScore);
        hash.AddValue(ScoreComponents);
        hash.AddValue(Freshness);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
