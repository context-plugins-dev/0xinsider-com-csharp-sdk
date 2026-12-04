using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusMarketSnapshotTopOfBook>))]
public sealed class StatusMarketSnapshotTopOfBook : OpenStringEnum<StatusMarketSnapshotTopOfBook>
{
    private StatusMarketSnapshotTopOfBook(string value) : base(value)
    {
    }

    public static readonly StatusMarketSnapshotTopOfBook Available = new("available");

    public static readonly StatusMarketSnapshotTopOfBook Unavailable = new("unavailable");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable, Action onUnavailable, Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
