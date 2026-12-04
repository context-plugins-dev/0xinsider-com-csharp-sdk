using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// graded has a proven grade; ungraded is a proven null grade; unknown has no valid historical observation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusTraderGradeAt>))]
public sealed class StatusTraderGradeAt : OpenStringEnum<StatusTraderGradeAt>
{
    private StatusTraderGradeAt(string value) : base(value)
    {
    }

    public static readonly StatusTraderGradeAt Graded = new("graded");

    public static readonly StatusTraderGradeAt Ungraded = new("ungraded");

    public static readonly StatusTraderGradeAt Unknown = new("unknown");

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
