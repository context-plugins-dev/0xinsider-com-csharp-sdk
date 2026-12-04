using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Outcome side the flagged fill took.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SideSuspiciousTradeFlaggedData>))]
public sealed class SideSuspiciousTradeFlaggedData : OpenStringEnum<SideSuspiciousTradeFlaggedData>
{
    private SideSuspiciousTradeFlaggedData(string value) : base(value)
    {
    }

    public static readonly SideSuspiciousTradeFlaggedData Yes = new("yes");

    public static readonly SideSuspiciousTradeFlaggedData No = new("no");

    public TResult Match<TResult>(Func<TResult> onYes, Func<TResult> onNo, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Yes => onYes(),
            _ when this == No => onNo(),
            _ => otherwise(Value)
        };

    public void Match(Action onYes, Action onNo, Action<string> otherwise)
    {
        if (this == Yes) onYes();
        else if (this == No) onNo();
        else otherwise(Value);
    }
}
