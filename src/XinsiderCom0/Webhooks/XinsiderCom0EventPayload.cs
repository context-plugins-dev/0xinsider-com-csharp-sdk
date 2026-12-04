using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models;

namespace XinsiderCom0.Webhooks;

[JsonConverter(typeof(XinsiderCom0EventPayloadConverter))]
public record XinsiderCom0EventPayload
{
    private readonly Optional<LargeTradeInsertedV2Request> _largeTradeInsertedV2RequestValue;

    private readonly Optional<LargeTradesInsertedRequest> _largeTradesInsertedRequestValue;

    private readonly Optional<WhaleTradesInsertedRequest> _whaleTradesInsertedRequestValue;

    private readonly Optional<LiveSportsUpdatedRequest> _liveSportsUpdatedRequestValue;

    private readonly Optional<TraderSyncedRequest> _traderSyncedRequestValue;

    private readonly Optional<WhaleTraderSyncedRequest> _whaleTraderSyncedRequestValue;

    private readonly Optional<LargePositionsUpdatedRequest> _largePositionsUpdatedRequestValue;

    private readonly Optional<WalletGradeChangedRequest> _walletGradeChangedRequestValue;

    private readonly Optional<SuspiciousTradeFlaggedRequest> _suspiciousTradeFlaggedRequestValue;

    private readonly Optional<InsiderRadarFlagRaisedRequest> _insiderRadarFlagRaisedRequestValue;

    private readonly Optional<SharpMoneyFlowDetectedRequest> _sharpMoneyFlowDetectedRequestValue;

    private readonly Optional<SmartMoneyFlowDetectedRequest> _smartMoneyFlowDetectedRequestValue;

    private readonly Optional<ExportJobReadyRequest> _exportJobReadyRequestValue;

    private readonly Optional<ExportJobFailedRequest> _exportJobFailedRequestValue;

    private readonly Optional<ExportJobExpiredRequest> _exportJobExpiredRequestValue;

    private readonly Optional<ExportJobCancelledRequest> _exportJobCancelledRequestValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private XinsiderCom0EventPayload(Optional<LargeTradeInsertedV2Request> largeTradeInsertedV2RequestValue,
        Optional<LargeTradesInsertedRequest> largeTradesInsertedRequestValue,
        Optional<WhaleTradesInsertedRequest> whaleTradesInsertedRequestValue,
        Optional<LiveSportsUpdatedRequest> liveSportsUpdatedRequestValue,
        Optional<TraderSyncedRequest> traderSyncedRequestValue,
        Optional<WhaleTraderSyncedRequest> whaleTraderSyncedRequestValue,
        Optional<LargePositionsUpdatedRequest> largePositionsUpdatedRequestValue,
        Optional<WalletGradeChangedRequest> walletGradeChangedRequestValue,
        Optional<SuspiciousTradeFlaggedRequest> suspiciousTradeFlaggedRequestValue,
        Optional<InsiderRadarFlagRaisedRequest> insiderRadarFlagRaisedRequestValue,
        Optional<SharpMoneyFlowDetectedRequest> sharpMoneyFlowDetectedRequestValue,
        Optional<SmartMoneyFlowDetectedRequest> smartMoneyFlowDetectedRequestValue,
        Optional<ExportJobReadyRequest> exportJobReadyRequestValue,
        Optional<ExportJobFailedRequest> exportJobFailedRequestValue,
        Optional<ExportJobExpiredRequest> exportJobExpiredRequestValue,
        Optional<ExportJobCancelledRequest> exportJobCancelledRequestValue,
        Optional<UnknownArm> unknownValue)
    {
        _largeTradeInsertedV2RequestValue = largeTradeInsertedV2RequestValue;
        _largeTradesInsertedRequestValue = largeTradesInsertedRequestValue;
        _whaleTradesInsertedRequestValue = whaleTradesInsertedRequestValue;
        _liveSportsUpdatedRequestValue = liveSportsUpdatedRequestValue;
        _traderSyncedRequestValue = traderSyncedRequestValue;
        _whaleTraderSyncedRequestValue = whaleTraderSyncedRequestValue;
        _largePositionsUpdatedRequestValue = largePositionsUpdatedRequestValue;
        _walletGradeChangedRequestValue = walletGradeChangedRequestValue;
        _suspiciousTradeFlaggedRequestValue = suspiciousTradeFlaggedRequestValue;
        _insiderRadarFlagRaisedRequestValue = insiderRadarFlagRaisedRequestValue;
        _sharpMoneyFlowDetectedRequestValue = sharpMoneyFlowDetectedRequestValue;
        _smartMoneyFlowDetectedRequestValue = smartMoneyFlowDetectedRequestValue;
        _exportJobReadyRequestValue = exportJobReadyRequestValue;
        _exportJobFailedRequestValue = exportJobFailedRequestValue;
        _exportJobExpiredRequestValue = exportJobExpiredRequestValue;
        _exportJobCancelledRequestValue = exportJobCancelledRequestValue;
        _unknownValue = unknownValue;
    }

