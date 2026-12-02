using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// The grade the trader held when the trade happened, from recorded grade history (recorded from 2026-09-19T23:00Z). Null unless grade_at_trade_status is graded. Never today's grade projected backward.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GradeAtTrade>))]
public sealed record GradeAtTrade : OpenStringEnum<GradeAtTrade>
{
    private GradeAtTrade(string value) : base(value)
    {
    }

    public static readonly GradeAtTrade S = new("S");

    public static readonly GradeAtTrade A = new("A");

    public static readonly GradeAtTrade B = new("B");

    public static readonly GradeAtTrade C = new("C");

    public static readonly GradeAtTrade D = new("D");

    public static readonly GradeAtTrade F = new("F");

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
