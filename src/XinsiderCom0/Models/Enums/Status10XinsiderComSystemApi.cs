using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status10XinsiderComSystemApi>))]
public sealed record Status10XinsiderComSystemApi : OpenStringEnum<Status10XinsiderComSystemApi>
{
    private Status10XinsiderComSystemApi(string value) : base(value)
    {
    }

    public static readonly Status10XinsiderComSystemApi Ok = new("ok");

    public static readonly Status10XinsiderComSystemApi Degraded = new("degraded");

    public static readonly Status10XinsiderComSystemApi Down = new("down");

    public static readonly Status10XinsiderComSystemApi NotChecked = new("not_checked");

    public TResult Match<TResult>(Func<TResult> onOk,
        Func<TResult> onDegraded,
        Func<TResult> onDown,
        Func<TResult> onNotChecked,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ok => onOk(),
            _ when this == Degraded => onDegraded(),
            _ when this == Down => onDown(),
            _ when this == NotChecked => onNotChecked(),
            _ => otherwise(Value)
        };

    public void Match(Action onOk, Action onDegraded, Action onDown, Action onNotChecked, Action<string> otherwise)
    {
        if (this == Ok) onOk();
        else if (this == Degraded) onDegraded();
        else if (this == Down) onDown();
        else if (this == NotChecked) onNotChecked();
        else otherwise(Value);
    }
}
