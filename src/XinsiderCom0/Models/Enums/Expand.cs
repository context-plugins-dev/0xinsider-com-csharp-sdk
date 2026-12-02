using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Expand>))]
public sealed record Expand : OpenStringEnum<Expand>
{
    private Expand(string value) : base(value)
    {
    }

    public static readonly Expand Trade = new("trade");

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
