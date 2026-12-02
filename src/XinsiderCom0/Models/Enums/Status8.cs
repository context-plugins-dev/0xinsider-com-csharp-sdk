using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// A settled market's roster is whatever the provider still lists as open; it empties as holders redeem.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status8>))]
public sealed record Status8 : OpenStringEnum<Status8>
{
    private Status8(string value) : base(value)
    {
    }

    public static readonly Status8 Open = new("open");

    public static readonly Status8 Closed = new("closed");

    public static readonly Status8 Resolved = new("resolved");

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
