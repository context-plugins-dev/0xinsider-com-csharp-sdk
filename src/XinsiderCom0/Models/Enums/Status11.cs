using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status11>))]
public sealed record Status11 : OpenStringEnum<Status11>
{
    private Status11(string value) : base(value)
    {
    }

    public static readonly Status11 Available = new("available");

    public static readonly Status11 Unavailable = new("unavailable");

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
