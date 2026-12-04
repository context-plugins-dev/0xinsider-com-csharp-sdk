using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Grade only when status is graded; null otherwise.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GradeTraderGradeAt>))]
public sealed class GradeTraderGradeAt : OpenStringEnum<GradeTraderGradeAt>
{
    private GradeTraderGradeAt(string value) : base(value)
    {
    }

    public static readonly GradeTraderGradeAt S = new("S");

    public static readonly GradeTraderGradeAt A = new("A");

    public static readonly GradeTraderGradeAt B = new("B");

    public static readonly GradeTraderGradeAt C = new("C");

    public static readonly GradeTraderGradeAt D = new("D");

    public static readonly GradeTraderGradeAt F = new("F");

    public TResult Match<TResult>(Func<TResult> onS,
        Func<TResult> onA,
        Func<TResult> onB,
        Func<TResult> onC,
        Func<TResult> onD,
        Func<TResult> onF,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == S => onS(),
            _ when this == A => onA(),
            _ when this == B => onB(),
            _ when this == C => onC(),
            _ when this == D => onD(),
            _ when this == F => onF(),
            _ => otherwise(Value)
        };

    public void Match(Action onS, Action onA, Action onB, Action onC, Action onD, Action onF, Action<string> otherwise)
    {
        if (this == S) onS();
        else if (this == A) onA();
        else if (this == B) onB();
        else if (this == C) onC();
        else if (this == D) onD();
        else if (this == F) onF();
        else otherwise(Value);
    }
}
