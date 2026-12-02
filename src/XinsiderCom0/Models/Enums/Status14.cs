using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status14>))]
public sealed record Status14 : OpenStringEnum<Status14>
{
    private Status14(string value) : base(value)
    {
    }

    public static readonly Status14 Active = new("active");

    public static readonly Status14 Closed = new("closed");

    public static readonly Status14 All = new("all");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onClosed,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Closed => onClosed(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onClosed, Action onAll, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Closed) onClosed();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
