using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Whether CLV applies. A visible resolved pick published after kickoff is not_applicable.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ClvApplicability>))]
public sealed record ClvApplicability : OpenStringEnum<ClvApplicability>
{
    private ClvApplicability(string value) : base(value)
    {
    }

    public static readonly ClvApplicability Applicable = new("applicable");

    public static readonly ClvApplicability NotApplicable = new("not_applicable");

    public TResult Match<TResult>(Func<TResult> onApplicable,
        Func<TResult> onNotApplicable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Applicable => onApplicable(),
            _ when this == NotApplicable => onNotApplicable(),
            _ => otherwise(Value)
        };

    public void Match(Action onApplicable, Action onNotApplicable, Action<string> otherwise)
    {
        if (this == Applicable) onApplicable();
        else if (this == NotApplicable) onNotApplicable();
        else otherwise(Value);
    }
}
