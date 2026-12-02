using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<WebhookStatus>))]
public sealed record WebhookStatus : OpenStringEnum<WebhookStatus>
{
    private WebhookStatus(string value) : base(value)
    {
    }

    public static readonly WebhookStatus PendingVerification = new("pending_verification");

    public static readonly WebhookStatus Active = new("active");

    public static readonly WebhookStatus Disabled = new("disabled");

    public TResult Match<TResult>(Func<TResult> onPendingVerification,
        Func<TResult> onActive,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingVerification => onPendingVerification(),
            _ when this == Active => onActive(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingVerification, Action onActive, Action onDisabled, Action<string> otherwise)
    {
        if (this == PendingVerification) onPendingVerification();
        else if (this == Active) onActive();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
