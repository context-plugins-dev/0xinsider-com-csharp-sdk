using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Aggregate CLV state. Counts remain available for mixed measured/pending/unavailable populations.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ClvState>))]
public sealed record ClvState : OpenStringEnum<ClvState>
{
    private ClvState(string value) : base(value)
    {
    }

    public static readonly ClvState Measured = new("measured");

    public static readonly ClvState Pending = new("pending");

    public static readonly ClvState Unavailable = new("unavailable");

    public static readonly ClvState NotApplicable = new("not_applicable");

    public static readonly ClvState None = new("none");

    public TResult Match<TResult>(Func<TResult> onMeasured,
        Func<TResult> onPending,
        Func<TResult> onUnavailable,
        Func<TResult> onNotApplicable,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Measured => onMeasured(),
            _ when this == Pending => onPending(),
            _ when this == Unavailable => onUnavailable(),
            _ when this == NotApplicable => onNotApplicable(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onMeasured,
        Action onPending,
        Action onUnavailable,
        Action onNotApplicable,
        Action onNone,
        Action<string> otherwise)
    {
        if (this == Measured) onMeasured();
        else if (this == Pending) onPending();
        else if (this == Unavailable) onUnavailable();
        else if (this == NotApplicable) onNotApplicable();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
