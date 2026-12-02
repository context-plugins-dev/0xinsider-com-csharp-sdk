using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status13>))]
public sealed record Status13 : OpenStringEnum<Status13>
{
    private Status13(string value) : base(value)
    {
    }

    public static readonly Status13 Ok = new("ok");

    public static readonly Status13 Error = new("error");

    public TResult Match<TResult>(Func<TResult> onOk, Func<TResult> onError, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ok => onOk(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onOk, Action onError, Action<string> otherwise)
    {
        if (this == Ok) onOk();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
