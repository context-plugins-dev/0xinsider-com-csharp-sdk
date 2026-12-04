using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<MinGradeVariantEjgovv>))]
public sealed class MinGradeVariantEjgovv : OpenStringEnum<MinGradeVariantEjgovv>
{
    private MinGradeVariantEjgovv(string value) : base(value)
    {
    }

    public static readonly MinGradeVariantEjgovv S = new("S");

    public static readonly MinGradeVariantEjgovv A = new("A");

    public static readonly MinGradeVariantEjgovv B = new("B");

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
