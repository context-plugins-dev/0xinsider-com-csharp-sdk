using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Whether the export file's pnl section holds the wallet's sports and esports day series, the file's export_metadata.pnl_series_status. pending means 0xinsider has not computed the series yet: the dates are null and counts.pnl_days is 0, which then never means the wallet has no day. A wallet that traded no sports or esports market is ready with null dates and counts.pnl_days 0: it never gets a series, and with nothing stored completeness.status is empty (since 2026-10-29, #30620, #30657).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PnlSeriesStatus>))]
public sealed record PnlSeriesStatus : OpenStringEnum<PnlSeriesStatus>
{
    private PnlSeriesStatus(string value) : base(value)
    {
    }

    public static readonly PnlSeriesStatus Ready = new("ready");

    public static readonly PnlSeriesStatus Pending = new("pending");

    public TResult Match<TResult>(Func<TResult> onReady, Func<TResult> onPending, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ready => onReady(),
            _ when this == Pending => onPending(),
            _ => otherwise(Value)
        };

    public void Match(Action onReady, Action onPending, Action<string> otherwise)
    {
        if (this == Ready) onReady();
        else if (this == Pending) onPending();
        else otherwise(Value);
    }
}
