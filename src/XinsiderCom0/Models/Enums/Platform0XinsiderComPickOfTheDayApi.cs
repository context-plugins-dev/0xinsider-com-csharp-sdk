using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Provider platform. Always polymarket.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Platform0XinsiderComPickOfTheDayApi>))]
public sealed record Platform0XinsiderComPickOfTheDayApi : OpenStringEnum<Platform0XinsiderComPickOfTheDayApi>
{
    private Platform0XinsiderComPickOfTheDayApi(string value) : base(value)
    {
    }

    public static readonly Platform0XinsiderComPickOfTheDayApi Polymarket = new("polymarket");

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
