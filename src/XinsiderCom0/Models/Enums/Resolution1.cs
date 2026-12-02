using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Resolution1>))]
public sealed record Resolution1 : OpenStringEnum<Resolution1>
{
    private Resolution1(string value) : base(value)
    {
    }

    public static readonly Resolution1 _1D = new("1d");

    public static readonly Resolution1 _1W = new("1w");

    public TResult Match<TResult>(Func<TResult> on_1D, Func<TResult> on_1W, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == _1D => on_1D(),
            _ when this == _1W => on_1W(),
            _ => otherwise(Value)
        };

    public void Match(Action on_1D, Action on_1W, Action<string> otherwise)
    {
        if (this == _1D) on_1D();
        else if (this == _1W) on_1W();
        else otherwise(Value);
    }
}
