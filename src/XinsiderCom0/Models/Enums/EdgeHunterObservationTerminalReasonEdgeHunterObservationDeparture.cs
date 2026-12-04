using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Why the market has no card: its terminal in this selection's funnel in the snapshot it left, and while that terminal reports a read that did not finish (holder_deadline_unavailable, provider_unavailable, holder_computation_unavailable, internal_unclassified), the terminal of each later snapshot until one answers; an answered reason stays, except as view=signals starts or stops listing the market. primary_slate_candidate: view=signals lists the market. While the entry stays, a later snapshot that read view=signals and no longer excludes the market replaces it with that snapshot's terminal, one that excludes the market replaces any other reason with it, and one with signals_as_of null leaves it as it is. capacity_limited: it lost its evaluation place without another outcome. missing_stored_market: the market was no longer in the stored market universe. Any other value means what it means in the funnel, for example split_holder_pile, no_current_graded_holder or resolved.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture>))]
public sealed class EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture : OpenStringEnum<EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture>
{
    private EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture(string value) : base(value)
    {
    }

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture OutsideHorizon = new(
        "outside_horizon");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture Resolved = new("resolved");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture ProviderClosed = new(
        "provider_closed");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture ProviderExcluded = new(
        "provider_excluded");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture InvalidMarket = new(
        "invalid_market");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture MissingToken = new(
        "missing_token");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture MissingStoredMarket = new(
        "missing_stored_market");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture NotProviderLive = new(
        "not_provider_live");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture BoardSourceUnavailable = new(
        "board_source_unavailable");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture BoardDeadlineUnavailable = new(
        "board_deadline_unavailable");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture PrimarySlateCandidate = new(
        "primary_slate_candidate");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture ZeroIndexedHolderResearch = new(
        "zero_indexed_holder_research");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture CapacityLimited = new(
        "capacity_limited");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture ProviderUnavailable = new(
        "provider_unavailable");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture HolderDeadlineUnavailable = new(
        "holder_deadline_unavailable");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture HolderComputationUnavailable = new(
        "holder_computation_unavailable");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture HolderScanIncomplete = new(
        "holder_scan_incomplete");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture NoCurrentGradedHolder = new(
        "no_current_graded_holder");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture SplitHolderPile = new(
        "split_holder_pile");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture PriceUnavailable = new(
        "price_unavailable");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture WiderHolderEmitted = new(
        "wider_holder_emitted");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture InPlayEmitted = new(
        "in_play_emitted");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture InPlayStaleObserved = new(
        "in_play_stale_observed");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture InPlayDirectionalUnavailable = new(
        "in_play_directional_unavailable");

    public static readonly EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture InternalUnclassified = new(
        "internal_unclassified");

    public TResult Match<TResult>(Func<TResult> onOutsideHorizon,
        Func<TResult> onResolved,
        Func<TResult> onProviderClosed,
        Func<TResult> onProviderExcluded,
        Func<TResult> onInvalidMarket,
        Func<TResult> onMissingToken,
        Func<TResult> onMissingStoredMarket,
        Func<TResult> onNotProviderLive,
        Func<TResult> onBoardSourceUnavailable,
        Func<TResult> onBoardDeadlineUnavailable,
        Func<TResult> onPrimarySlateCandidate,
        Func<TResult> onZeroIndexedHolderResearch,
        Func<TResult> onCapacityLimited,
        Func<TResult> onProviderUnavailable,
        Func<TResult> onHolderDeadlineUnavailable,
        Func<TResult> onHolderComputationUnavailable,
        Func<TResult> onHolderScanIncomplete,
        Func<TResult> onNoCurrentGradedHolder,
        Func<TResult> onSplitHolderPile,
        Func<TResult> onPriceUnavailable,
        Func<TResult> onWiderHolderEmitted,
        Func<TResult> onInPlayEmitted,
        Func<TResult> onInPlayStaleObserved,
        Func<TResult> onInPlayDirectionalUnavailable,
        Func<TResult> onInternalUnclassified,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OutsideHorizon => onOutsideHorizon(),
            _ when this == Resolved => onResolved(),
            _ when this == ProviderClosed => onProviderClosed(),
            _ when this == ProviderExcluded => onProviderExcluded(),
            _ when this == InvalidMarket => onInvalidMarket(),
            _ when this == MissingToken => onMissingToken(),
            _ when this == MissingStoredMarket => onMissingStoredMarket(),
            _ when this == NotProviderLive => onNotProviderLive(),
            _ when this == BoardSourceUnavailable => onBoardSourceUnavailable(),
            _ when this == BoardDeadlineUnavailable => onBoardDeadlineUnavailable(),
            _ when this == PrimarySlateCandidate => onPrimarySlateCandidate(),
            _ when this == ZeroIndexedHolderResearch => onZeroIndexedHolderResearch(),
            _ when this == CapacityLimited => onCapacityLimited(),
            _ when this == ProviderUnavailable => onProviderUnavailable(),
            _ when this == HolderDeadlineUnavailable => onHolderDeadlineUnavailable(),
            _ when this == HolderComputationUnavailable => onHolderComputationUnavailable(),
            _ when this == HolderScanIncomplete => onHolderScanIncomplete(),
            _ when this == NoCurrentGradedHolder => onNoCurrentGradedHolder(),
            _ when this == SplitHolderPile => onSplitHolderPile(),
            _ when this == PriceUnavailable => onPriceUnavailable(),
            _ when this == WiderHolderEmitted => onWiderHolderEmitted(),
            _ when this == InPlayEmitted => onInPlayEmitted(),
            _ when this == InPlayStaleObserved => onInPlayStaleObserved(),
            _ when this == InPlayDirectionalUnavailable => onInPlayDirectionalUnavailable(),
            _ when this == InternalUnclassified => onInternalUnclassified(),
            _ => otherwise(Value)
        };

