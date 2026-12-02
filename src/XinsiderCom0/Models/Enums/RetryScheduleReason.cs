using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Why next_attempt_at was scheduled: receiver_retry_after for an accepted Retry-After on a 408, 429, or 5xx response; transient_failure for a network or ordinary transient retry; permanent_or_auth_failure for another non-2xx response; manual_redelivery or configuration_changed for those queue actions. null while an attempt is in flight or once the delivery is terminal.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RetryScheduleReason>))]
public sealed record RetryScheduleReason : OpenStringEnum<RetryScheduleReason>
{
    private RetryScheduleReason(string value) : base(value)
    {
    }

    public static readonly RetryScheduleReason ReceiverRetryAfter = new("receiver_retry_after");

    public static readonly RetryScheduleReason TransientFailure = new("transient_failure");

    public static readonly RetryScheduleReason PermanentOrAuthFailure = new("permanent_or_auth_failure");

    public static readonly RetryScheduleReason ManualRedelivery = new("manual_redelivery");

    public static readonly RetryScheduleReason ConfigurationChanged = new("configuration_changed");

    public TResult Match<TResult>(Func<TResult> onReceiverRetryAfter,
        Func<TResult> onTransientFailure,
        Func<TResult> onPermanentOrAuthFailure,
        Func<TResult> onManualRedelivery,
        Func<TResult> onConfigurationChanged,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ReceiverRetryAfter => onReceiverRetryAfter(),
            _ when this == TransientFailure => onTransientFailure(),
            _ when this == PermanentOrAuthFailure => onPermanentOrAuthFailure(),
            _ when this == ManualRedelivery => onManualRedelivery(),
            _ when this == ConfigurationChanged => onConfigurationChanged(),
            _ => otherwise(Value)
        };

    public void Match(Action onReceiverRetryAfter,
        Action onTransientFailure,
        Action onPermanentOrAuthFailure,
        Action onManualRedelivery,
        Action onConfigurationChanged,
        Action<string> otherwise)
    {
        if (this == ReceiverRetryAfter) onReceiverRetryAfter();
        else if (this == TransientFailure) onTransientFailure();
        else if (this == PermanentOrAuthFailure) onPermanentOrAuthFailure();
        else if (this == ManualRedelivery) onManualRedelivery();
        else if (this == ConfigurationChanged) onConfigurationChanged();
        else otherwise(Value);
    }
}
