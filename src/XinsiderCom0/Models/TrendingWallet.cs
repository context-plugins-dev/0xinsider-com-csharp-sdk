using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record TrendingWallet
{
    /// <summary>
    /// Prefixed trader ID (<c>trd_...</c>).
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("address")]
    public required string Address
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// 1-based rank within the full ranked set (stable across pages).
    /// </summary>
    [JsonPropertyName("rank")]
    public required int Rank { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("username")]
    public string? Username { get; init; }

    /// <summary>
    /// Official Polymarket avatar URL (profileImage).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profile_image_url")]
    public string? ProfileImageUrl { get; init; }

    /// <summary>
    /// Real provider platform; surfaced, never coerced. Polymarket only.
    /// </summary>
    [JsonPropertyName("platform")]
    public string Platform { get; } = "polymarket";

    /// <summary>
    /// Polymarket weekly/monthly P&amp;L for the wallet in USD, taken from Polymarket's canonical leaderboard (data-api.polymarket.com/v2/leaderboard?time_period=week|month&amp;sort_by=PNL). This is the ranking axis and the rows are returned in Polymarket's by-PNL order; it is the provider's number, not a locally summed realized-leaf total.
    /// </summary>
    [JsonPropertyName("trending_pnl_usd")]
    public required double TrendingPnlUsd { get; init; }

    /// <summary>
    /// Both-sides cash volume over the window in USD, from Polymarket GET /v2/user-volume (volume_usdc). Omitted when Polymarket served no volume for the wallet: an absent observation, never zero. Polymarket tracks volume in whole UTC days, so this window is the whole-day span covering the requested one, which is not the exact span trending_pnl_usd was scored over.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("window_volume_usd")]
    public double? WindowVolumeUsd { get; init; }

    /// <summary>
    /// Both-sides traded volume over the window in SHARES, from the Polymarket leaderboard row, whose own schema states the figure is never USD. Omitted when the row carried none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("window_volume_shares")]
    public double? WindowVolumeShares { get; init; }

    [JsonPropertyName("window_markets_traded")]
    public required int WindowMarketsTraded { get; init; }

    /// <summary>
    /// Distinct in-window UTC trade days from our trades (0 if the winner is not in our DB).
    /// </summary>
    [JsonPropertyName("window_trade_days")]
    public required int WindowTradeDays { get; init; }

    /// <summary>
    /// All-time trader grade; a separate axis from streak_tier. Led by realized profit on sports and esports markets (the money actually banked, about 95 percent of the grade; since 2026-10-22, the sports and esports share of the wallet's realized P&amp;L), with forecasting calibration, risk-adjusted returns, and consistency as the tie-breaker and proven-trader guardrails: any grade above C requires verified net-positive realized profit on those markets, and the top grades also require a real track record of resolved sports and esports markets plus a survivable drawdown. Relative, so it drifts as the cohort moves. Omitted when the trader is Unranked (fewer than 5 markets, or too little verified record to cohort-rank).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("grade")]
    public Grade0XinsiderComLeaderboardApi? Grade { get; init; }

    /// <summary>
    /// Hot-streak tier (trailing-7d cross-sectional percentile). Omitted when there is no recent activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("streak_tier")]
    public StreakTier? StreakTier { get; init; }

    /// <summary>
    /// Additive (#29971): the wallet's sports and esports realized P&amp;L in USD, the same figure as pnl.in_scope.realized_pnl on GET /api/v1/trader/{address} and the 0xinsider profile's Sports P&amp;L, as of the board's last rebuild. Context only: it does not affect the ranking, which follows trending_pnl_usd. Omitted when the wallet is not in the 0xinsider database or has no sports and esports record yet: absent means not computed, never zero.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("in_scope_realized_pnl")]
    public double? InScopeRealizedPnl { get; init; }

    /// <summary>
    /// Deprecated since 2026-10-27 and never sent. It was Polymarket's net total P&amp;L over every Polymarket market of the wallet, and wallet figures cover sports and esports markets only (#29971). Read in_scope_realized_pnl.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("all_time_pnl_usd")]
    public double? AllTimePnlUsd { get; init; }

    /// <summary>
    /// Deprecated since 2026-10-27 and never sent. It was the neg-risk conversion correction to the wallet-wide all_time_pnl_usd (#29971). Its sports and esports part is inside in_scope_realized_pnl.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pnl_correction")]
    public PnlCorrectionTrendingWallet? PnlCorrection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("all_time_score")]
    public double? AllTimeScore { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_synced")]
    public DateTimeOffset? LastSynced { get; init; }

    /// <summary>
    /// The wallet's sports and esports realized P&amp;L on each UTC day of the window, ascending, one point a day, pnl_usd 0 on a day with none: the same in-scope realized day series the trader P&amp;L endpoint serves. Empty while daily_pnl_series_status is pending, which never means zero. It leaves out non-sports markets, so it does not sum to trending_pnl_usd, which is Polymarket's leaderboard figure across all markets.
    /// </summary>
    [JsonPropertyName("daily_pnl_series")]
    public required IReadOnlyList<DailyPnlSeries> DailyPnlSeries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>ready</c> when daily_pnl_series is served; an all-zero one is a wallet with no sports or esports P&amp;L in the window. <c>pending</c> when the wallet's sports and esports record does not carry its daily series yet, or the wallet is not in the 0xinsider database: daily_pnl_series is empty and never means zero. Retry later.
    /// </summary>
    [JsonPropertyName("daily_pnl_series_status")]
    public required DailyPnlSeriesStatus DailyPnlSeriesStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TrendingWallet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Address.ValueEquals(other.Address)
            && Rank.ValueEquals(other.Rank)
            && Username.ValueEquals(other.Username)
            && ProfileImageUrl.ValueEquals(other.ProfileImageUrl)
            && Platform.ValueEquals(other.Platform)
            && TrendingPnlUsd.ValueEquals(other.TrendingPnlUsd)
            && WindowVolumeUsd.ValueEquals(other.WindowVolumeUsd)
            && WindowVolumeShares.ValueEquals(other.WindowVolumeShares)
            && WindowMarketsTraded.ValueEquals(other.WindowMarketsTraded)
            && WindowTradeDays.ValueEquals(other.WindowTradeDays)
            && Grade.ValueEquals(other.Grade)
            && StreakTier.ValueEquals(other.StreakTier)
            && InScopeRealizedPnl.ValueEquals(other.InScopeRealizedPnl)
            && AllTimePnlUsd.ValueEquals(other.AllTimePnlUsd)
            && PnlCorrection.ValueEquals(other.PnlCorrection)
            && AllTimeScore.ValueEquals(other.AllTimeScore)
            && LastSynced.ValueEquals(other.LastSynced)
            && DailyPnlSeries.ValueEquals(other.DailyPnlSeries)
            && DailyPnlSeriesStatus.ValueEquals(other.DailyPnlSeriesStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Address);
        hash.AddValue(Rank);
        hash.AddValue(Username);
        hash.AddValue(ProfileImageUrl);
        hash.AddValue(Platform);
        hash.AddValue(TrendingPnlUsd);
        hash.AddValue(WindowVolumeUsd);
        hash.AddValue(WindowVolumeShares);
        hash.AddValue(WindowMarketsTraded);
        hash.AddValue(WindowTradeDays);
        hash.AddValue(Grade);
        hash.AddValue(StreakTier);
        hash.AddValue(InScopeRealizedPnl);
        hash.AddValue(AllTimePnlUsd);
        hash.AddValue(PnlCorrection);
        hash.AddValue(AllTimeScore);
        hash.AddValue(LastSynced);
        hash.AddValue(DailyPnlSeries);
        hash.AddValue(DailyPnlSeriesStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