    public static XinsiderCom0EventPayload LargeTradeInsertedV2Request(LargeTradeInsertedV2Request value) =>
        new(
            Optional<LargeTradeInsertedV2Request>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static XinsiderCom0EventPayload LargeTradesInsertedRequest(LargeTradesInsertedRequest value) =>
        new(
            default,
            Optional<LargeTradesInsertedRequest>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static XinsiderCom0EventPayload WhaleTradesInsertedRequest(WhaleTradesInsertedRequest value) =>
        new(
            default,
            default,
            Optional<WhaleTradesInsertedRequest>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static XinsiderCom0EventPayload LiveSportsUpdatedRequest(LiveSportsUpdatedRequest value) =>
        new(
            default,
            default,
            default,
            Optional<LiveSportsUpdatedRequest>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static XinsiderCom0EventPayload TraderSyncedRequest(TraderSyncedRequest value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<TraderSyncedRequest>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static XinsiderCom0EventPayload WhaleTraderSyncedRequest(WhaleTraderSyncedRequest value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<WhaleTraderSyncedRequest>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static XinsiderCom0EventPayload LargePositionsUpdatedRequest(LargePositionsUpdatedRequest value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<LargePositionsUpdatedRequest>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static XinsiderCom0EventPayload WalletGradeChangedRequest(WalletGradeChangedRequest value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WalletGradeChangedRequest>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static XinsiderCom0EventPayload SuspiciousTradeFlaggedRequest(SuspiciousTradeFlaggedRequest value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<SuspiciousTradeFlaggedRequest>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static XinsiderCom0EventPayload InsiderRadarFlagRaisedRequest(InsiderRadarFlagRaisedRequest value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<InsiderRadarFlagRaisedRequest>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static XinsiderCom0EventPayload SharpMoneyFlowDetectedRequest(SharpMoneyFlowDetectedRequest value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<SharpMoneyFlowDetectedRequest>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    public static XinsiderCom0EventPayload SmartMoneyFlowDetectedRequest(SmartMoneyFlowDetectedRequest value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<SmartMoneyFlowDetectedRequest>.Some(value),
            default,
            default,
            default,
            default,
            default);

    public static XinsiderCom0EventPayload ExportJobReadyRequest(ExportJobReadyRequest value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<ExportJobReadyRequest>.Some(value),
            default,
            default,
            default,
            default);

    public static XinsiderCom0EventPayload ExportJobFailedRequest(ExportJobFailedRequest value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<ExportJobFailedRequest>.Some(value),
            default,
            default,
            default);

    public static XinsiderCom0EventPayload ExportJobExpiredRequest(ExportJobExpiredRequest value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<ExportJobExpiredRequest>.Some(value),
            default,
            default);

    public static XinsiderCom0EventPayload ExportJobCancelledRequest(ExportJobCancelledRequest value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<ExportJobCancelledRequest>.Some(value),
            default);

    internal static XinsiderCom0EventPayload Unknown(JsonElement value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetLargeTradeInsertedV2Request([NotNullWhen(true)] out LargeTradeInsertedV2Request? value) =>
        _largeTradeInsertedV2RequestValue.TryGetValue(out value);

    public bool TryGetLargeTradesInsertedRequest([NotNullWhen(true)] out LargeTradesInsertedRequest? value) =>
        _largeTradesInsertedRequestValue.TryGetValue(out value);

    public bool TryGetWhaleTradesInsertedRequest([NotNullWhen(true)] out WhaleTradesInsertedRequest? value) =>
        _whaleTradesInsertedRequestValue.TryGetValue(out value);

    public bool TryGetLiveSportsUpdatedRequest([NotNullWhen(true)] out LiveSportsUpdatedRequest? value) =>
        _liveSportsUpdatedRequestValue.TryGetValue(out value);

    public bool TryGetTraderSyncedRequest([NotNullWhen(true)] out TraderSyncedRequest? value) =>
        _traderSyncedRequestValue.TryGetValue(out value);

    public bool TryGetWhaleTraderSyncedRequest([NotNullWhen(true)] out WhaleTraderSyncedRequest? value) =>
        _whaleTraderSyncedRequestValue.TryGetValue(out value);

    public bool TryGetLargePositionsUpdatedRequest([NotNullWhen(true)] out LargePositionsUpdatedRequest? value) =>
        _largePositionsUpdatedRequestValue.TryGetValue(out value);

    public bool TryGetWalletGradeChangedRequest([NotNullWhen(true)] out WalletGradeChangedRequest? value) =>
        _walletGradeChangedRequestValue.TryGetValue(out value);

    public bool TryGetSuspiciousTradeFlaggedRequest([NotNullWhen(true)] out SuspiciousTradeFlaggedRequest? value) =>
        _suspiciousTradeFlaggedRequestValue.TryGetValue(out value);

    public bool TryGetInsiderRadarFlagRaisedRequest([NotNullWhen(true)] out InsiderRadarFlagRaisedRequest? value) =>
        _insiderRadarFlagRaisedRequestValue.TryGetValue(out value);

    public bool TryGetSharpMoneyFlowDetectedRequest([NotNullWhen(true)] out SharpMoneyFlowDetectedRequest? value) =>
        _sharpMoneyFlowDetectedRequestValue.TryGetValue(out value);

    public bool TryGetSmartMoneyFlowDetectedRequest([NotNullWhen(true)] out SmartMoneyFlowDetectedRequest? value) =>
        _smartMoneyFlowDetectedRequestValue.TryGetValue(out value);

    public bool TryGetExportJobReadyRequest([NotNullWhen(true)] out ExportJobReadyRequest? value) =>
        _exportJobReadyRequestValue.TryGetValue(out value);

    public bool TryGetExportJobFailedRequest([NotNullWhen(true)] out ExportJobFailedRequest? value) =>
        _exportJobFailedRequestValue.TryGetValue(out value);

    public bool TryGetExportJobExpiredRequest([NotNullWhen(true)] out ExportJobExpiredRequest? value) =>
        _exportJobExpiredRequestValue.TryGetValue(out value);

    public bool TryGetExportJobCancelledRequest([NotNullWhen(true)] out ExportJobCancelledRequest? value) =>
        _exportJobCancelledRequestValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator XinsiderCom0EventPayload(LargeTradeInsertedV2Request value) =>
        LargeTradeInsertedV2Request(value);

    public static implicit operator XinsiderCom0EventPayload(LargeTradesInsertedRequest value) =>
        LargeTradesInsertedRequest(value);

    public static implicit operator XinsiderCom0EventPayload(WhaleTradesInsertedRequest value) =>
        WhaleTradesInsertedRequest(value);

    public static implicit operator XinsiderCom0EventPayload(LiveSportsUpdatedRequest value) =>
        LiveSportsUpdatedRequest(value);

    public static implicit operator XinsiderCom0EventPayload(TraderSyncedRequest value) => TraderSyncedRequest(value);

    public static implicit operator XinsiderCom0EventPayload(WhaleTraderSyncedRequest value) =>
        WhaleTraderSyncedRequest(value);

    public static implicit operator XinsiderCom0EventPayload(LargePositionsUpdatedRequest value) =>
        LargePositionsUpdatedRequest(value);

    public static implicit operator XinsiderCom0EventPayload(WalletGradeChangedRequest value) =>
        WalletGradeChangedRequest(value);

    public static implicit operator XinsiderCom0EventPayload(SuspiciousTradeFlaggedRequest value) =>
        SuspiciousTradeFlaggedRequest(value);

    public static implicit operator XinsiderCom0EventPayload(InsiderRadarFlagRaisedRequest value) =>
        InsiderRadarFlagRaisedRequest(value);

    public static implicit operator XinsiderCom0EventPayload(SharpMoneyFlowDetectedRequest value) =>
        SharpMoneyFlowDetectedRequest(value);

    public static implicit operator XinsiderCom0EventPayload(SmartMoneyFlowDetectedRequest value) =>
        SmartMoneyFlowDetectedRequest(value);

    public static implicit operator XinsiderCom0EventPayload(ExportJobReadyRequest value) =>
        ExportJobReadyRequest(value);

    public static implicit operator XinsiderCom0EventPayload(ExportJobFailedRequest value) =>
        ExportJobFailedRequest(value);

    public static implicit operator XinsiderCom0EventPayload(ExportJobExpiredRequest value) =>
        ExportJobExpiredRequest(value);

    public static implicit operator XinsiderCom0EventPayload(ExportJobCancelledRequest value) =>
        ExportJobCancelledRequest(value);

    public TResult Match<TResult>(Func<LargeTradeInsertedV2Request, TResult> onLargeTradeInsertedV2Request,
        Func<LargeTradesInsertedRequest, TResult> onLargeTradesInsertedRequest,
        Func<WhaleTradesInsertedRequest, TResult> onWhaleTradesInsertedRequest,
        Func<LiveSportsUpdatedRequest, TResult> onLiveSportsUpdatedRequest,
        Func<TraderSyncedRequest, TResult> onTraderSyncedRequest,
        Func<WhaleTraderSyncedRequest, TResult> onWhaleTraderSyncedRequest,
        Func<LargePositionsUpdatedRequest, TResult> onLargePositionsUpdatedRequest,
        Func<WalletGradeChangedRequest, TResult> onWalletGradeChangedRequest,
        Func<SuspiciousTradeFlaggedRequest, TResult> onSuspiciousTradeFlaggedRequest,
        Func<InsiderRadarFlagRaisedRequest, TResult> onInsiderRadarFlagRaisedRequest,
        Func<SharpMoneyFlowDetectedRequest, TResult> onSharpMoneyFlowDetectedRequest,
        Func<SmartMoneyFlowDetectedRequest, TResult> onSmartMoneyFlowDetectedRequest,
        Func<ExportJobReadyRequest, TResult> onExportJobReadyRequest,
        Func<ExportJobFailedRequest, TResult> onExportJobFailedRequest,
        Func<ExportJobExpiredRequest, TResult> onExportJobExpiredRequest,
        Func<ExportJobCancelledRequest, TResult> onExportJobCancelledRequest,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetLargeTradeInsertedV2Request(
                out var largeTradeInsertedV2RequestValue) => onLargeTradeInsertedV2Request(
                largeTradeInsertedV2RequestValue),
            _ when TryGetLargeTradesInsertedRequest(
                out var largeTradesInsertedRequestValue) => onLargeTradesInsertedRequest(
                largeTradesInsertedRequestValue),
            _ when TryGetWhaleTradesInsertedRequest(
                out var whaleTradesInsertedRequestValue) => onWhaleTradesInsertedRequest(
                whaleTradesInsertedRequestValue),
            _ when TryGetLiveSportsUpdatedRequest(out var liveSportsUpdatedRequestValue) => onLiveSportsUpdatedRequest(
                liveSportsUpdatedRequestValue),
            _ when TryGetTraderSyncedRequest(out var traderSyncedRequestValue) => onTraderSyncedRequest(
                traderSyncedRequestValue),
            _ when TryGetWhaleTraderSyncedRequest(out var whaleTraderSyncedRequestValue) => onWhaleTraderSyncedRequest(
                whaleTraderSyncedRequestValue),
            _ when TryGetLargePositionsUpdatedRequest(
                out var largePositionsUpdatedRequestValue) => onLargePositionsUpdatedRequest(
                largePositionsUpdatedRequestValue),
            _ when TryGetWalletGradeChangedRequest(
                out var walletGradeChangedRequestValue) => onWalletGradeChangedRequest(walletGradeChangedRequestValue),
            _ when TryGetSuspiciousTradeFlaggedRequest(
                out var suspiciousTradeFlaggedRequestValue) => onSuspiciousTradeFlaggedRequest(
                suspiciousTradeFlaggedRequestValue),
            _ when TryGetInsiderRadarFlagRaisedRequest(
                out var insiderRadarFlagRaisedRequestValue) => onInsiderRadarFlagRaisedRequest(
                insiderRadarFlagRaisedRequestValue),
            _ when TryGetSharpMoneyFlowDetectedRequest(
                out var sharpMoneyFlowDetectedRequestValue) => onSharpMoneyFlowDetectedRequest(
                sharpMoneyFlowDetectedRequestValue),
            _ when TryGetSmartMoneyFlowDetectedRequest(
                out var smartMoneyFlowDetectedRequestValue) => onSmartMoneyFlowDetectedRequest(
                smartMoneyFlowDetectedRequestValue),
            _ when TryGetExportJobReadyRequest(out var exportJobReadyRequestValue) => onExportJobReadyRequest(
                exportJobReadyRequestValue),
            _ when TryGetExportJobFailedRequest(out var exportJobFailedRequestValue) => onExportJobFailedRequest(
                exportJobFailedRequestValue),
            _ when TryGetExportJobExpiredRequest(out var exportJobExpiredRequestValue) => onExportJobExpiredRequest(
                exportJobExpiredRequestValue),
            _ when TryGetExportJobCancelledRequest(
                out var exportJobCancelledRequestValue) => onExportJobCancelledRequest(exportJobCancelledRequestValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(XinsiderCom0EventPayload)} holds no value.")
        };

    public void Match(Action<LargeTradeInsertedV2Request> onLargeTradeInsertedV2Request,
        Action<LargeTradesInsertedRequest> onLargeTradesInsertedRequest,
        Action<WhaleTradesInsertedRequest> onWhaleTradesInsertedRequest,
        Action<LiveSportsUpdatedRequest> onLiveSportsUpdatedRequest,
        Action<TraderSyncedRequest> onTraderSyncedRequest,
        Action<WhaleTraderSyncedRequest> onWhaleTraderSyncedRequest,
        Action<LargePositionsUpdatedRequest> onLargePositionsUpdatedRequest,
        Action<WalletGradeChangedRequest> onWalletGradeChangedRequest,
        Action<SuspiciousTradeFlaggedRequest> onSuspiciousTradeFlaggedRequest,
        Action<InsiderRadarFlagRaisedRequest> onInsiderRadarFlagRaisedRequest,
        Action<SharpMoneyFlowDetectedRequest> onSharpMoneyFlowDetectedRequest,
        Action<SmartMoneyFlowDetectedRequest> onSmartMoneyFlowDetectedRequest,
        Action<ExportJobReadyRequest> onExportJobReadyRequest,
        Action<ExportJobFailedRequest> onExportJobFailedRequest,
        Action<ExportJobExpiredRequest> onExportJobExpiredRequest,
        Action<ExportJobCancelledRequest> onExportJobCancelledRequest,
        Action<JsonElement> otherwise)
    {
        if (TryGetLargeTradeInsertedV2Request(out var largeTradeInsertedV2RequestValue)) onLargeTradeInsertedV2Request(
            largeTradeInsertedV2RequestValue);
        else if (TryGetLargeTradesInsertedRequest(
            out var largeTradesInsertedRequestValue)) onLargeTradesInsertedRequest(largeTradesInsertedRequestValue);
        else if (TryGetWhaleTradesInsertedRequest(
            out var whaleTradesInsertedRequestValue)) onWhaleTradesInsertedRequest(whaleTradesInsertedRequestValue);
        else if (TryGetLiveSportsUpdatedRequest(out var liveSportsUpdatedRequestValue)) onLiveSportsUpdatedRequest(
            liveSportsUpdatedRequestValue);
        else if (TryGetTraderSyncedRequest(out var traderSyncedRequestValue)) onTraderSyncedRequest(
            traderSyncedRequestValue);
        else if (TryGetWhaleTraderSyncedRequest(out var whaleTraderSyncedRequestValue)) onWhaleTraderSyncedRequest(
            whaleTraderSyncedRequestValue);
        else if (TryGetLargePositionsUpdatedRequest(
            out var largePositionsUpdatedRequestValue)) onLargePositionsUpdatedRequest(
            largePositionsUpdatedRequestValue);
        else if (TryGetWalletGradeChangedRequest(out var walletGradeChangedRequestValue)) onWalletGradeChangedRequest(
            walletGradeChangedRequestValue);
        else if (TryGetSuspiciousTradeFlaggedRequest(
            out var suspiciousTradeFlaggedRequestValue)) onSuspiciousTradeFlaggedRequest(
            suspiciousTradeFlaggedRequestValue);
        else if (TryGetInsiderRadarFlagRaisedRequest(
            out var insiderRadarFlagRaisedRequestValue)) onInsiderRadarFlagRaisedRequest(
            insiderRadarFlagRaisedRequestValue);
        else if (TryGetSharpMoneyFlowDetectedRequest(
            out var sharpMoneyFlowDetectedRequestValue)) onSharpMoneyFlowDetectedRequest(
            sharpMoneyFlowDetectedRequestValue);
        else if (TryGetSmartMoneyFlowDetectedRequest(
            out var smartMoneyFlowDetectedRequestValue)) onSmartMoneyFlowDetectedRequest(
            smartMoneyFlowDetectedRequestValue);
        else if (TryGetExportJobReadyRequest(out var exportJobReadyRequestValue)) onExportJobReadyRequest(
            exportJobReadyRequestValue);
        else if (TryGetExportJobFailedRequest(out var exportJobFailedRequestValue)) onExportJobFailedRequest(
            exportJobFailedRequestValue);
        else if (TryGetExportJobExpiredRequest(out var exportJobExpiredRequestValue)) onExportJobExpiredRequest(
            exportJobExpiredRequestValue);
        else if (TryGetExportJobCancelledRequest(out var exportJobCancelledRequestValue)) onExportJobCancelledRequest(
            exportJobCancelledRequestValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(XinsiderCom0EventPayload)} holds no value.");
    }

    public virtual bool Equals(XinsiderCom0EventPayload? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetLargeTradeInsertedV2Request(out var value) => other.TryGetLargeTradeInsertedV2Request(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetLargeTradesInsertedRequest(out var value) => other.TryGetLargeTradesInsertedRequest(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWhaleTradesInsertedRequest(out var value) => other.TryGetWhaleTradesInsertedRequest(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetLiveSportsUpdatedRequest(out var value) => other.TryGetLiveSportsUpdatedRequest(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetTraderSyncedRequest(out var value) => other.TryGetTraderSyncedRequest(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWhaleTraderSyncedRequest(out var value) => other.TryGetWhaleTraderSyncedRequest(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetLargePositionsUpdatedRequest(out var value) => other.TryGetLargePositionsUpdatedRequest(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWalletGradeChangedRequest(out var value) => other.TryGetWalletGradeChangedRequest(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetSuspiciousTradeFlaggedRequest(out var value) => other.TryGetSuspiciousTradeFlaggedRequest(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetInsiderRadarFlagRaisedRequest(out var value) => other.TryGetInsiderRadarFlagRaisedRequest(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetSharpMoneyFlowDetectedRequest(out var value) => other.TryGetSharpMoneyFlowDetectedRequest(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetSmartMoneyFlowDetectedRequest(out var value) => other.TryGetSmartMoneyFlowDetectedRequest(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetExportJobReadyRequest(out var value) => other.TryGetExportJobReadyRequest(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetExportJobFailedRequest(out var value) => other.TryGetExportJobFailedRequest(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetExportJobExpiredRequest(out var value) => other.TryGetExportJobExpiredRequest(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetExportJobCancelledRequest(out var value) => other.TryGetExportJobCancelledRequest(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetLargeTradeInsertedV2Request(out var largeTradeInsertedV2RequestValue))
        {
            hash.Add(0);
            hash.AddValue(largeTradeInsertedV2RequestValue);
        }
        else if (TryGetLargeTradesInsertedRequest(out var largeTradesInsertedRequestValue))
        {
            hash.Add(1);
            hash.AddValue(largeTradesInsertedRequestValue);
        }
        else if (TryGetWhaleTradesInsertedRequest(out var whaleTradesInsertedRequestValue))
        {
            hash.Add(2);
            hash.AddValue(whaleTradesInsertedRequestValue);
        }
        else if (TryGetLiveSportsUpdatedRequest(out var liveSportsUpdatedRequestValue))
        {
            hash.Add(3);
            hash.AddValue(liveSportsUpdatedRequestValue);
        }
        else if (TryGetTraderSyncedRequest(out var traderSyncedRequestValue))
        {
            hash.Add(4);
            hash.AddValue(traderSyncedRequestValue);
        }
        else if (TryGetWhaleTraderSyncedRequest(out var whaleTraderSyncedRequestValue))
        {
            hash.Add(5);
            hash.AddValue(whaleTraderSyncedRequestValue);
        }
        else if (TryGetLargePositionsUpdatedRequest(out var largePositionsUpdatedRequestValue))
        {
            hash.Add(6);
            hash.AddValue(largePositionsUpdatedRequestValue);
        }
        else if (TryGetWalletGradeChangedRequest(out var walletGradeChangedRequestValue))
        {
            hash.Add(7);
            hash.AddValue(walletGradeChangedRequestValue);
        }
        else if (TryGetSuspiciousTradeFlaggedRequest(out var suspiciousTradeFlaggedRequestValue))
        {
            hash.Add(8);
            hash.AddValue(suspiciousTradeFlaggedRequestValue);
        }
        else if (TryGetInsiderRadarFlagRaisedRequest(out var insiderRadarFlagRaisedRequestValue))
        {
            hash.Add(9);
            hash.AddValue(insiderRadarFlagRaisedRequestValue);
        }
        else if (TryGetSharpMoneyFlowDetectedRequest(out var sharpMoneyFlowDetectedRequestValue))
        {
            hash.Add(10);
            hash.AddValue(sharpMoneyFlowDetectedRequestValue);
        }
        else if (TryGetSmartMoneyFlowDetectedRequest(out var smartMoneyFlowDetectedRequestValue))
        {
            hash.Add(11);
            hash.AddValue(smartMoneyFlowDetectedRequestValue);
        }
        else if (TryGetExportJobReadyRequest(out var exportJobReadyRequestValue))
        {
            hash.Add(12);
            hash.AddValue(exportJobReadyRequestValue);
        }
        else if (TryGetExportJobFailedRequest(out var exportJobFailedRequestValue))
        {
            hash.Add(13);
            hash.AddValue(exportJobFailedRequestValue);
        }
        else if (TryGetExportJobExpiredRequest(out var exportJobExpiredRequestValue))
        {
            hash.Add(14);
            hash.AddValue(exportJobExpiredRequestValue);
        }
        else if (TryGetExportJobCancelledRequest(out var exportJobCancelledRequestValue))
        {
            hash.Add(15);
            hash.AddValue(exportJobCancelledRequestValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(16);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class XinsiderCom0EventPayloadConverter : JsonConverter<XinsiderCom0EventPayload>
{
    public override XinsiderCom0EventPayload Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<LargeTradeInsertedV2Request>(
            root,
            options,
            out var largeTradeInsertedV2RequestValue))
        {
            return XinsiderCom0EventPayload.LargeTradeInsertedV2Request(largeTradeInsertedV2RequestValue);
        }
        if (JsonSerializer.TryDeserialize<LargeTradesInsertedRequest>(
            root,
            options,
            out var largeTradesInsertedRequestValue))
        {
            return XinsiderCom0EventPayload.LargeTradesInsertedRequest(largeTradesInsertedRequestValue);
        }
        if (JsonSerializer.TryDeserialize<WhaleTradesInsertedRequest>(
            root,
            options,
            out var whaleTradesInsertedRequestValue))
        {
            return XinsiderCom0EventPayload.WhaleTradesInsertedRequest(whaleTradesInsertedRequestValue);
        }
        if (JsonSerializer.TryDeserialize<LiveSportsUpdatedRequest>(
            root,
            options,
            out var liveSportsUpdatedRequestValue))
        {
            return XinsiderCom0EventPayload.LiveSportsUpdatedRequest(liveSportsUpdatedRequestValue);
        }
        if (JsonSerializer.TryDeserialize<TraderSyncedRequest>(root, options, out var traderSyncedRequestValue))
        {
            return XinsiderCom0EventPayload.TraderSyncedRequest(traderSyncedRequestValue);
        }
        if (JsonSerializer.TryDeserialize<WhaleTraderSyncedRequest>(
            root,
            options,
            out var whaleTraderSyncedRequestValue))
        {
            return XinsiderCom0EventPayload.WhaleTraderSyncedRequest(whaleTraderSyncedRequestValue);
        }
        if (JsonSerializer.TryDeserialize<LargePositionsUpdatedRequest>(
            root,
            options,
            out var largePositionsUpdatedRequestValue))
        {
            return XinsiderCom0EventPayload.LargePositionsUpdatedRequest(largePositionsUpdatedRequestValue);
        }
        if (JsonSerializer.TryDeserialize<WalletGradeChangedRequest>(
            root,
            options,
            out var walletGradeChangedRequestValue))
        {
            return XinsiderCom0EventPayload.WalletGradeChangedRequest(walletGradeChangedRequestValue);
        }
        if (JsonSerializer.TryDeserialize<SuspiciousTradeFlaggedRequest>(
            root,
            options,
            out var suspiciousTradeFlaggedRequestValue))
        {
            return XinsiderCom0EventPayload.SuspiciousTradeFlaggedRequest(suspiciousTradeFlaggedRequestValue);
        }
        if (JsonSerializer.TryDeserialize<InsiderRadarFlagRaisedRequest>(
            root,
            options,
            out var insiderRadarFlagRaisedRequestValue))
        {
            return XinsiderCom0EventPayload.InsiderRadarFlagRaisedRequest(insiderRadarFlagRaisedRequestValue);
        }
        if (JsonSerializer.TryDeserialize<SharpMoneyFlowDetectedRequest>(
            root,
            options,
            out var sharpMoneyFlowDetectedRequestValue))
        {
            return XinsiderCom0EventPayload.SharpMoneyFlowDetectedRequest(sharpMoneyFlowDetectedRequestValue);
        }
        if (JsonSerializer.TryDeserialize<SmartMoneyFlowDetectedRequest>(
            root,
            options,
            out var smartMoneyFlowDetectedRequestValue))
        {
            return XinsiderCom0EventPayload.SmartMoneyFlowDetectedRequest(smartMoneyFlowDetectedRequestValue);
        }
        if (JsonSerializer.TryDeserialize<ExportJobReadyRequest>(root, options, out var exportJobReadyRequestValue))
        {
            return XinsiderCom0EventPayload.ExportJobReadyRequest(exportJobReadyRequestValue);
        }
        if (JsonSerializer.TryDeserialize<ExportJobFailedRequest>(root, options, out var exportJobFailedRequestValue))
        {
            return XinsiderCom0EventPayload.ExportJobFailedRequest(exportJobFailedRequestValue);
        }
        if (JsonSerializer.TryDeserialize<ExportJobExpiredRequest>(root, options, out var exportJobExpiredRequestValue))
        {
            return XinsiderCom0EventPayload.ExportJobExpiredRequest(exportJobExpiredRequestValue);
        }
        if (JsonSerializer.TryDeserialize<ExportJobCancelledRequest>(
            root,
            options,
            out var exportJobCancelledRequestValue))
        {
            return XinsiderCom0EventPayload.ExportJobCancelledRequest(exportJobCancelledRequestValue);
        }
        return XinsiderCom0EventPayload.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, XinsiderCom0EventPayload value, JsonSerializerOptions options)
    {
        if (value.TryGetLargeTradeInsertedV2Request(out var largeTradeInsertedV2RequestValue))
        {
            JsonSerializer.Serialize(writer, largeTradeInsertedV2RequestValue, options);
        }
        else if (value.TryGetLargeTradesInsertedRequest(out var largeTradesInsertedRequestValue))
        {
            JsonSerializer.Serialize(writer, largeTradesInsertedRequestValue, options);
        }
        else if (value.TryGetWhaleTradesInsertedRequest(out var whaleTradesInsertedRequestValue))
        {
            JsonSerializer.Serialize(writer, whaleTradesInsertedRequestValue, options);
        }
        else if (value.TryGetLiveSportsUpdatedRequest(out var liveSportsUpdatedRequestValue))
        {
            JsonSerializer.Serialize(writer, liveSportsUpdatedRequestValue, options);
        }
        else if (value.TryGetTraderSyncedRequest(out var traderSyncedRequestValue))
        {
            JsonSerializer.Serialize(writer, traderSyncedRequestValue, options);
        }
        else if (value.TryGetWhaleTraderSyncedRequest(out var whaleTraderSyncedRequestValue))
        {
            JsonSerializer.Serialize(writer, whaleTraderSyncedRequestValue, options);
        }
        else if (value.TryGetLargePositionsUpdatedRequest(out var largePositionsUpdatedRequestValue))
        {
            JsonSerializer.Serialize(writer, largePositionsUpdatedRequestValue, options);
        }
        else if (value.TryGetWalletGradeChangedRequest(out var walletGradeChangedRequestValue))
        {
            JsonSerializer.Serialize(writer, walletGradeChangedRequestValue, options);
        }
        else if (value.TryGetSuspiciousTradeFlaggedRequest(out var suspiciousTradeFlaggedRequestValue))
        {
            JsonSerializer.Serialize(writer, suspiciousTradeFlaggedRequestValue, options);
        }
        else if (value.TryGetInsiderRadarFlagRaisedRequest(out var insiderRadarFlagRaisedRequestValue))
        {
            JsonSerializer.Serialize(writer, insiderRadarFlagRaisedRequestValue, options);
        }
        else if (value.TryGetSharpMoneyFlowDetectedRequest(out var sharpMoneyFlowDetectedRequestValue))
        {
            JsonSerializer.Serialize(writer, sharpMoneyFlowDetectedRequestValue, options);
        }
        else if (value.TryGetSmartMoneyFlowDetectedRequest(out var smartMoneyFlowDetectedRequestValue))
        {
            JsonSerializer.Serialize(writer, smartMoneyFlowDetectedRequestValue, options);
        }
        else if (value.TryGetExportJobReadyRequest(out var exportJobReadyRequestValue))
        {
            JsonSerializer.Serialize(writer, exportJobReadyRequestValue, options);
        }
        else if (value.TryGetExportJobFailedRequest(out var exportJobFailedRequestValue))
        {
            JsonSerializer.Serialize(writer, exportJobFailedRequestValue, options);
        }
        else if (value.TryGetExportJobExpiredRequest(out var exportJobExpiredRequestValue))
        {
            JsonSerializer.Serialize(writer, exportJobExpiredRequestValue, options);
        }
        else if (value.TryGetExportJobCancelledRequest(out var exportJobCancelledRequestValue))
        {
            JsonSerializer.Serialize(writer, exportJobCancelledRequestValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(XinsiderCom0EventPayload)} contains no valid value to serialize.");
        }
    }
}
