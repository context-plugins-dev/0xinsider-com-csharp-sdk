using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// <c>ready</c> when the series is served; an empty one is a wallet with no sports or esports day, or one that traded no sports or esports market (#30589, #30657) or trades only combos (#30637). <c>pending</c> when the wallet's sports and esports record does not carry the daily series yet: every section is empty, realized is null, and the empty sections never mean zero. Retry later.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SeriesStatus>))]
public sealed record SeriesStatus : OpenStringEnum<SeriesStatus>
{
    private SeriesStatus(string value) : base(value)
    {
    }

    public static readonly SeriesStatus Ready = new("ready");

    public static readonly SeriesStatus Pending = new("pending");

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
