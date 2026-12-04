using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// One explicitly observation-only holder-pile measurement. It is evidence for cohort evaluation, not an execution instruction, and is isolated from the funded Edge Hunter signals view.
/// </summary>
public record EdgeHunterObservation
{
    /// <summary>
    /// The side profitable wallets hold, as a provider-backed display label. Canonical spelling of piled_side (#16310), same value: when provider group context is unavailable it may remain a bare Yes/No/Over/Under, so do not use it alone as participant identity.
    /// </summary>
    [JsonPropertyName("side")]
    public required string? Side { get; init; }

    /// <summary>
    /// Recorded side backing score; higher values indicate stronger backing.
    /// </summary>
    [JsonPropertyName("backing_score")]
    [Minimum(0.0)]
    public required double BackingScore { get; init; }

    /// <summary>
    /// Signed share of graded money on the side, in [-1, 1]. Canonical spelling of smart_score (#16309, #16310), same value.
    /// </summary>
    [JsonPropertyName("side_share")]
    [Minimum(-1.0)]
    [Maximum(1.0)]
    public required double SideShare { get; init; }

    /// <summary>
    /// Raw Polymarket condition id.
    /// </summary>
    [JsonPropertyName("condition_id")]
    public required string ConditionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Provider-backed Polymarket CLOB token id for the piled outcome. Rows without a verified token terminate before emission.
    /// </summary>
    [JsonPropertyName("token_id")]
    public required string TokenId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Canonical sport bucket.
    /// </summary>
    [JsonPropertyName("category")]
    public required Category Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Raw provider category as stored.
    /// </summary>
    [JsonPropertyName("raw_category")]
    public required string? RawCategory { get; init; }

