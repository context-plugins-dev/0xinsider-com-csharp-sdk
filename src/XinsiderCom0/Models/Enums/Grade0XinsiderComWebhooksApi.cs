using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// The wallet's grade when the event was published; <c>null</c> when it has none.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Grade0XinsiderComWebhooksApi>))]
public sealed record Grade0XinsiderComWebhooksApi : OpenStringEnum<Grade0XinsiderComWebhooksApi>
{
    private Grade0XinsiderComWebhooksApi(string value) : base(value)
    {
    }

    public static readonly Grade0XinsiderComWebhooksApi S = new("S");

    public static readonly Grade0XinsiderComWebhooksApi A = new("A");

    public static readonly Grade0XinsiderComWebhooksApi B = new("B");

    public static readonly Grade0XinsiderComWebhooksApi C = new("C");

    public static readonly Grade0XinsiderComWebhooksApi D = new("D");

    public static readonly Grade0XinsiderComWebhooksApi F = new("F");

    public TResult Match<TResult>(Func<TResult> onS,
        Func<TResult> onA,
        Func<TResult> onB,
        Func<TResult> onC,
        Func<TResult> onD,
        Func<TResult> onF,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == S => onS(),
            _ when this == A => onA(),
            _ when this == B => onB(),
            _ when this == C => onC(),
            _ when this == D => onD(),
            _ when this == F => onF(),
            _ => otherwise(Value)
        };

    public void Match(Action onS, Action onA, Action onB, Action onC, Action onD, Action onF, Action<string> otherwise)
    {
        if (this == S) onS();
        else if (this == A) onA();
        else if (this == B) onB();
        else if (this == C) onC();
        else if (this == D) onD();
        else if (this == F) onF();
        else otherwise(Value);
    }
}
