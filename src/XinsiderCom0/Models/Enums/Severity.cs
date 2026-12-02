using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Severity>))]
public sealed record Severity : OpenStringEnum<Severity>
{
    private Severity(string value) : base(value)
    {
    }

    public static readonly Severity Flag = new("flag");

    public static readonly Severity Watch = new("watch");

    public TResult Match<TResult>(Func<TResult> onFlag, Func<TResult> onWatch, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Flag => onFlag(),
            _ when this == Watch => onWatch(),
            _ => otherwise(Value)
        };

    public void Match(Action onFlag, Action onWatch, Action<string> otherwise)
    {
        if (this == Flag) onFlag();
        else if (this == Watch) onWatch();
        else otherwise(Value);
    }
}
