using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// complete only on a final body (snapshot.status final). partial for a live range and for a closed range whose body was read before final_after; reason says which. empty when the range has no whale activity.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status0XinsiderComReportsApi>))]
public sealed record Status0XinsiderComReportsApi : OpenStringEnum<Status0XinsiderComReportsApi>
{
    private Status0XinsiderComReportsApi(string value) : base(value)
    {
    }

    public static readonly Status0XinsiderComReportsApi Complete = new("complete");

    public static readonly Status0XinsiderComReportsApi Partial = new("partial");

    public static readonly Status0XinsiderComReportsApi Empty = new("empty");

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
