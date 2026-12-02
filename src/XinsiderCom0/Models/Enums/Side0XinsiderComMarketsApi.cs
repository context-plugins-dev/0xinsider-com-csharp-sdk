using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Side0XinsiderComMarketsApi>))]
public sealed record Side0XinsiderComMarketsApi : OpenStringEnum<Side0XinsiderComMarketsApi>
{
    private Side0XinsiderComMarketsApi(string value) : base(value)
    {
    }

    public static readonly Side0XinsiderComMarketsApi Yes = new("YES");

    public static readonly Side0XinsiderComMarketsApi No = new("NO");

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
