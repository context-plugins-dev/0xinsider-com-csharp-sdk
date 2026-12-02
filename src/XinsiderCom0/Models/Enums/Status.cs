using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Result of the YES conjunction, independent of the wallet side or its P&amp;L.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed record Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Pending = new("pending");

    public static readonly Status Won = new("won");

    public static readonly Status Lost = new("lost");

    public static readonly Status Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onWon,
        Func<TResult> onLost,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Won => onWon(),
            _ when this == Lost => onLost(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onWon, Action onLost, Action onUnknown, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Won) onWon();
        else if (this == Lost) onLost();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
