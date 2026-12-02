using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<WebhookEventType>))]
public sealed record WebhookEventType : OpenStringEnum<WebhookEventType>
{
    private WebhookEventType(string value) : base(value)
    {
    }

    public static readonly WebhookEventType LargeTradeInsertedV2 = new("large_trade_inserted_v2");

    public static readonly WebhookEventType LargeTradesInserted = new("large_trades_inserted");

    public static readonly WebhookEventType WhaleTradesInserted = new("whale_trades_inserted");

    public static readonly WebhookEventType LiveSportsUpdated = new("live_sports_updated");

    public static readonly WebhookEventType TraderSynced = new("trader_synced");

    public static readonly WebhookEventType WhaleTraderSynced = new("whale_trader_synced");

    public static readonly WebhookEventType LargePositionsUpdated = new("large_positions_updated");

    public static readonly WebhookEventType WalletGradeChanged = new("wallet_grade_changed");

    public static readonly WebhookEventType SuspiciousTradeFlagged = new("suspicious_trade_flagged");

    public static readonly WebhookEventType InsiderRadarFlagRaised = new("insider_radar_flag_raised");

    public static readonly WebhookEventType SharpMoneyFlowDetected = new("sharp_money_flow_detected");

    public static readonly WebhookEventType SmartMoneyFlowDetected = new("smart_money_flow_detected");

    public static readonly WebhookEventType ExportJobReady = new("export_job_ready");

    public static readonly WebhookEventType ExportJobFailed = new("export_job_failed");

    public static readonly WebhookEventType ExportJobExpired = new("export_job_expired");

    public static readonly WebhookEventType ExportJobCancelled = new("export_job_cancelled");

    public TResult Match<TResult>(Func<TResult> onLargeTradeInsertedV2,
        Func<TResult> onLargeTradesInserted,
        Func<TResult> onWhaleTradesInserted,
        Func<TResult> onLiveSportsUpdated,
        Func<TResult> onTraderSynced,
        Func<TResult> onWhaleTraderSynced,
        Func<TResult> onLargePositionsUpdated,
        Func<TResult> onWalletGradeChanged,
        Func<TResult> onSuspiciousTradeFlagged,
        Func<TResult> onInsiderRadarFlagRaised,
        Func<TResult> onSharpMoneyFlowDetected,
        Func<TResult> onSmartMoneyFlowDetected,
        Func<TResult> onExportJobReady,
        Func<TResult> onExportJobFailed,
        Func<TResult> onExportJobExpired,
        Func<TResult> onExportJobCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LargeTradeInsertedV2 => onLargeTradeInsertedV2(),
            _ when this == LargeTradesInserted => onLargeTradesInserted(),
            _ when this == WhaleTradesInserted => onWhaleTradesInserted(),
            _ when this == LiveSportsUpdated => onLiveSportsUpdated(),
            _ when this == TraderSynced => onTraderSynced(),
            _ when this == WhaleTraderSynced => onWhaleTraderSynced(),
            _ when this == LargePositionsUpdated => onLargePositionsUpdated(),
            _ when this == WalletGradeChanged => onWalletGradeChanged(),
            _ when this == SuspiciousTradeFlagged => onSuspiciousTradeFlagged(),
            _ when this == InsiderRadarFlagRaised => onInsiderRadarFlagRaised(),
            _ when this == SharpMoneyFlowDetected => onSharpMoneyFlowDetected(),
            _ when this == SmartMoneyFlowDetected => onSmartMoneyFlowDetected(),
            _ when this == ExportJobReady => onExportJobReady(),
            _ when this == ExportJobFailed => onExportJobFailed(),
            _ when this == ExportJobExpired => onExportJobExpired(),
            _ when this == ExportJobCancelled => onExportJobCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onLargeTradeInsertedV2,
        Action onLargeTradesInserted,
        Action onWhaleTradesInserted,
        Action onLiveSportsUpdated,
        Action onTraderSynced,
        Action onWhaleTraderSynced,
        Action onLargePositionsUpdated,
        Action onWalletGradeChanged,
        Action onSuspiciousTradeFlagged,
        Action onInsiderRadarFlagRaised,
        Action onSharpMoneyFlowDetected,
        Action onSmartMoneyFlowDetected,
        Action onExportJobReady,
        Action onExportJobFailed,
        Action onExportJobExpired,
        Action onExportJobCancelled,
        Action<string> otherwise)
    {
        if (this == LargeTradeInsertedV2) onLargeTradeInsertedV2();
        else if (this == LargeTradesInserted) onLargeTradesInserted();
        else if (this == WhaleTradesInserted) onWhaleTradesInserted();
        else if (this == LiveSportsUpdated) onLiveSportsUpdated();
        else if (this == TraderSynced) onTraderSynced();
        else if (this == WhaleTraderSynced) onWhaleTraderSynced();
        else if (this == LargePositionsUpdated) onLargePositionsUpdated();
        else if (this == WalletGradeChanged) onWalletGradeChanged();
        else if (this == SuspiciousTradeFlagged) onSuspiciousTradeFlagged();
        else if (this == InsiderRadarFlagRaised) onInsiderRadarFlagRaised();
        else if (this == SharpMoneyFlowDetected) onSharpMoneyFlowDetected();
        else if (this == SmartMoneyFlowDetected) onSmartMoneyFlowDetected();
        else if (this == ExportJobReady) onExportJobReady();
        else if (this == ExportJobFailed) onExportJobFailed();
        else if (this == ExportJobExpired) onExportJobExpired();
        else if (this == ExportJobCancelled) onExportJobCancelled();
        else otherwise(Value);
    }
}
