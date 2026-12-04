using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// A settled market's roster is whatever the provider still lists as open; it empties as holders redeem.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusMarketHoldersMarket>))]
public sealed class StatusMarketHoldersMarket : OpenStringEnum<StatusMarketHoldersMarket>
{
    private StatusMarketHoldersMarket(string value) : base(value)
    {
    }

    public static readonly StatusMarketHoldersMarket Open = new("open");

    public static readonly StatusMarketHoldersMarket Closed = new("closed");

    public static readonly StatusMarketHoldersMarket Resolved = new("resolved");

    public TResult Match<TResult>(Func<TResult> onOpen,
        Func<TResult> onClosed,
        Func<TResult> onResolved,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Open => onOpen(),
            _ when this == Closed => onClosed(),
            _ when this == Resolved => onResolved(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpen, Action onClosed, Action onResolved, Action<string> otherwise)
    {
        if (this == Open) onOpen();
        else if (this == Closed) onClosed();
        else if (this == Resolved) onResolved();
        else otherwise(Value);
    }
}
