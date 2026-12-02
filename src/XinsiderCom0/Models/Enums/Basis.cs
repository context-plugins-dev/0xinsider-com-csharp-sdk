using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Basis>))]
public sealed record Basis : OpenStringEnum<Basis>
{
    private Basis(string value) : base(value)
    {
    }

    public static readonly Basis Midpoint = new("midpoint");

    public static readonly Basis LastTrade = new("last_trade");

    public TResult Match<TResult>(Func<TResult> onMidpoint,
        Func<TResult> onLastTrade,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Midpoint => onMidpoint(),
            _ when this == LastTrade => onLastTrade(),
            _ => otherwise(Value)
        };

    public void Match(Action onMidpoint, Action onLastTrade, Action<string> otherwise)
    {
        if (this == Midpoint) onMidpoint();
        else if (this == LastTrade) onLastTrade();
        else otherwise(Value);
    }
}
