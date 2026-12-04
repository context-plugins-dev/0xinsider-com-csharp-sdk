using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// One ranked pre-game sports market where graded sharp money is piled on one side, with required-status category evidence from partial forward-observed Polymarket fills.
/// </summary>
public record EdgeHunterRankedSignal
{
    /// <summary>
    /// The side profitable wallets hold, as a provider-backed display label. Canonical spelling of piled_side (#16310), same value: when provider group context is unavailable it may remain a bare Yes/No/Over/Under, so do not use it alone as participant identity.
    /// </summary>
    [JsonPropertyName("side")]
    public required string? Side { get; init; }

    /// <summary>
    /// UTC time at which the snapshot that ranked this row was computed. Canonical spelling of signal_created_at (#16310), same value.
    /// </summary>
    [JsonPropertyName("ranked_at")]
    public required DateTimeOffset RankedAt { get; init; }

    /// <summary>
    /// Recorded side backing score; higher values indicate stronger backing.
    /// </summary>
    [JsonPropertyName("backing_score")]
    public required double BackingScore { get; init; }

    /// <summary>
    /// Signed share of graded money on the side, (yes_usd - no_usd)/(yes_usd + no_usd) in [-1, 1] (side-yes positive, side-no negative). Canonical spelling of smart_score (#16309, #16310), same value.
    /// </summary>
    [JsonPropertyName("side_share")]
    public required double? SideShare { get; init; }

    /// <summary>
    /// Polymarket condition id.
    /// </summary>
    [JsonPropertyName("condition_id")]
    public required string ConditionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// UTC time at which the immutable signal snapshot was computed. Every row from one snapshot shares this value; it is not provider market creation time and is not rewritten at request time. Deprecated (#16310): <c>ranked_at</c> is the canonical spelling and carries the same value; this key stays on the wire.
    /// </summary>
    [JsonPropertyName("signal_created_at")]
    public required DateTimeOffset SignalCreatedAt { get; init; }

    /// <summary>
    /// Polymarket CLOB token id (ERC1155 asset id, decimal string) for the PILED outcome; null when unavailable.
    /// </summary>
    [JsonPropertyName("token_id")]
    public required string? TokenId { get; init; }

    /// <summary>
    /// Canonical sport bucket (e.g. Basketball, Tennis); null when the raw category has no canonical mapping.
    /// </summary>
    [JsonPropertyName("category")]
    public required CategoryEdgeHunterRankedSignal? Category { get; init; }

    /// <summary>
    /// Raw provider category as stored (e.g. NBA, EPL).
    /// </summary>
    [JsonPropertyName("raw_category")]
    public required string? RawCategory { get; init; }

    [JsonPropertyName("title")]
    public required string? Title { get; init; }

    [JsonPropertyName("event_slug")]
    public required string? EventSlug { get; init; }

    /// <summary>
    /// Kickoff (UTC). In the future at SNAPSHOT time and within the requested horizon; because the response is served from a shared snapshot cached up to the ~180s TTL, a served kickoff can be up to ~180s in the past relative to the response time. Not a live guarantee that the game has not yet started.
    /// </summary>
    [JsonPropertyName("game_start_time")]
    public required DateTimeOffset? GameStartTime { get; init; }

    /// <summary>
    /// Nullable provider-backed piled-outcome display label. When provider group context is unavailable, it may remain a bare Yes/No/Over/Under; do not use it alone as participant identity. Deprecated (#16310): <c>side</c> is the canonical spelling and carries the same value; this key stays on the wire.
    /// </summary>
    [JsonPropertyName("piled_side")]
    public required string? PiledSide { get; init; }

    /// <summary>
    /// Provider binary-column selector: 0 selects outcome_yes/token_id_yes; 1 selects outcome_no/token_id_no. It does not identify home/away or a participant. Use piled_side together with title/event context for display.
    /// </summary>
    [JsonPropertyName("piled_outcome_index")]
    public required int PiledOutcomeIndex { get; init; }

    /// <summary>
    /// Piled-side dollar concentration backed_usd / (yes_usd + no_usd), in (0.5, 1] for a real pile; null when there is no sharp USD.
    /// </summary>
    [JsonPropertyName("sharp_pct")]
    public required double? SharpPct { get; init; }

    /// <summary>
    /// Raw piled-side sharp-money USD.
    /// </summary>
    [JsonPropertyName("backed_sharp_usd")]
    public required double BackedSharpUsd { get; init; }