    /// <summary>
    /// Provider-backed market title.
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("event_slug")]
    public required string? EventSlug { get; init; }

    /// <summary>
    /// Provider event id when available.
    /// </summary>
    [JsonPropertyName("event_id")]
    public required string? EventId { get; init; }

    /// <summary>
    /// Provider parent-event id used as the first event-cap identity when available.
    /// </summary>
    [JsonPropertyName("parent_event_id")]
    public required string? ParentEventId { get; init; }

    /// <summary>
    /// Provider-backed kickoff time in UTC.
    /// </summary>
    [JsonPropertyName("game_start_time")]
    public required DateTimeOffset GameStartTime { get; init; }

    /// <summary>
    /// UTC instant when this row finished provider/holder evaluation.
    /// </summary>
    [JsonPropertyName("observed_at")]
    public required DateTimeOffset ObservedAt { get; init; }

    /// <summary>
    /// Source cohort or additive projection view. emerging_pile is projected from wider_holder after source computation, overlaps its funnel denominator, and uses the source row's directional evidence.
    /// </summary>
    [JsonPropertyName("cohort")]
    public required Cohort Cohort
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Which evaluation place in its sport the row took this refresh. most_held: a wider_holder place for up to 8 markets per sport kicking off within 24 hours, most graded holders first, kept until kickoff while the holder page still shows a card or could not be read; also every in_play row, whose places go most graded holders first. soonest_kickoff: a wider_holder place among the sport's 8 soonest kickoffs, which is not kept. emerging_pile rows carry their source wider_holder row's value. Filter on most_held to keep the most-held selection. most_held_48h: every row of an admission=most_held_48h response, which is that opt-in selection (up to 8 markets per sport within 48 hours, most graded holders first, recomputed every refresh), including a market a default place also evaluates; it never appears on a default response.
    /// </summary>
    [JsonPropertyName("admitted_by")]
    public required AdmittedBy AdmittedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Always true. This row must not be routed to an order executor.
    /// </summary>
    [JsonPropertyName("observation_only")]
    public bool ObservationOnly { get; } = true;

    /// <summary>
    /// Nullable provider-backed piled-outcome display label. When provider group context is unavailable, it may remain a bare Yes/No/Over/Under; do not use it alone as participant identity. Deprecated (#16310): <c>side</c> is the canonical spelling and carries the same value; this key stays on the wire.
    /// </summary>
    [JsonPropertyName("piled_side")]
    public required string? PiledSide { get; init; }

    /// <summary>
    /// Provider binary-column selector: 0 selects outcome_yes/token_id_yes; 1 selects outcome_no/token_id_no. It does not identify home/away or a participant. Use piled_side together with title/event context for display.
    /// </summary>
    [JsonPropertyName("piled_outcome_index")]
    public required PiledOutcomeIndex PiledOutcomeIndex
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Aggregate piled-side market midpoint recorded at observed_at. This is an observation price mark, not a wallet entry cost.
    /// </summary>
    [JsonPropertyName("backed_price")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public required double BackedPrice { get; init; }

    /// <summary>
    /// Piled-side graded-holder dollar concentration.
    /// </summary>
    [JsonPropertyName("sharp_pct")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public required double SharpPct { get; init; }

    /// <summary>
    /// Raw graded-holder USD on the piled outcome.
    /// </summary>
    [JsonPropertyName("backed_sharp_usd")]
    [Minimum(0.0)]
    public required double BackedSharpUsd { get; init; }

    [JsonPropertyName("s_count")]
    [Minimum(0)]
    public required int SCount { get; init; }

    [JsonPropertyName("a_count")]
    [Minimum(0)]
    public required int ACount { get; init; }

    [JsonPropertyName("b_count")]
    [Minimum(0)]
    public required int BCount { get; init; }

    /// <summary>
    /// Piled-side S/A/B holder count.
    /// </summary>
    [JsonPropertyName("graded_holders")]
    [Minimum(1)]
    public required int GradedHolders { get; init; }

    [JsonPropertyName("top_grade")]
    public required TopGrade TopGrade
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Canonical signed holder-pile score. Deprecated (#16310): <c>side_share</c> is the canonical spelling and carries the same value; this key stays on the wire.
    /// </summary>
    [JsonPropertyName("smart_score")]
    [Minimum(-1.0)]
    [Maximum(1.0)]
    public required double SmartScore { get; init; }

    /// <summary>
    /// Cumulative provider taker volume in shares, not cash or dollars.
    /// </summary>
    [JsonPropertyName("volume")]
    [ExclusiveMinimum(0)]
    public required double Volume { get; init; }

    /// <summary>
    /// Recorded conviction score; higher values indicate stronger conviction.
    /// </summary>
    [JsonPropertyName("conviction_score")]
    [Minimum(0.0)]
    public required double ConvictionScore { get; init; }

    /// <summary>
    /// Whether the provider holder page came from the shared cache or a live provider read.
    /// </summary>
    [JsonPropertyName("provider_read_source")]
    public required ProviderReadSource ProviderReadSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// True only when the provider page read for each outcome token listed every holder of that token. Observation collection reads one 100-row page per token; a token with more holders stays incomplete. False means holder counts and dollar totals measure the observed positive-holder subset. sharp_pct describes that observed subset and is not a lower bound on the full-population percentage. Incomplete scans cannot satisfy a future capital-promotion gate.
    /// </summary>
    [JsonPropertyName("holder_scan_complete")]
    public required bool HolderScanComplete { get; init; }

    /// <summary>
    /// Proven provider holder observation time. A warm cache hit uses only the original provider completion time from its companion metadata, never cache-read time. A wider_holder or emerging_pile row whose holder read did not finish or failed in the current pass may reuse that market's last pregame holder page for up to 15 minutes; an in_play row may reuse its last in-play page, read after the provider reported the game live and never before that market's own kickoff, for up to 10 minutes. Both ages are counted when the snapshot is computed. Either reuse carries that page's original time here and provider_read_source cached. A pregame market more than an hour before kickoff reuses its last page the same way until that page is 10 minutes old, and only then is read again. Once that market's own kickoff has passed, an in_play row with provider_read_source cached, a warm hit or a reuse, never carries a page read before it. Null, malformed, future, or stale holder time fails in-play closed.
    /// </summary>
    [JsonPropertyName("holder_snapshot_at")]
    public required DateTimeOffset? HolderSnapshotAt { get; init; }

    /// <summary>
    /// Truthful state of the directional read, which classifies each graded holder by its fresh synced legs across the game's markets and, when holder_scan_complete is true, by Polymarket's currentValue on both outcomes of this market. A wider_holder row can remain emitted with unavailable and terminal wider_holder_emitted; in_play fails closed instead and terminates as in_play_directional_unavailable.
    /// </summary>
    [JsonPropertyName("directional_status")]
    public required DirectionalStatus DirectionalStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("one_way_holder_count")]
    [Minimum(0)]
    public required int? OneWayHolderCount { get; init; }

    [JsonPropertyName("hedged_holder_count")]
    [Minimum(0)]
    public required int? HedgedHolderCount { get; init; }

    [JsonPropertyName("one_way_graded_usd")]
    [Minimum(0.0)]
    public required double? OneWayGradedUsd { get; init; }

    [JsonPropertyName("directional_confidence")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public required double? DirectionalConfidence { get; init; }

    /// <summary>
    /// Recorded side ordering score; higher values sort first.
    /// </summary>
    [JsonPropertyName("directional_rank_score")]
    [Minimum(0.0)]
    public required double DirectionalRankScore { get; init; }

    /// <summary>
    /// 1-based rank within this observation cohort and snapshot.
    /// </summary>
    [JsonPropertyName("rank")]
    [Minimum(1)]
    public required int Rank { get; init; }

    /// <summary>
    /// Required nullable frozen metadata context. Null only during the legacy-generation transition; selected reads require sidecar readiness and fail closed with 503 instead.
    /// </summary>
    [JsonPropertyName("market_context")]
    public required EdgeHunterMarketContext? MarketContext { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
