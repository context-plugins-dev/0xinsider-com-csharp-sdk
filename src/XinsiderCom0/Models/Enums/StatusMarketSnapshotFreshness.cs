using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusMarketSnapshotFreshness>))]
public sealed class StatusMarketSnapshotFreshness : OpenStringEnum<StatusMarketSnapshotFreshness>
{
    private StatusMarketSnapshotFreshness(string value) : base(value)
    {
    }

    public static readonly StatusMarketSnapshotFreshness Fresh = new("fresh");

    public static readonly StatusMarketSnapshotFreshness Stale = new("stale");

    public static readonly StatusMarketSnapshotFreshness Available = new("available");

    public static readonly StatusMarketSnapshotFreshness NotLive = new("not_live");

    public static readonly StatusMarketSnapshotFreshness Unavailable = new("unavailable");

    public TResult Match<TResult>(Func<TResult> onFresh,
        Func<TResult> onStale,
        Func<TResult> onAvailable,
        Func<TResult> onNotLive,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fresh => onFresh(),
            _ when this == Stale => onStale(),
            _ when this == Available => onAvailable(),
            _ when this == NotLive => onNotLive(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onFresh,
        Action onStale,
        Action onAvailable,
        Action onNotLive,
        Action onUnavailable,
        Action<string> otherwise)
    {
        if (this == Fresh) onFresh();
        else if (this == Stale) onStale();
        else if (this == Available) onAvailable();
        else if (this == NotLive) onNotLive();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
