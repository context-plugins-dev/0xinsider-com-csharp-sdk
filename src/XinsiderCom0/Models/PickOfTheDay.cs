using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record PickOfTheDay
{
    /// <summary>
    /// Full success containing entitled proof-readable picks.
    /// </summary>
    [JsonPropertyName("state")]
    public string State { get; } = "full";

    /// <summary>
    /// The pick's local publication date (YYYY-MM-DD).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pick_date")]
    public DateTimeOffset? PickDate { get; init; }

    /// <summary>
    /// Deprecated compatibility daily release slot; use pick_id for identity and publication_order for scheduling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pick_rank")]
    [Minimum(1)]
    [Maximum(30)]
    public int? PickRank { get; init; }

    /// <summary>
    /// Published picks for this product day in the returned display order. Use pick_id for identity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("picks")]
    public IReadOnlyList<PickOfTheDay>? Picks { get; init; }

    /// <summary>
    /// Number of items in <c>picks</c>: the proof-readable picks. Picks held in <c>proof_pending_picks</c> are not counted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pick_count")]
    [Minimum(0)]
    [Maximum(25)]
    public int? PickCount { get; init; }

    /// <summary>
    /// Rank-ordered entitled selections that have not released. Every row retains release_at and kickoff; unauthorized scheduled ranks appear only in identity-free locked_picks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduled_picks")]
    public IReadOnlyList<ScheduledPickSlot>? ScheduledPicks { get; init; }

    /// <summary>
    /// Human-readable matchup (e.g. "Portugal vs. Uzbekistan").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchup")]
    public string? Matchup { get; init; }

    /// <summary>
    /// Recorded canonical sport category. Prefer display_category for the public competition label.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public string? Category { get; init; }

    /// <summary>
    /// Frozen public presentation category. Tennis uses the provider-verified ATP or WTA tour, including Wimbledon and doubles; unknown tours retain Tennis. Every men's and women's cricket competition uses Cricket. Other sports use the curated league, esports title or soccer competition label, then the provider series name without its season year, then category when no competition is known. The canonical category and measured cohort are unchanged: an esports title still uses the pooled Esports category. Optional for mixed-version client compatibility.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("display_category")]
    public string? DisplayCategory { get; init; }

    /// <summary>
    /// Provider platform. Always polymarket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public Platform0XinsiderComPickOfTheDayApi? Platform { get; init; }

    /// <summary>
    /// The pick's stored release instant. Use the returned timestamp; published_at records when publication occurred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("release_at")]
    public DateTimeOffset? ReleaseAt { get; init; }

    /// <summary>
    /// True only before the pick's stored release instant (a pre-release embargo flag); effectively always false on a served, already-published pick. To detect that the backed game has kicked off, use <c>game_started</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_locked")]
    public bool? IsLocked { get; init; }

    /// <summary>
    /// True once the backed game's kickoff has passed (kickoff &lt;= now). When true the snapshotted pre-game price is no longer actionable. Absent for a legacy pick with no stored kickoff (treat as not-started).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("game_started")]
    public bool? GameStarted { get; init; }

    /// <summary>
    /// Whether the backed game is over according to the cached live scoreboard, read at serve time. Tells a finished game from one still in play before <c>outcome</c> settles. Omitted when the pick has no event slug or no scoreboard is cached for it; absence is unknown, never false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("game_ended")]
    public bool? GameEnded { get; init; }

    /// <summary>
    /// Settlement outcome of the backed side; 'pending' until the market resolves.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcome")]
    public Outcome0XinsiderComPickOfTheDayApi? Outcome { get; init; }

    /// <summary>
    /// Pre-formatted SETTLEMENT STATUS for display: "Win" / "Loss" / "Void" / "Pending" -- the outcome enum above as a label. Convenience only; outcome is the source value. NOTE: this is the win/loss STATUS, not the backed side. The backed side is pick_outcome_label ("Belgium (-2.5)") -- a different field answering a different question.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcome_display")]
    public string? OutcomeDisplay { get; init; }

    /// <summary>
    /// The backed side phrased as a bet: a team for a moneyline (e.g. "Portugal"), the handicap line for a spread (e.g. "Belgium (-2.5)"), or "{team} to advance" for a knockout advancement market (e.g. "Spain to advance").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pick_outcome_label")]
    public string? PickOutcomeLabel { get; init; }

    /// <summary>
    /// The Polymarket CLOB token id (ERC1155 asset id, decimal string) for the backed outcome; omitted when unavailable (e.g. unsynced markets).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("token_id")]
    public string? TokenId { get; init; }

    /// <summary>
    /// The backed side phrased as a bet (e.g. "Portugal to win").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("position")]
    public string? Position { get; init; }

    /// <summary>
    /// One-line summary of which side sharp money is backing. Required on every item in <c>picks</c>: a current-day published pick whose required holder proof is not safely readable is listed in <c>proof_pending_picks</c> instead of being served with a partial success shape or a synthetic zero, and the route returns 503 read_model_warming only when no published pick has readable proof.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("side_summary")]
    public string? SideSummary { get; init; }

    /// <summary>
    /// S/A wallet count on the backed side in the public V1 compatibility projection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sharp_wallet_count")]
    public int? SharpWalletCount { get; init; }

    /// <summary>
    /// Deprecated spelling of sharp_wallet_count with the same value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("smart_wallet_count")]
    public int? SmartWalletCount { get; init; }

    /// <summary>
    /// Best recorded S/A grade in the public V1 compatibility projection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("top_grade")]
    public string? TopGrade { get; init; }

    /// <summary>
    /// Recorded sharp-money magnitude in USD when available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sharp_usd")]
    public double? SharpUsd { get; init; }

    /// <summary>
    /// Deprecated spelling of sharp_usd with the same value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("smart_usd")]
    public double? SmartUsd { get; init; }

    /// <summary>
    /// Frozen pre-game probability (0..1) for the backed side, written once at publication. It is the Polymarket CLOB order book midpoint at release, not an executed fill: a buyer lifts the ask, so a subscriber's own entry is usually a little worse than this price.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("backed_price")]
    public double? BackedPrice { get; init; }

    /// <summary>
    /// Full-only disclosure when backed_price was recovered from provider history within 30 seconds before publication. Render beside the price. Absent for ordinary publication captures and teasers; this is a historical reference, not an executed fill.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entry_price_note")]
    public string? EntryPriceNote { get; init; }

    /// <summary>
    /// Pre-formatted backed_price as cents-on-the-dollar odds, to ONE decimal: "62.0c" / "99.9c". Never rounded to a whole cent -- a 99.9c favorite is not a 100c certainty. Convenience only; backed_price is the source value. Omitted when backed_price is.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("odds_display")]
    public string? OddsDisplay { get; init; }

    /// <summary>
    /// The flat stake the published record puts on every pick, in USD: 1000 since 2026-09-22 (it was 100 before). Present exactly when return_usd is, so a reader never has to know the stake from anywhere else.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stake_usd")]
    public double? StakeUsd { get; init; }

    /// <summary>
    /// Gross return of stake_usd at the frozen midpoint price (stake_usd / backed_price). A real fill pays the ask, so an executed stake usually returns a little less. Omitted with backed_price.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("return_usd")]
    public double? ReturnUsd { get; init; }

    /// <summary>
    /// The same return on a literal $100 (100 / backed_price), kept for compatibility: the field predates stake_usd and its name promises the $100 basis, so a client that scales it to its own stake stays right. Present exactly when return_usd is.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("return_per_100")]
    public double? ReturnPer100 { get; init; }

    /// <summary>
    /// Pre-formatted return_usd as USD with cents and thousands separators: "$1,612.90" / "$12,500.00". The GROSS return (the stake included), so it carries no sign. Convenience only; return_usd is the source value. Omitted when return_usd is.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payout_display")]
    public string? PayoutDisplay { get; init; }

    /// <summary>
    /// Pre-formatted PROFIT on the stake -- return_usd minus stake_usd, i.e. the payout net of what you put in -- as a signed USD string: "+$612.90". Distinct from payout_display, which is gross. Omitted when return_usd is.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profit_display")]
    public string? ProfitDisplay { get; init; }

    /// <summary>
    /// Backend-owned CLV capture disposition. "pending" means no capture decision exists yet; terminal provider or quality statuses remain distinguishable. The raw close price and timestamp are never serialized.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clv_status")]
    public string? ClvStatus { get; init; }

    /// <summary>
    /// Backend-owned CLV evidence basis. <c>frozen_displayed_entry</c> uses the persisted displayed entry. <c>historical_provider_entry</c> uses a known-CLOB point at or before publication. <c>historical_provider_price_match</c> requires the latest point in the prior hour to match. <c>historical_provider_nearby_price_match</c> requires a matching point within five minutes before publication. Source-null bases preserve unknown original provenance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clv_basis")]
    public string? ClvBasis { get; init; }

    /// <summary>
    /// Closing-line value toward the backed side, computed as (close / entry - 1) * 100. The basis-specific provider p entry must match the stored display; historical_provider_price_match also requires source provenance to remain null and its latest entry to be within the one-hour window at or before publication. Every basis requires a later quality-checked p close from the same series in the bounded post-entry, pre-kickoff window. Omitted when not measured.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clv_pct")]
    public double? ClvPct { get; init; }

    /// <summary>
    /// Backend-formatted signed CLV percentage, present exactly when clv_pct is present.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clv_display")]
    public string? ClvDisplay { get; init; }

    /// <summary>
    /// Backend-owned CLV formula text with the entry probability, close probability, and rounded result. Provider timestamps remain private.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clv_explanation")]
    public string? ClvExplanation { get; init; }

    /// <summary>
    /// Net return for the pick in stake units (return_usd / stake_usd - 1); one unit is one stake_usd stake, and the figure is the same under any stake size. Omitted when the outcome is not valued.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unit_score")]
    public double? UnitScore { get; init; }

    /// <summary>
    /// Backend-formatted signed unit score, present exactly when unit_score is present.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unit_score_display")]
    public string? UnitScoreDisplay { get; init; }

    /// <summary>
    /// Recorded sharp-money share as a 0..1 fraction when available. This is not a winning probability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sharp_pct")]
    public double? SharpPct { get; init; }

    /// <summary>
    /// Recorded market-implied probability as a 0..1 fraction when available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_pct")]
    public double? MarketPct { get; init; }

    /// <summary>
    /// Optional recorded specialist facts on a full response. These describe the trader, not the pick's win probability. Omitted when no recorded specialist is available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("qualifying_expert")]
    public QualifyingExpert? QualifyingExpert { get; init; }

    /// <summary>
    /// Public V1 S/A wallet count on the backed side, equal to sharp_wallet_count.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("traders")]
    public int? Traders { get; init; }

    /// <summary>
    /// Recorded aggregate backed-side position value in USD when available, not a live balance or entry cost. The display_holders roster can include additional wallets; use the returned aggregate rather than summing that roster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("backed_sharp_usd")]
    public double? BackedSharpUsd { get; init; }

    /// <summary>
    /// Bounded S/A holder display projection from the recorded snapshot. Historical rows retain their recorded display shape.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("holders")]
    public IReadOnlyList<PickHolder>? Holders { get; init; }

    /// <summary>
    /// Optional recorded holder roster in display order, with lead_backer first when present. Preserve the returned order. The roster can include wallets outside the recorded count and aggregate fields; do not derive holder_count, wallet counts or backed_sharp_usd from its length or a sum. Position values are gross holdings on the backed outcome and can coexist with holdings on the other outcome. Historical rows retain their recorded display shape.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("display_holders")]
    public IReadOnlyList<PickHolder>? DisplayHolders { get; init; }

    /// <summary>
    /// S/A holder count for the public V1 compatibility projection. display_holders can include additional grades.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("holder_count")]
    public int? HolderCount { get; init; }

    /// <summary>
    /// Display-ready explanation of the recorded pick. Render the returned text rather than reconstructing it from holder counts or grades.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thesis")]
    public string? Thesis { get; init; }

    /// <summary>
    /// Canonical web market URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_url")]
    public string? MarketUrl { get; init; }

    /// <summary>
    /// Where this pick's outbound Polymarket link lands: Polymarket's own redirect answer for <c>/event/&lt;event_slug&gt;</c>, carrying the referral tag. Omitted until that redirect has been resolved; link to the event page instead when it is absent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("polymarket_url")]
    public string? PolymarketUrl { get; init; }

    /// <summary>
    /// The canonical /event game-page slug (one neutral page per game); omitted when the game has no neutral event page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("event_slug")]
    public string? EventSlug { get; init; }

    /// <summary>
    /// Backend-resolved /event destination slug for the source market. Omitted outside full responses; null is an authoritative no-link decision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("event_link_slug")]
    public string? EventLinkSlug { get; init; }

    /// <summary>
    /// Provider-first sports context for the pick's market (team logos, league branding, live score). Full-state only; omitted when the pick is not a team-sports market.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sports_context")]
    public PickSportsContext? SportsContext { get; init; }

    /// <summary>
    /// Risk disclaimer shown with every pick.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disclaimer")]
    public string? Disclaimer { get; init; }

    /// <summary>
    /// Entitled published picks whose holder proof is unreadable, ordered by rank. Unauthorized ranks appear only in locked_picks and cannot trigger proof warming. Read retry_at for the next read.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("proof_pending_picks")]
    public IReadOnlyList<ProofPendingPickSlot>? ProofPendingPicks { get; init; }

    /// <summary>
    /// Optional full-response entry authorization. Missing or expired authorization cannot authorize an automated entry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entry_authorization")]
    public PotdEntryAuthorizationPickOfTheDay? EntryAuthorization { get; init; }

    /// <summary>
    /// Unauthorized unresolved published or scheduled ranks. Contains no game, provider identity, price, or identifying clock. Pro may upgrade to Max to open these ranks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locked_picks")]
    public IReadOnlyList<LockedPick>? LockedPicks { get; init; }

    /// <summary>
    /// Actionable status, including Upgrade to Max when only locked ranks are published.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// Stable pick row identity as decimal text. Never use a quality rank as identity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pick_id")]
    [RegularExpression("^[1-9][0-9]*$")]
    public string? PickId { get; init; }

    /// <summary>
    /// Compatibility release slot. No quality claim; historic scheduling order is retained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publication_order")]
    public int? PublicationOrder { get; init; }

    /// <summary>
    /// Viewer-independent free selection designation. New rows store it explicitly; historic null storage uses the original free slot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_free_selection")]
    public bool? IsFreeSelection { get; init; }

    /// <summary>
    /// Deprecated (#24157): always null. No replacement lineage was ever recorded in this field; the key stays so existing V1 clients keep parsing. Identify a pick by pick_id.
    /// </summary>
    [JsonPropertyName("supersedes_pick_id")]
    [RegularExpression("^[1-9][0-9]*$")]
    public required string? SupersedesPickId { get; init; }

    /// <summary>
    /// Optional full-only lead wallet publication facts. Omitted on legacy picks or when the recorded evidence is unavailable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lead_backer")]
    public PickLeadBackerPickOfTheDay? LeadBacker { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PickOfTheDay? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return State.ValueEquals(other.State)
            && PickDate.ValueEquals(other.PickDate)
            && PickRank.ValueEquals(other.PickRank)
            && Picks.ValueEquals(other.Picks)
            && PickCount.ValueEquals(other.PickCount)
            && ScheduledPicks.ValueEquals(other.ScheduledPicks)
            && Matchup.ValueEquals(other.Matchup)
            && Category.ValueEquals(other.Category)
            && DisplayCategory.ValueEquals(other.DisplayCategory)
            && Platform.ValueEquals(other.Platform)
            && ReleaseAt.ValueEquals(other.ReleaseAt)
            && IsLocked.ValueEquals(other.IsLocked)
            && GameStarted.ValueEquals(other.GameStarted)
            && GameEnded.ValueEquals(other.GameEnded)
            && Outcome.ValueEquals(other.Outcome)
            && OutcomeDisplay.ValueEquals(other.OutcomeDisplay)
            && PickOutcomeLabel.ValueEquals(other.PickOutcomeLabel)
            && TokenId.ValueEquals(other.TokenId)
            && Position.ValueEquals(other.Position)
            && SideSummary.ValueEquals(other.SideSummary)
            && SharpWalletCount.ValueEquals(other.SharpWalletCount)
            && SmartWalletCount.ValueEquals(other.SmartWalletCount)
            && TopGrade.ValueEquals(other.TopGrade)
            && SharpUsd.ValueEquals(other.SharpUsd)
            && SmartUsd.ValueEquals(other.SmartUsd)
            && BackedPrice.ValueEquals(other.BackedPrice)
            && EntryPriceNote.ValueEquals(other.EntryPriceNote)
            && OddsDisplay.ValueEquals(other.OddsDisplay)
            && StakeUsd.ValueEquals(other.StakeUsd)
            && ReturnUsd.ValueEquals(other.ReturnUsd)
            && ReturnPer100.ValueEquals(other.ReturnPer100)
            && PayoutDisplay.ValueEquals(other.PayoutDisplay)
            && ProfitDisplay.ValueEquals(other.ProfitDisplay)
            && ClvStatus.ValueEquals(other.ClvStatus)
            && ClvBasis.ValueEquals(other.ClvBasis)
            && ClvPct.ValueEquals(other.ClvPct)
            && ClvDisplay.ValueEquals(other.ClvDisplay)
            && ClvExplanation.ValueEquals(other.ClvExplanation)
            && UnitScore.ValueEquals(other.UnitScore)
            && UnitScoreDisplay.ValueEquals(other.UnitScoreDisplay)
            && SharpPct.ValueEquals(other.SharpPct)
            && MarketPct.ValueEquals(other.MarketPct)
            && QualifyingExpert.ValueEquals(other.QualifyingExpert)
            && Traders.ValueEquals(other.Traders)
            && BackedSharpUsd.ValueEquals(other.BackedSharpUsd)
            && Holders.ValueEquals(other.Holders)
            && DisplayHolders.ValueEquals(other.DisplayHolders)
            && HolderCount.ValueEquals(other.HolderCount)
            && Thesis.ValueEquals(other.Thesis)
            && MarketUrl.ValueEquals(other.MarketUrl)
            && PolymarketUrl.ValueEquals(other.PolymarketUrl)
            && EventSlug.ValueEquals(other.EventSlug)
            && EventLinkSlug.ValueEquals(other.EventLinkSlug)
            && SportsContext.ValueEquals(other.SportsContext)
            && Disclaimer.ValueEquals(other.Disclaimer)
            && ProofPendingPicks.ValueEquals(other.ProofPendingPicks)
            && EntryAuthorization.ValueEquals(other.EntryAuthorization)
            && LockedPicks.ValueEquals(other.LockedPicks)
            && Message.ValueEquals(other.Message)
            && PickId.ValueEquals(other.PickId)
            && PublicationOrder.ValueEquals(other.PublicationOrder)
            && IsFreeSelection.ValueEquals(other.IsFreeSelection)
            && SupersedesPickId.ValueEquals(other.SupersedesPickId)
            && LeadBacker.ValueEquals(other.LeadBacker)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(State);
        hash.AddValue(PickDate);
        hash.AddValue(PickRank);
        hash.AddValue(Picks);
        hash.AddValue(PickCount);
        hash.AddValue(ScheduledPicks);
        hash.AddValue(Matchup);
        hash.AddValue(Category);
        hash.AddValue(DisplayCategory);
        hash.AddValue(Platform);
        hash.AddValue(ReleaseAt);
        hash.AddValue(IsLocked);
        hash.AddValue(GameStarted);
        hash.AddValue(GameEnded);
        hash.AddValue(Outcome);
        hash.AddValue(OutcomeDisplay);
        hash.AddValue(PickOutcomeLabel);
        hash.AddValue(TokenId);
        hash.AddValue(Position);
        hash.AddValue(SideSummary);
        hash.AddValue(SharpWalletCount);
        hash.AddValue(SmartWalletCount);
        hash.AddValue(TopGrade);
        hash.AddValue(SharpUsd);
        hash.AddValue(SmartUsd);
        hash.AddValue(BackedPrice);
        hash.AddValue(EntryPriceNote);
        hash.AddValue(OddsDisplay);
        hash.AddValue(StakeUsd);
        hash.AddValue(ReturnUsd);
        hash.AddValue(ReturnPer100);
        hash.AddValue(PayoutDisplay);
        hash.AddValue(ProfitDisplay);
        hash.AddValue(ClvStatus);
        hash.AddValue(ClvBasis);
        hash.AddValue(ClvPct);
        hash.AddValue(ClvDisplay);
        hash.AddValue(ClvExplanation);
        hash.AddValue(UnitScore);
        hash.AddValue(UnitScoreDisplay);
        hash.AddValue(SharpPct);
        hash.AddValue(MarketPct);
        hash.AddValue(QualifyingExpert);
        hash.AddValue(Traders);
        hash.AddValue(BackedSharpUsd);
        hash.AddValue(Holders);
        hash.AddValue(DisplayHolders);
        hash.AddValue(HolderCount);
        hash.AddValue(Thesis);
        hash.AddValue(MarketUrl);
        hash.AddValue(PolymarketUrl);
        hash.AddValue(EventSlug);
        hash.AddValue(EventLinkSlug);
        hash.AddValue(SportsContext);
        hash.AddValue(Disclaimer);
        hash.AddValue(ProofPendingPicks);
        hash.AddValue(EntryAuthorization);
        hash.AddValue(LockedPicks);
        hash.AddValue(Message);
        hash.AddValue(PickId);
        hash.AddValue(PublicationOrder);
        hash.AddValue(IsFreeSelection);
        hash.AddValue(SupersedesPickId);
        hash.AddValue(LeadBacker);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
