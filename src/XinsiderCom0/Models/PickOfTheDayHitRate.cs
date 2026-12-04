using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record PickOfTheDayHitRate
{
    /// <summary>
    /// Number of decided picks that won.
    /// </summary>
    [JsonPropertyName("wins")]
    public required int Wins { get; init; }

    /// <summary>
    /// Number of decided picks that lost.
    /// </summary>
    [JsonPropertyName("losses")]
    public required int Losses { get; init; }

    /// <summary>
    /// Number of decided picks (wins + losses); excludes void and pending.
    /// </summary>
    [JsonPropertyName("decided")]
    public required int Decided { get; init; }

    /// <summary>
    /// Rolling hit rate as a percentage (wins / decided * 100, to 1 decimal); 0 when none are decided.
    /// </summary>
    [JsonPropertyName("pct")]
    public required double Pct { get; init; }

    /// <summary>
    /// Number of picks that resolved void (excluded from the hit rate).
    /// </summary>
    [JsonPropertyName("void")]
    public required int Void { get; init; }

    /// <summary>
    /// Number of picks still pending resolution (excluded from the hit rate).
    /// </summary>
    [JsonPropertyName("pending")]
    public required int Pending { get; init; }

    /// <summary>
    /// The flat stake every money figure here assumes, in USD: 1000 since 2026-09-22 (100 before). Always present.
    /// </summary>
    [JsonPropertyName("stake_usd")]
    public required double StakeUsd { get; init; }

    /// <summary>
    /// Cumulative profit (USD) of a stake_usd-per-pick strategy over visible valued settled picks: a priced win pays stake_usd/backed_price - stake_usd, every visible loss pays -stake_usd independent of price. A void is not staked and adds nothing. An unpriced visible win and a current non-Insider row whose price is gated remain in wins/losses but are excluded from price-derived totals.
    /// </summary>
    [JsonPropertyName("net_profit_usd")]
    public required double NetProfitUsd { get; init; }

    /// <summary>
    /// Total staked (USD) = stake_usd * count of visible valued settled picks: every visible loss and every priced win. Voids, unpriced wins and current non-Insider rows whose price is gated are excluded.
    /// </summary>
    [JsonPropertyName("staked_usd")]
    public required double StakedUsd { get; init; }

    /// <summary>
    /// Return on the staked amount as a percentage (net_profit_usd / staked_usd * 100, to 1 decimal); 0 when nothing is staked.
    /// </summary>
    [JsonPropertyName("roi_pct")]
    public required double RoiPct { get; init; }

    /// <summary>
    /// Pre-formatted net profit for display, e.g. "+$100" / "-$40". Whole dollars, signed, round-then-signed so a rounds-to-zero record reads "+$0" (never "-$0"). Convenience only; net_profit_usd is the source value.
    /// </summary>
    [JsonPropertyName("net_profit_display")]
    public required string NetProfitDisplay
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Pre-formatted ROI for display, e.g. "+8.3%" / "-20.0%". One decimal, signed, round-then-signed so a rounds-to-zero record reads "+0.0%" (never "-0.0%"). Convenience only; roi_pct is the source value.
    /// </summary>
    [JsonPropertyName("roi_display")]
    public required string RoiDisplay
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Pre-formatted win rate for display, e.g. "92.3%". One decimal, unsigned. Convenience only; pct is the source value.
    /// </summary>
    [JsonPropertyName("win_rate_display")]
    public required string WinRateDisplay
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Cumulative net return in stake units over the same valued win/loss population as net_profit_usd.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unit_score")]
    public double? UnitScore { get; init; }

    /// <summary>
    /// Backend-formatted signed cumulative unit score, for example "+1.25u". Omitted when no valued settled pick contributes to the aggregate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unit_score_display")]
    public string? UnitScoreDisplay { get; init; }

    /// <summary>
    /// Visible resolved archive rows with no CLV capture disposition yet.
    /// </summary>
    [JsonPropertyName("clv_pending")]
    public required int ClvPending { get; init; }

    /// <summary>
    /// Visible resolved archive rows with a terminal non-measured CLV disposition.
    /// </summary>
    [JsonPropertyName("clv_unavailable")]
    public required int ClvUnavailable { get; init; }

    /// <summary>
    /// Aggregate CLV state. Counts remain available for mixed measured/pending/unavailable populations.
    /// </summary>
    [JsonPropertyName("clv_state")]
    public required ClvState ClvState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Visible resolved archive rows with valid basis-specific CLV entry evidence. Known-source bases require CLOB provenance; historical_provider_price_match instead requires source provenance to remain null and the latest provider p entry in the one-hour window at or before publication to match the stored display.
    /// </summary>
    [JsonPropertyName("clv_eligible")]
    public required int ClvEligible { get; init; }

    /// <summary>
    /// Every visible resolved archive row, including post-kickoff picks. A price-gated current row is excluded until its backed side becomes visible.
    /// </summary>
    [JsonPropertyName("clv_total")]
    public required int ClvTotal { get; init; }

    /// <summary>
    /// Eligible resolved public rows with a measured Polymarket CLOB close.
    /// </summary>
    [JsonPropertyName("clv_measured")]
    public required int ClvMeasured { get; init; }

    /// <summary>
    /// Visible resolved rows published before kickoff. This is the CLV coverage denominator.
    /// </summary>
    [JsonPropertyName("clv_applicable")]
    public required int ClvApplicable { get; init; }

    /// <summary>
    /// Visible resolved rows published after kickoff. These rows remain public but do not enter coverage.
    /// </summary>
    [JsonPropertyName("clv_not_applicable")]
    public required int ClvNotApplicable { get; init; }

    /// <summary>
    /// Measured divided by clv_applicable as a percentage. Omitted when clv_applicable is zero.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clv_coverage_pct")]
    public double? ClvCoveragePct { get; init; }

    /// <summary>
    /// Backend-formatted measured/clv_applicable coverage percentage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clv_coverage_display")]
    public string? ClvCoverageDisplay { get; init; }

    /// <summary>
    /// Backend-owned coverage count text, including the excluded post-kickoff count.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clv_coverage_explanation")]
    public string? ClvCoverageExplanation { get; init; }

    /// <summary>
    /// Arithmetic mean of per-pick ratio CLV, (close / entry - 1) * 100. A cheap entry weighs more here than a favorite, so the headline average is clv_avg_pp; this field is kept for continuity. Suppressed until at least five measured rows exist.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clv_avg_pct")]
    public double? ClvAvgPct { get; init; }

    /// <summary>
    /// Backend-formatted signed average CLV percentage, present when clv_avg_pct is present.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clv_avg_display")]
    public string? ClvAvgDisplay { get; init; }

    /// <summary>
    /// Arithmetic mean of the measured closing-line move in percentage points, (close - entry) * 100, so every pick counts on the same scale. The headline CLV average. Covers the same measured rows as clv_avg_pct and is suppressed under the same five-row floor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clv_avg_pp")]
    public double? ClvAvgPp { get; init; }

    /// <summary>
    /// Backend-formatted signed average in percentage points, for example "+0.4 pp"; a value that rounds to zero reads "0.0 pp". Present when clv_avg_pp is present.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clv_avg_pp_display")]
    public string? ClvAvgPpDisplay { get; init; }

    /// <summary>
    /// Measured public rows where close is strictly greater than entry.
    /// </summary>
    [JsonPropertyName("clv_beats_close")]
    public required int ClvBeatsClose { get; init; }

    /// <summary>
    /// Measured public rows where close exactly equals entry.
    /// </summary>
    [JsonPropertyName("clv_ties")]
    public required int ClvTies { get; init; }

    /// <summary>
    /// Cumulative track-record series, one point per decided (win/loss) pick in ascending pick_date order (pending and void picks add no point). A non-valued decided row carries cumulative profit forward while advancing hit rate. The last point's net_profit_usd and hit_rate_pct equal the headline net_profit_usd and pct by construction. Empty when nothing is decided.
    /// </summary>
    [JsonPropertyName("series")]
    public required IReadOnlyList<Series> Series
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PickOfTheDayHitRate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Wins.ValueEquals(other.Wins)
            && Losses.ValueEquals(other.Losses)
            && Decided.ValueEquals(other.Decided)
            && Pct.ValueEquals(other.Pct)
            && Void.ValueEquals(other.Void)
            && Pending.ValueEquals(other.Pending)
            && StakeUsd.ValueEquals(other.StakeUsd)
            && NetProfitUsd.ValueEquals(other.NetProfitUsd)
            && StakedUsd.ValueEquals(other.StakedUsd)
            && RoiPct.ValueEquals(other.RoiPct)
            && NetProfitDisplay.ValueEquals(other.NetProfitDisplay)
            && RoiDisplay.ValueEquals(other.RoiDisplay)
            && WinRateDisplay.ValueEquals(other.WinRateDisplay)
            && UnitScore.ValueEquals(other.UnitScore)
            && UnitScoreDisplay.ValueEquals(other.UnitScoreDisplay)
            && ClvPending.ValueEquals(other.ClvPending)
            && ClvUnavailable.ValueEquals(other.ClvUnavailable)
            && ClvState.ValueEquals(other.ClvState)
            && ClvEligible.ValueEquals(other.ClvEligible)
            && ClvTotal.ValueEquals(other.ClvTotal)
            && ClvMeasured.ValueEquals(other.ClvMeasured)
            && ClvApplicable.ValueEquals(other.ClvApplicable)
            && ClvNotApplicable.ValueEquals(other.ClvNotApplicable)
            && ClvCoveragePct.ValueEquals(other.ClvCoveragePct)
            && ClvCoverageDisplay.ValueEquals(other.ClvCoverageDisplay)
            && ClvCoverageExplanation.ValueEquals(other.ClvCoverageExplanation)
            && ClvAvgPct.ValueEquals(other.ClvAvgPct)
            && ClvAvgDisplay.ValueEquals(other.ClvAvgDisplay)
            && ClvAvgPp.ValueEquals(other.ClvAvgPp)
            && ClvAvgPpDisplay.ValueEquals(other.ClvAvgPpDisplay)
            && ClvBeatsClose.ValueEquals(other.ClvBeatsClose)
            && ClvTies.ValueEquals(other.ClvTies)
            && Series.ValueEquals(other.Series)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Wins);
        hash.AddValue(Losses);
        hash.AddValue(Decided);
        hash.AddValue(Pct);
        hash.AddValue(Void);
        hash.AddValue(Pending);
        hash.AddValue(StakeUsd);
        hash.AddValue(NetProfitUsd);
        hash.AddValue(StakedUsd);
        hash.AddValue(RoiPct);
        hash.AddValue(NetProfitDisplay);
        hash.AddValue(RoiDisplay);
        hash.AddValue(WinRateDisplay);
        hash.AddValue(UnitScore);
        hash.AddValue(UnitScoreDisplay);
        hash.AddValue(ClvPending);
        hash.AddValue(ClvUnavailable);
        hash.AddValue(ClvState);
        hash.AddValue(ClvEligible);
        hash.AddValue(ClvTotal);
        hash.AddValue(ClvMeasured);
        hash.AddValue(ClvApplicable);
        hash.AddValue(ClvNotApplicable);
        hash.AddValue(ClvCoveragePct);
        hash.AddValue(ClvCoverageDisplay);
        hash.AddValue(ClvCoverageExplanation);
        hash.AddValue(ClvAvgPct);
        hash.AddValue(ClvAvgDisplay);
        hash.AddValue(ClvAvgPp);
        hash.AddValue(ClvAvgPpDisplay);
        hash.AddValue(ClvBeatsClose);
        hash.AddValue(ClvTies);
        hash.AddValue(Series);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