    public void Match(Action onOutsideHorizon,
        Action onResolved,
        Action onProviderClosed,
        Action onProviderExcluded,
        Action onInvalidMarket,
        Action onMissingToken,
        Action onMissingStoredMarket,
        Action onNotProviderLive,
        Action onBoardSourceUnavailable,
        Action onBoardDeadlineUnavailable,
        Action onPrimarySlateCandidate,
        Action onZeroIndexedHolderResearch,
        Action onCapacityLimited,
        Action onProviderUnavailable,
        Action onHolderDeadlineUnavailable,
        Action onHolderComputationUnavailable,
        Action onHolderScanIncomplete,
        Action onNoCurrentGradedHolder,
        Action onSplitHolderPile,
        Action onPriceUnavailable,
        Action onWiderHolderEmitted,
        Action onInPlayEmitted,
        Action onInPlayStaleObserved,
        Action onInPlayDirectionalUnavailable,
        Action onInternalUnclassified,
        Action<string> otherwise)
    {
        if (this == OutsideHorizon) onOutsideHorizon();
        else if (this == Resolved) onResolved();
        else if (this == ProviderClosed) onProviderClosed();
        else if (this == ProviderExcluded) onProviderExcluded();
        else if (this == InvalidMarket) onInvalidMarket();
        else if (this == MissingToken) onMissingToken();
        else if (this == MissingStoredMarket) onMissingStoredMarket();
        else if (this == NotProviderLive) onNotProviderLive();
        else if (this == BoardSourceUnavailable) onBoardSourceUnavailable();
        else if (this == BoardDeadlineUnavailable) onBoardDeadlineUnavailable();
        else if (this == PrimarySlateCandidate) onPrimarySlateCandidate();
        else if (this == ZeroIndexedHolderResearch) onZeroIndexedHolderResearch();
        else if (this == CapacityLimited) onCapacityLimited();
        else if (this == ProviderUnavailable) onProviderUnavailable();
        else if (this == HolderDeadlineUnavailable) onHolderDeadlineUnavailable();
        else if (this == HolderComputationUnavailable) onHolderComputationUnavailable();
        else if (this == HolderScanIncomplete) onHolderScanIncomplete();
        else if (this == NoCurrentGradedHolder) onNoCurrentGradedHolder();
        else if (this == SplitHolderPile) onSplitHolderPile();
        else if (this == PriceUnavailable) onPriceUnavailable();
        else if (this == WiderHolderEmitted) onWiderHolderEmitted();
        else if (this == InPlayEmitted) onInPlayEmitted();
        else if (this == InPlayStaleObserved) onInPlayStaleObserved();
        else if (this == InPlayDirectionalUnavailable) onInPlayDirectionalUnavailable();
        else if (this == InternalUnclassified) onInternalUnclassified();
        else otherwise(Value);
    }
}
