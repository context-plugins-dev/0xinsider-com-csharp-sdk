using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XUsageAccounting>))]
public sealed record XUsageAccounting : OpenStringEnum<XUsageAccounting>
{
    private XUsageAccounting(string value) : base(value)
    {
    }

    public static readonly XUsageAccounting Persisted = new("persisted");

    public static readonly XUsageAccounting Failed = new("failed");

    public static readonly XUsageAccounting Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onPersisted,
        Func<TResult> onFailed,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Persisted => onPersisted(),
            _ when this == Failed => onFailed(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onPersisted, Action onFailed, Action onUnknown, Action<string> otherwise)
    {
        if (this == Persisted) onPersisted();
        else if (this == Failed) onFailed();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
