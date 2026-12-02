using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Window>))]
public sealed record Window : OpenStringEnum<Window>
{
    private Window(string value) : base(value)
    {
    }

    public static readonly Window _24H = new("24h");

    public static readonly Window _7D = new("7d");

    public static readonly Window All = new("all");

    public TResult Match<TResult>(Func<TResult> on_24H,
        Func<TResult> on_7D,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == _24H => on_24H(),
            _ when this == _7D => on_7D(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action on_24H, Action on_7D, Action onAll, Action<string> otherwise)
    {
        if (this == _24H) on_24H();
        else if (this == _7D) on_7D();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
