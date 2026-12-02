using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Recorded producer cause. holder_scan_incomplete is retired and no longer emitted: the one-page holder read is an intentional bound, disclosed by each row's holder_scan_complete and by coverage.incomplete_holder_markets, and it does not degrade a generation. directional_unavailable can accompany an emitted wider_holder row; live_source_stale means provider live evidence exceeded its freshness bound. Other values identify reconciliation, applicable board-source or terminal failure evidence.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Reason0XinsiderComMarketsApi>))]
public sealed record Reason0XinsiderComMarketsApi : OpenStringEnum<Reason0XinsiderComMarketsApi>
{
    private Reason0XinsiderComMarketsApi(string value) : base(value)
    {
    }

    public static readonly Reason0XinsiderComMarketsApi HolderScanIncomplete = new("holder_scan_incomplete");

    public static readonly Reason0XinsiderComMarketsApi LiveSourceStale = new("live_source_stale");

    public static readonly Reason0XinsiderComMarketsApi DirectionalUnavailable = new("directional_unavailable");

    public static readonly Reason0XinsiderComMarketsApi FunnelUnreconciled = new("funnel_unreconciled");

    public static readonly Reason0XinsiderComMarketsApi BoardLiveUnavailable = new("board_live_unavailable");

    public static readonly Reason0XinsiderComMarketsApi BoardUpcomingUnavailable = new("board_upcoming_unavailable");

    public static readonly Reason0XinsiderComMarketsApi ProviderUnavailable = new("provider_unavailable");

    public static readonly Reason0XinsiderComMarketsApi HolderDeadlineUnavailable = new("holder_deadline_unavailable");

    public static readonly Reason0XinsiderComMarketsApi HolderComputationUnavailable = new(
        "holder_computation_unavailable");

    public static readonly Reason0XinsiderComMarketsApi MissingStoredMarket = new("missing_stored_market");

    public static readonly Reason0XinsiderComMarketsApi PriceUnavailable = new("price_unavailable");

    public static readonly Reason0XinsiderComMarketsApi InPlayStaleObserved = new("in_play_stale_observed");

    public static readonly Reason0XinsiderComMarketsApi InPlayDirectionalUnavailable = new(
        "in_play_directional_unavailable");

    public static readonly Reason0XinsiderComMarketsApi InternalUnclassified = new("internal_unclassified");

    public static readonly Reason0XinsiderComMarketsApi BoardSourceUnavailable = new("board_source_unavailable");

    public static readonly Reason0XinsiderComMarketsApi BoardDeadlineUnavailable = new("board_deadline_unavailable");

    public TResult Match<TResult>(Func<TResult> onHolderScanIncomplete,
        Func<TResult> onLiveSourceStale,
        Func<TResult> onDirectionalUnavailable,
        Func<TResult> onFunnelUnreconciled,
        Func<TResult> onBoardLiveUnavailable,
        Func<TResult> onBoardUpcomingUnavailable,
        Func<TResult> onProviderUnavailable,
        Func<TResult> onHolderDeadlineUnavailable,
        Func<TResult> onHolderComputationUnavailable,
        Func<TResult> onMissingStoredMarket,
        Func<TResult> onPriceUnavailable,
        Func<TResult> onInPlayStaleObserved,
        Func<TResult> onInPlayDirectionalUnavailable,
        Func<TResult> onInternalUnclassified,
        Func<TResult> onBoardSourceUnavailable,
        Func<TResult> onBoardDeadlineUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HolderScanIncomplete => onHolderScanIncomplete(),
            _ when this == LiveSourceStale => onLiveSourceStale(),
            _ when this == DirectionalUnavailable => onDirectionalUnavailable(),
            _ when this == FunnelUnreconciled => onFunnelUnreconciled(),
            _ when this == BoardLiveUnavailable => onBoardLiveUnavailable(),
            _ when this == BoardUpcomingUnavailable => onBoardUpcomingUnavailable(),
            _ when this == ProviderUnavailable => onProviderUnavailable(),
            _ when this == HolderDeadlineUnavailable => onHolderDeadlineUnavailable(),
            _ when this == HolderComputationUnavailable => onHolderComputationUnavailable(),
            _ when this == MissingStoredMarket => onMissingStoredMarket(),
            _ when this == PriceUnavailable => onPriceUnavailable(),
            _ when this == InPlayStaleObserved => onInPlayStaleObserved(),
            _ when this == InPlayDirectionalUnavailable => onInPlayDirectionalUnavailable(),
            _ when this == InternalUnclassified => onInternalUnclassified(),
            _ when this == BoardSourceUnavailable => onBoardSourceUnavailable(),
            _ when this == BoardDeadlineUnavailable => onBoardDeadlineUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onHolderScanIncomplete,
        Action onLiveSourceStale,
        Action onDirectionalUnavailable,
        Action onFunnelUnreconciled,
        Action onBoardLiveUnavailable,
        Action onBoardUpcomingUnavailable,
        Action onProviderUnavailable,
        Action onHolderDeadlineUnavailable,
        Action onHolderComputationUnavailable,
        Action onMissingStoredMarket,
        Action onPriceUnavailable,
        Action onInPlayStaleObserved,
        Action onInPlayDirectionalUnavailable,
        Action onInternalUnclassified,
        Action onBoardSourceUnavailable,
        Action onBoardDeadlineUnavailable,
        Action<string> otherwise)
    {
        if (this == HolderScanIncomplete) onHolderScanIncomplete();
        else if (this == LiveSourceStale) onLiveSourceStale();
        else if (this == DirectionalUnavailable) onDirectionalUnavailable();
        else if (this == FunnelUnreconciled) onFunnelUnreconciled();
        else if (this == BoardLiveUnavailable) onBoardLiveUnavailable();
        else if (this == BoardUpcomingUnavailable) onBoardUpcomingUnavailable();
        else if (this == ProviderUnavailable) onProviderUnavailable();
        else if (this == HolderDeadlineUnavailable) onHolderDeadlineUnavailable();
        else if (this == HolderComputationUnavailable) onHolderComputationUnavailable();
        else if (this == MissingStoredMarket) onMissingStoredMarket();
        else if (this == PriceUnavailable) onPriceUnavailable();
        else if (this == InPlayStaleObserved) onInPlayStaleObserved();
        else if (this == InPlayDirectionalUnavailable) onInPlayDirectionalUnavailable();
        else if (this == InternalUnclassified) onInternalUnclassified();
        else if (this == BoardSourceUnavailable) onBoardSourceUnavailable();
        else if (this == BoardDeadlineUnavailable) onBoardDeadlineUnavailable();
        else otherwise(Value);
    }
}
