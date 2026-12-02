using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Platform0XinsiderComMarketsApi>))]
public sealed record Platform0XinsiderComMarketsApi : OpenStringEnum<Platform0XinsiderComMarketsApi>
{
    private Platform0XinsiderComMarketsApi(string value) : base(value)
    {
    }

    public static readonly Platform0XinsiderComMarketsApi Polymarket = new("polymarket");

    public TResult Match<TResult>(Func<TResult> onPolymarket, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Polymarket => onPolymarket(),
            _ => otherwise(Value)
        };

    public void Match(Action onPolymarket, Action<string> otherwise)
    {
        if (this == Polymarket) onPolymarket();
        else otherwise(Value);
    }
}
