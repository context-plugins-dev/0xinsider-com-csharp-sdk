using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusExportCompleteness>))]
public sealed class StatusExportCompleteness : OpenStringEnum<StatusExportCompleteness>
{
    private StatusExportCompleteness(string value) : base(value)
    {
    }

    public static readonly StatusExportCompleteness Complete = new("complete");

    public static readonly StatusExportCompleteness Partial = new("partial");

    public static readonly StatusExportCompleteness Empty = new("empty");

    public TResult Match<TResult>(Func<TResult> onComplete,
        Func<TResult> onPartial,
        Func<TResult> onEmpty,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Complete => onComplete(),
            _ when this == Partial => onPartial(),
            _ when this == Empty => onEmpty(),
            _ => otherwise(Value)
        };

    public void Match(Action onComplete, Action onPartial, Action onEmpty, Action<string> otherwise)
    {
        if (this == Complete) onComplete();
        else if (this == Partial) onPartial();
        else if (this == Empty) onEmpty();
        else otherwise(Value);
    }
}