    /// <summary>
    /// S-grade graded holders on the piled side.
    /// </summary>
    [JsonPropertyName("s_count")]
    public required int SCount { get; init; }

    /// <summary>
    /// A-grade graded holders on the piled side.
    /// </summary>
    [JsonPropertyName("a_count")]
    public required int ACount { get; init; }

    /// <summary>
    /// B-grade graded holders on the piled side.
    /// </summary>
    [JsonPropertyName("b_count")]
    public required int BCount { get; init; }

    /// <summary>
    /// Piled-side graded holder count (s_count + a_count + b_count).
    /// </summary>
    [JsonPropertyName("graded_holders")]
    public required int GradedHolders { get; init; }

    /// <summary>
    /// Best grade present on the piled side; null when none.
    /// </summary>
    [JsonPropertyName("top_grade")]
    public required TopGradeEdgeHunterRankedSignal? TopGrade { get; init; }

    /// <summary>
    /// Canonical sharp-money score (yes_usd - no_usd)/(yes_usd + no_usd) in [-1, 1] (piled-yes positive, piled-no negative). Deprecated (#16310): <c>side_share</c> is the canonical spelling and carries the same value; this key stays on the wire.
    /// </summary>
    [JsonPropertyName("smart_score")]
    public required double? SmartScore { get; init; }

    /// <summary>
    /// Cumulative provider taker volume in shares, not cash or dollars.
    /// </summary>
    [JsonPropertyName("volume")]
    public required double? Volume { get; init; }

    /// <summary>
    /// Aggregate recent flow direction on the market; null when unavailable.
    /// </summary>
    [JsonPropertyName("net_side")]
    public required NetSide? NetSide { get; init; }

    /// <summary>
    /// Recorded conviction score; higher values indicate stronger conviction.
    /// </summary>
    [JsonPropertyName("conviction_score")]
    public required double ConvictionScore { get; init; }

    /// <summary>
    /// Piled-side graded holders read one-way: their fresh open legs across the signal game's markets (cross-market within the one game; moneyline+spread family only) all back the same team, or, when the market's holder scan was complete, Polymarket's currentValue shows no opposite leg on this market worth 10% of the backed leg and no fresh leg opposes it. Null when the directional read was not computed (no groupable game, no holder-level data on this ranking path, or the enrichment read failed) or classified nobody.
    /// </summary>
    [JsonPropertyName("one_way_holder_count")]
    public required int? OneWayHolderCount { get; init; }

    /// <summary>
    /// Piled-side graded holders classified HEDGED across the game by fresh legs (they back two or more distinct teams). A wallet long both outcomes of this market is not one-way and not counted here. Null when the directional read was not computed or classified nobody.
    /// </summary>
    [JsonPropertyName("hedged_holder_count")]
    public required int? HedgedHolderCount { get; init; }

    /// <summary>
    /// Piled-side graded USD held by one-way wallets (share-weighted allocation of backed_sharp_usd). Null when the directional read was not computed or classified nobody.
    /// </summary>
    [JsonPropertyName("one_way_graded_usd")]
    public required double? OneWayGradedUsd { get; init; }

    /// <summary>
    /// One-way fraction of the piled graded dollars, in [0, 1] -- the metric orthogonal to sharp_pct. Stale, unknown, hedged, and two-sided dollars dilute it toward zero (conservative). Null when the directional read was not computed or classified nobody.
    /// </summary>
    [JsonPropertyName("directional_confidence")]
    public required double? DirectionalConfidence { get; init; }

    /// <summary>
    /// Recorded side ordering score; higher values sort first.
    /// </summary>
    [JsonPropertyName("directional_rank_score")]
    public required double DirectionalRankScore { get; init; }

    /// <summary>
    /// Category evidence over the full uncapped piled-side S/A/B holder allocation. It never changes signal membership, ordering, routing, or sizing.
    /// </summary>
    [JsonPropertyName("category_skill")]
    public required EdgeHunterCategorySkill CategorySkill
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// 1-based rank within the (min_grade-filtered) ranked result.
    /// </summary>
    [JsonPropertyName("rank")]
    public required int Rank { get; init; }

    /// <summary>
    /// Required nullable frozen metadata context. Null only during the legacy-generation transition; selected reads require sidecar readiness and fail closed with 503 instead.
    /// </summary>
    [JsonPropertyName("market_context")]
    public required EdgeHunterMarketContext? MarketContext { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
