using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusBatchTraderItem>))]
public sealed class StatusBatchTraderItem : OpenStringEnum<StatusBatchTraderItem>
{
    private StatusBatchTraderItem(string value) : base(value)
    {
    }

    public static readonly StatusBatchTraderItem Ok = new("ok");

    public static readonly StatusBatchTraderItem Error = new("error");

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
