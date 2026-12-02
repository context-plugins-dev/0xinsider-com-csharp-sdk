using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Expand1>))]
public sealed record Expand1 : OpenStringEnum<Expand1>
{
    private Expand1(string value) : base(value)
    {
    }

    public static readonly Expand1 Trade = new("trade");

    public TResult Match<TResult>(Func<TResult> onTrade, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Trade => onTrade(),
            _ => otherwise(Value)
        };

    public void Match(Action onTrade, Action<string> otherwise)
    {
        if (this == Trade) onTrade();
        else otherwise(Value);
    }
}
