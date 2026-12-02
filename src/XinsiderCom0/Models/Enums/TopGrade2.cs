using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Best grade present on the piled side; null when none.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TopGrade2>))]
public sealed record TopGrade2 : OpenStringEnum<TopGrade2>
{
    private TopGrade2(string value) : base(value)
    {
    }

    public static readonly TopGrade2 S = new("S");

    public static readonly TopGrade2 A = new("A");

    public static readonly TopGrade2 B = new("B");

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
