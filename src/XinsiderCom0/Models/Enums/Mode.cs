using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Mode>))]
public sealed record Mode : OpenStringEnum<Mode>
{
    private Mode(string value) : base(value)
    {
    }

    public static readonly Mode Live = new("live");

    public static readonly Mode Stable = new("stable");

    public TResult Match<TResult>(Func<TResult> onLive, Func<TResult> onStable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Live => onLive(),
            _ when this == Stable => onStable(),
            _ => otherwise(Value)
        };

    public void Match(Action onLive, Action onStable, Action<string> otherwise)
    {
        if (this == Live) onLive();
        else if (this == Stable) onStable();
        else otherwise(Value);
    }
}
