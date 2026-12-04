using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusBackgroundJobs>))]
public sealed class StatusBackgroundJobs : OpenStringEnum<StatusBackgroundJobs>
{
    private StatusBackgroundJobs(string value) : base(value)
    {
    }

    public static readonly StatusBackgroundJobs Ok = new("ok");

    public static readonly StatusBackgroundJobs Degraded = new("degraded");

    public static readonly StatusBackgroundJobs Down = new("down");

    public static readonly StatusBackgroundJobs NotChecked = new("not_checked");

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
