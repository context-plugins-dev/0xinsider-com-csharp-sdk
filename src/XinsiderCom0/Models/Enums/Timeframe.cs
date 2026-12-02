using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Timeframe>))]
public sealed record Timeframe : OpenStringEnum<Timeframe>
{
    private Timeframe(string value) : base(value)
    {
    }

    public static readonly Timeframe _1H = new("1h");

    public static readonly Timeframe _4H = new("4h");

    public static readonly Timeframe _24H = new("24h");

    public static readonly Timeframe _7D = new("7d");

    public TResult Match<TResult>(Func<TResult> on_1H,
        Func<TResult> on_4H,
        Func<TResult> on_24H,
        Func<TResult> on_7D,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == _1H => on_1H(),
            _ when this == _4H => on_4H(),
            _ when this == _24H => on_24H(),
            _ when this == _7D => on_7D(),
            _ => otherwise(Value)
        };

    public void Match(Action on_1H, Action on_4H, Action on_24H, Action on_7D, Action<string> otherwise)
    {
        if (this == _1H) on_1H();
        else if (this == _4H) on_4H();
        else if (this == _24H) on_24H();
        else if (this == _7D) on_7D();
        else otherwise(Value);
    }
}
