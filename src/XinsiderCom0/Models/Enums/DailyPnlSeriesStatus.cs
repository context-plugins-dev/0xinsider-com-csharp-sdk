using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// <c>ready</c> when daily_pnl_series is served; an all-zero one is a wallet with no sports or esports P&amp;L in the window. <c>pending</c> when the wallet's sports and esports record does not carry its daily series yet, or the wallet is not in the 0xinsider database: daily_pnl_series is empty and never means zero. Retry later.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DailyPnlSeriesStatus>))]
public sealed record DailyPnlSeriesStatus : OpenStringEnum<DailyPnlSeriesStatus>
{
    private DailyPnlSeriesStatus(string value) : base(value)
    {
    }

    public static readonly DailyPnlSeriesStatus Ready = new("ready");

    public static readonly DailyPnlSeriesStatus Pending = new("pending");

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
