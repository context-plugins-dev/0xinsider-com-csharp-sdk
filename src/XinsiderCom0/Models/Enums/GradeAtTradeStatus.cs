using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// graded: grade_at_trade holds the recorded grade. ungraded: the trader was recorded without a grade at that moment. unknown: no record covers the moment, which is every trade before 2026-09-19T23:00Z and a trade that fell between a grade change and its confirmation. unknown never means ungraded.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GradeAtTradeStatus>))]
public sealed record GradeAtTradeStatus : OpenStringEnum<GradeAtTradeStatus>
{
    private GradeAtTradeStatus(string value) : base(value)
    {
    }

    public static readonly GradeAtTradeStatus Graded = new("graded");

    public static readonly GradeAtTradeStatus Ungraded = new("ungraded");

    public static readonly GradeAtTradeStatus Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onGraded,
        Func<TResult> onUngraded,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Graded => onGraded(),
            _ when this == Ungraded => onUngraded(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraded, Action onUngraded, Action onUnknown, Action<string> otherwise)
    {
        if (this == Graded) onGraded();
        else if (this == Ungraded) onUngraded();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
