using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status0XinsiderComSystemApi>))]
public sealed record Status0XinsiderComSystemApi : OpenStringEnum<Status0XinsiderComSystemApi>
{
    private Status0XinsiderComSystemApi(string value) : base(value)
    {
    }

    public static readonly Status0XinsiderComSystemApi Ok = new("ok");

    public static readonly Status0XinsiderComSystemApi Degraded = new("degraded");

    public static readonly Status0XinsiderComSystemApi Down = new("down");

    public static readonly Status0XinsiderComSystemApi Maintenance = new("maintenance");

    public TResult Match<TResult>(Func<TResult> onOk,
        Func<TResult> onDegraded,
        Func<TResult> onDown,
        Func<TResult> onMaintenance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ok => onOk(),
            _ when this == Degraded => onDegraded(),
            _ when this == Down => onDown(),
            _ when this == Maintenance => onMaintenance(),
            _ => otherwise(Value)
        };

    public void Match(Action onOk, Action onDegraded, Action onDown, Action onMaintenance, Action<string> otherwise)
    {
        if (this == Ok) onOk();
        else if (this == Degraded) onDegraded();
        else if (this == Down) onDown();
        else if (this == Maintenance) onMaintenance();
        else otherwise(Value);
    }
}
