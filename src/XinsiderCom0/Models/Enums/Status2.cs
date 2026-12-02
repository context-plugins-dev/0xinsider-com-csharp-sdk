using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status2>))]
public sealed record Status2 : OpenStringEnum<Status2>
{
    private Status2(string value) : base(value)
    {
    }

    public static readonly Status2 Available = new("available");

    public static readonly Status2 Partial = new("partial");

    public static readonly Status2 Unavailable = new("unavailable");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onPartial,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Partial => onPartial(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable, Action onPartial, Action onUnavailable, Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Partial) onPartial();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
