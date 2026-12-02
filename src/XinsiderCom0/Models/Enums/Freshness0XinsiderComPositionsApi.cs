using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Backend-computed staleness bucket derived from last_reconciled_at.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Freshness0XinsiderComPositionsApi>))]
public sealed record Freshness0XinsiderComPositionsApi : OpenStringEnum<Freshness0XinsiderComPositionsApi>
{
    private Freshness0XinsiderComPositionsApi(string value) : base(value)
    {
    }

    public static readonly Freshness0XinsiderComPositionsApi Fresh = new("fresh");

    public static readonly Freshness0XinsiderComPositionsApi Refreshing = new("refreshing");

    public static readonly Freshness0XinsiderComPositionsApi Stale = new("stale");

    public static readonly Freshness0XinsiderComPositionsApi Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onFresh,
        Func<TResult> onRefreshing,
        Func<TResult> onStale,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fresh => onFresh(),
            _ when this == Refreshing => onRefreshing(),
            _ when this == Stale => onStale(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onFresh, Action onRefreshing, Action onStale, Action onUnknown, Action<string> otherwise)
    {
        if (this == Fresh) onFresh();
        else if (this == Refreshing) onRefreshing();
        else if (this == Stale) onStale();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
