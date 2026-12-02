using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Echoes the opt-in admission rule a request named; omitted on a default read. When present, data, funnel, coverage, degraded and degradation_reasons describe that selection, not the default one.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Admission>))]
public sealed record Admission : OpenStringEnum<Admission>
{
    private Admission(string value) : base(value)
    {
    }

    public static readonly Admission MostHeld48H = new("most_held_48h");

    public TResult Match<TResult>(Func<TResult> onMostHeld48H, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MostHeld48H => onMostHeld48H(),
            _ => otherwise(Value)
        };

    public void Match(Action onMostHeld48H, Action<string> otherwise)
    {
        if (this == MostHeld48H) onMostHeld48H();
        else otherwise(Value);
    }
}
