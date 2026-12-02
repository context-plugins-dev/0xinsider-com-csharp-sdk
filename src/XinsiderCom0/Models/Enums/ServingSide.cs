using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// The serving player in live_score.scores display order. Omitted when API-Tennis does not identify the server.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServingSide>))]
public sealed record ServingSide : OpenStringEnum<ServingSide>
{
    private ServingSide(string value) : base(value)
    {
    }

    public static readonly ServingSide First = new("first");

    public static readonly ServingSide Second = new("second");

    public TResult Match<TResult>(Func<TResult> onFirst, Func<TResult> onSecond, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == First => onFirst(),
            _ when this == Second => onSecond(),
            _ => otherwise(Value)
        };

    public void Match(Action onFirst, Action onSecond, Action<string> otherwise)
    {
        if (this == First) onFirst();
        else if (this == Second) onSecond();
        else otherwise(Value);
    }
}
