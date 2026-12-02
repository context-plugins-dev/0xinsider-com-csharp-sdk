using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status0XinsiderComMarketsApi>))]
public sealed record Status0XinsiderComMarketsApi : OpenStringEnum<Status0XinsiderComMarketsApi>
{
    private Status0XinsiderComMarketsApi(string value) : base(value)
    {
    }

    public static readonly Status0XinsiderComMarketsApi Complete = new("complete");

    public static readonly Status0XinsiderComMarketsApi Partial = new("partial");

    public static readonly Status0XinsiderComMarketsApi NotComputed = new("not_computed");

    public static readonly Status0XinsiderComMarketsApi NotApplicable = new("not_applicable");

    public static readonly Status0XinsiderComMarketsApi Unavailable = new("unavailable");

    public TResult Match<TResult>(Func<TResult> onComplete,
        Func<TResult> onPartial,
        Func<TResult> onNotComputed,
        Func<TResult> onNotApplicable,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Complete => onComplete(),
            _ when this == Partial => onPartial(),
            _ when this == NotComputed => onNotComputed(),
            _ when this == NotApplicable => onNotApplicable(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onComplete,
        Action onPartial,
        Action onNotComputed,
        Action onNotApplicable,
        Action onUnavailable,
        Action<string> otherwise)
    {
        if (this == Complete) onComplete();
        else if (this == Partial) onPartial();
        else if (this == NotComputed) onNotComputed();
        else if (this == NotApplicable) onNotApplicable();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
