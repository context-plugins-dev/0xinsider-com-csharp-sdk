using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// idle when no staged rotation exists, pending after prepare, and overlap after activate while both signing secrets are accepted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusWebhookSecretRotation>))]
public sealed class StatusWebhookSecretRotation : OpenStringEnum<StatusWebhookSecretRotation>
{
    private StatusWebhookSecretRotation(string value) : base(value)
    {
    }

    public static readonly StatusWebhookSecretRotation Idle = new("idle");

    public static readonly StatusWebhookSecretRotation Pending = new("pending");

    public static readonly StatusWebhookSecretRotation Overlap = new("overlap");

    public TResult Match<TResult>(Func<TResult> onIdle,
        Func<TResult> onPending,
        Func<TResult> onOverlap,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Idle => onIdle(),
            _ when this == Pending => onPending(),
            _ when this == Overlap => onOverlap(),
            _ => otherwise(Value)
        };

    public void Match(Action onIdle, Action onPending, Action onOverlap, Action<string> otherwise)
    {
        if (this == Idle) onIdle();
        else if (this == Pending) onPending();
        else if (this == Overlap) onOverlap();
        else otherwise(Value);
    }
}
