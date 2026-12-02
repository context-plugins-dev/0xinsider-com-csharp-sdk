using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Requested holder-presence grade floor, S/A/B. A holder at that grade or better admits the row; other holders remain visible.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MinGrade0XinsiderComMarketsApi>))]
public sealed record MinGrade0XinsiderComMarketsApi : OpenStringEnum<MinGrade0XinsiderComMarketsApi>
{
    private MinGrade0XinsiderComMarketsApi(string value) : base(value)
    {
    }

    public static readonly MinGrade0XinsiderComMarketsApi S = new("S");

    public static readonly MinGrade0XinsiderComMarketsApi A = new("A");

    public static readonly MinGrade0XinsiderComMarketsApi B = new("B");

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
