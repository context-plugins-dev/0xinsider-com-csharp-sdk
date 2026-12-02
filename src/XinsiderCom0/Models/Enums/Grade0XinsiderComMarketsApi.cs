using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// All-time trader grade. This route lists the S/A/B cohort only, the same cohort a Pick of the Day roster lists.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Grade0XinsiderComMarketsApi>))]
public sealed record Grade0XinsiderComMarketsApi : OpenStringEnum<Grade0XinsiderComMarketsApi>
{
    private Grade0XinsiderComMarketsApi(string value) : base(value)
    {
    }

    public static readonly Grade0XinsiderComMarketsApi S = new("S");

    public static readonly Grade0XinsiderComMarketsApi A = new("A");

    public static readonly Grade0XinsiderComMarketsApi B = new("B");

    public TResult Match<TResult>(Func<TResult> onS,
        Func<TResult> onA,
        Func<TResult> onB,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == S => onS(),
            _ when this == A => onA(),
            _ when this == B => onB(),
            _ => otherwise(Value)
        };

    public void Match(Action onS, Action onA, Action onB, Action<string> otherwise)
    {
        if (this == S) onS();
        else if (this == A) onA();
        else if (this == B) onB();
        else otherwise(Value);
    }
}
