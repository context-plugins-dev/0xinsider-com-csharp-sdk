using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status110XinsiderComTradersApi>))]
public sealed record Status110XinsiderComTradersApi : OpenStringEnum<Status110XinsiderComTradersApi>
{
    private Status110XinsiderComTradersApi(string value) : base(value)
    {
    }

    public static readonly Status110XinsiderComTradersApi Ok = new("ok");

    public static readonly Status110XinsiderComTradersApi Error = new("error");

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
