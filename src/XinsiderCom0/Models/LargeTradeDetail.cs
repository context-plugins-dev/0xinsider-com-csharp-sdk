using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record LargeTradeDetail
{
    /// <summary>
    /// Prefixed ID (wt_...).
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("traded_at")]
    public required DateTimeOffset TradedAt { get; init; }

    [JsonPropertyName("size_usd")]
    public required double SizeUsd { get; init; }

    [JsonPropertyName("side")]
    public required Side Side
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Traded outcome label (e.g. "Yes"/"No"/team name), resolved provider-first from the trade's outcome_index against market_canonical (index 0 -&gt; yes, 1 -&gt; no). Distinct axis from side (BUY/SELL): side is the trade direction, outcome is which leg was traded. null for multi-outcome (outcome_index &gt;= 2) or unsynced markets, and for a Polymarket trade recorded before 2026-04-02T00:00:00Z unless its stored outcome_index was verified against the fill's own trade records (before that date the stored index was wrong for a large share of trades; an unverified side is unknown, not defaulted).
    /// </summary>
    [JsonPropertyName("outcome")]
    public required string? Outcome { get; init; }

    /// <summary>
    /// The Polymarket CLOB token id (ERC1155 asset id, decimal string) for the traded outcome; null when unavailable (e.g. unsynced markets) and for a Polymarket trade recorded before 2026-04-02T00:00:00Z whose traded side is not verified (the same rule as outcome).
    /// </summary>
    [JsonPropertyName("token_id")]
    public required string? TokenId { get; init; }

    [JsonPropertyName("price")]
    public required double Price { get; init; }

    /// <summary>
    /// Current trade review score on a 0..1 scale; higher values indicate a stronger review signal. This is the current response value and can differ from the recorded score. Missing measurements remain unavailable.
    /// </summary>
    [JsonPropertyName("review_score")]
    public required double ReviewScore { get; init; }

    /// <summary>
    /// Deprecated alias of review_score with the same current value and 0..1 scale. Sunset 2027-02-01 (#29352): removed from V1 on that date; read review_score.
    /// </summary>
    [JsonPropertyName("signal_score")]
    public required double SignalScore { get; init; }

    /// <summary>
    /// 0.0–1.0 review score written once when the trade row is inserted, from the trader's statistics at that moment. Populated from 2026-08-03T11:59Z; older rows return null and are never backfilled, because a backfill could only read today's statistics. If a trade is added later, its time-sensitive recorded score reflects that delay. Canonical since #16311; recorded_signal_score carries the same value.
    /// </summary>
    [JsonPropertyName("recorded_review_score")]
    public required double? RecordedReviewScore { get; init; }

    /// <summary>
    /// 0.0–1.0 review score written once when the trade row is inserted; null before 2026-08-03T11:59Z. Deprecated (#16311): <c>recorded_review_score</c> is the canonical spelling and carries the same value; this key stays on the wire until its sunset on 2027-02-01 (#29352), when it is removed.
    /// </summary>
    [JsonPropertyName("recorded_signal_score")]
    public required double? RecordedSignalScore { get; init; }

    /// <summary>
    /// Persisted live suspicion score from the scorer. Null when the row has no persisted score.
    /// </summary>
    [JsonPropertyName("suspicion_score")]
    [Minimum(0)]
    [Maximum(100)]
    public required int? SuspicionScore { get; init; }

    /// <summary>
    /// Persisted scorer track. Null when a legacy row has no stored track label.
    /// </summary>
    [JsonPropertyName("suspicion_track")]
    public required SuspicionTrack? SuspicionTrack { get; init; }

    /// <summary>
    /// This fill's size relative to its market: its share count (size_usd / price) divided by the shares the market has traded, Polymarket's recorded volume, which counts shares rather than dollars, as observed at or after the trade, so the value always falls between 0 and 1 inclusive. A 20,000-share fill is 0.00005 of a market that has traded 400M shares and 0.125 of one that has traded 160,000, which size_usd alone cannot distinguish. Absent when no volume figure recorded at or after the trade is available, or when that figure is smaller than the fill; never 0 as a stand-in and never capped at 1, because a denominator we cannot trust publishes nothing rather than a trimmed number. A market's volume keeps growing, so the same trade reports a smaller share as the market trades on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_volume_share")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public double? MarketVolumeShare { get; init; }

    [JsonPropertyName("trader")]
    public required Trader Trader
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("market")]
    public required Market Market
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("counterparty_analysis")]
    public required CounterpartyAnalysis CounterpartyAnalysis
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
