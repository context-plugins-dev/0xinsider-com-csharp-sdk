using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Binary outcome side. Non-binary positions are not surfaced on V1.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Side0XinsiderComPositionsApi>))]
public sealed record Side0XinsiderComPositionsApi : OpenStringEnum<Side0XinsiderComPositionsApi>
{
    private Side0XinsiderComPositionsApi(string value) : base(value)
    {
    }

    public static readonly Side0XinsiderComPositionsApi Yes = new("YES");

    public static readonly Side0XinsiderComPositionsApi No = new("NO");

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
