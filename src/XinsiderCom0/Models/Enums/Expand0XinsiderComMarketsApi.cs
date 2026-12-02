using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Expand0XinsiderComMarketsApi>))]
public sealed record Expand0XinsiderComMarketsApi : OpenStringEnum<Expand0XinsiderComMarketsApi>
{
    private Expand0XinsiderComMarketsApi(string value) : base(value)
    {
    }

    public static readonly Expand0XinsiderComMarketsApi Trust = new("trust");

    public TResult Match<TResult>(Func<TResult> onTrust, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Trust => onTrust(),
            _ => otherwise(Value)
        };

    public void Match(Action onTrust, Action<string> otherwise)
    {
        if (this == Trust) onTrust();
        else otherwise(Value);
    }
}
