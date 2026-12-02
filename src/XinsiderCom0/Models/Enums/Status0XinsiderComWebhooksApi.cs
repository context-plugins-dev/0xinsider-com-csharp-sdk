using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// active: the event has a firing producer callsite. dormant: advertised and subscribable, but does not yet enqueue any delivery.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status0XinsiderComWebhooksApi>))]
public sealed record Status0XinsiderComWebhooksApi : OpenStringEnum<Status0XinsiderComWebhooksApi>
{
    private Status0XinsiderComWebhooksApi(string value) : base(value)
    {
    }

    public static readonly Status0XinsiderComWebhooksApi Active = new("active");

    public static readonly Status0XinsiderComWebhooksApi Dormant = new("dormant");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onDormant, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Dormant => onDormant(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDormant, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Dormant) onDormant();
        else otherwise(Value);
    }
}
