using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XQueryValidation>))]
public sealed record XQueryValidation : OpenStringEnum<XQueryValidation>
{
    private XQueryValidation(string value) : base(value)
    {
    }

    public static readonly XQueryValidation Strict = new("strict");

    public TResult Match<TResult>(Func<TResult> onStrict, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Strict => onStrict(),
            _ => otherwise(Value)
        };

    public void Match(Action onStrict, Action<string> otherwise)
    {
        if (this == Strict) onStrict();
        else otherwise(Value);
    }
}
