using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Minimum trader grade included in the flow.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GradeFloor>))]
public sealed record GradeFloor : OpenStringEnum<GradeFloor>
{
    private GradeFloor(string value) : base(value)
    {
    }

    public static readonly GradeFloor S = new("S");

    public static readonly GradeFloor A = new("A");

    public static readonly GradeFloor B = new("B");

    public static readonly GradeFloor C = new("C");

    public static readonly GradeFloor D = new("D");

    public static readonly GradeFloor F = new("F");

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
