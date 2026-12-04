using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// A trader's sports and esports daily P&amp;L object. <c>id</c>, <c>freshness_at</c>, <c>series_status</c> and <c>realized</c> are always present. The five sections -- <c>entries</c>, <c>stats</c>, <c>monthly</c>, <c>year_totals</c>, <c>drawdown</c> -- are present unless the request's <c>sections</c> parameter excluded them, so a request that sends no <c>sections</c> always carries all five. An excluded section is absent from the object, never null and never an empty array. While <c>series_status</c> is <c>pending</c> the sections are empty and never mean zero.
/// </summary>
public record TraderPnl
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

    /// <summary>
    /// Representation parameters applied to this body. Present only when the request sent <c>from</c>, <c>to</c> or <c>sections</c>; omitted otherwise, which is what keeps a no-parameter response identical to the one this route served before the parameters existed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("view")]
    public View0XinsiderComTradersApi? View { get; init; }

    /// <summary>
    /// RFC3339 served-freshness clock: when the wallet's sports and esports record, which this series is read from, was last computed, or, for a wallet that traded no sports or esports market (#30589, #30657) or trades only combos (#30637) and so has no record, its last completed sync; null while series_status is pending. Always present, so read it as a value that can be null rather than a key that can be missing.
    /// </summary>
    [JsonPropertyName("freshness_at")]
    public required DateTimeOffset? FreshnessAt { get; init; }

    /// <summary>
    /// <c>ready</c> when the series is served; an empty one is a wallet with no sports or esports day, or one that traded no sports or esports market (#30589, #30657) or trades only combos (#30637). <c>pending</c> when the wallet's sports and esports record does not carry the daily series yet: every section is empty, realized is null, and the empty sections never mean zero. Retry later.
    /// </summary>
    [JsonPropertyName("series_status")]
    public required SeriesStatus SeriesStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How the daily series adds up to the wallet's Sports P&amp;L, full precision: dated_pnl + undated_pnl = realized_pnl. null while series_status is pending, and for a wallet that traded no sports or esports market or trades only combos, which has no record (#30589, #30657, #30637).
    /// </summary>
    [JsonPropertyName("realized")]
    public required Realized? Realized { get; init; }

    /// <summary>
    /// Sports and esports daily P&amp;L series (oldest-first): one point for each UTC day with realized P&amp;L or sports and esports volume. Present unless the request's <c>sections</c> excluded it, and clipped to <c>from</c>/<c>to</c> when either is set. cumulative_profit and total_pnl are the running sum of daily_change from the start of the history, so a clipped slice keeps the same economic meaning; view.anchor carries the point before the window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entries")]
    public IReadOnlyList<Entry>? Entries { get; init; }

    /// <summary>
    /// Pre-derived period stats. Present unless the request's <c>sections</c> excluded it. Always the published all/90d/30d/7d windows over the full stored history; <c>from</c>/<c>to</c> never recompute them over the request's range.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stats")]
    public StatsTraderPnl? Stats { get; init; }

    /// <summary>
    /// Per-month P&amp;L aggregation. Present unless the request's <c>sections</c> excluded it. Whole months over the full stored history, never clipped to <c>from</c>/<c>to</c>, so a month is never a partial month.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("monthly")]
    public IReadOnlyList<Monthly>? Monthly { get; init; }

    /// <summary>
    /// Per-year P&amp;L totals (ascending by year). Present unless the request's <c>sections</c> excluded it. Whole years over the full stored history, never clipped to <c>from</c>/<c>to</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("year_totals")]
    public IReadOnlyList<YearTotal>? YearTotals { get; init; }

    /// <summary>
    /// Underwater (drawdown) series. Present unless the request's <c>sections</c> excluded it, and clipped to <c>from</c>/<c>to</c> when either is set. The running peak behind each point is the full-history peak, so a clipped slice is not rebased; view.anchor.drawdown carries the value at the point before the window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("drawdown")]
    public IReadOnlyList<Drawdown>? Drawdown { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TraderPnl? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && View.ValueEquals(other.View)
            && FreshnessAt.ValueEquals(other.FreshnessAt)
            && SeriesStatus.ValueEquals(other.SeriesStatus)
            && Realized.ValueEquals(other.Realized)
            && Entries.ValueEquals(other.Entries)
            && Stats.ValueEquals(other.Stats)
            && Monthly.ValueEquals(other.Monthly)
            && YearTotals.ValueEquals(other.YearTotals)
            && Drawdown.ValueEquals(other.Drawdown)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(View);
        hash.AddValue(FreshnessAt);
        hash.AddValue(SeriesStatus);
        hash.AddValue(Realized);
        hash.AddValue(Entries);
        hash.AddValue(Stats);
        hash.AddValue(Monthly);
        hash.AddValue(YearTotals);
        hash.AddValue(Drawdown);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
