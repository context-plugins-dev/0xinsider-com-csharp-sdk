using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status10>))]
public sealed record Status10 : OpenStringEnum<Status10>
{
    private Status10(string value) : base(value)
    {
    }

    public static readonly Status10 Complete = new("complete");

    public static readonly Status10 Partial = new("partial");

    public static readonly Status10 Empty = new("empty");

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
