using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Sanitized last observation. Null before an observation; queued retries may retain their previous failure outcome.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Outcome0XinsiderComWebhooksApi>))]
public sealed record Outcome0XinsiderComWebhooksApi : OpenStringEnum<Outcome0XinsiderComWebhooksApi>
{
    private Outcome0XinsiderComWebhooksApi(string value) : base(value)
    {
    }

    public static readonly Outcome0XinsiderComWebhooksApi Verified = new("verified");

    public static readonly Outcome0XinsiderComWebhooksApi TargetRejected = new("target_rejected");

    public static readonly Outcome0XinsiderComWebhooksApi ChallengeTimeout = new("challenge_timeout");

    public static readonly Outcome0XinsiderComWebhooksApi TransportFailed = new("transport_failed");

    public static readonly Outcome0XinsiderComWebhooksApi ReceiverRejected = new("receiver_rejected");

    public static readonly Outcome0XinsiderComWebhooksApi TokenExpired = new("token_expired");

    public static readonly Outcome0XinsiderComWebhooksApi EndpointChanged = new("endpoint_changed");

    public static readonly Outcome0XinsiderComWebhooksApi OwnerRevoked = new("owner_revoked");

    public static readonly Outcome0XinsiderComWebhooksApi AttemptsExhausted = new("attempts_exhausted");

    public static readonly Outcome0XinsiderComWebhooksApi InternalError = new("internal_error");

    public TResult Match<TResult>(Func<TResult> onVerified,
        Func<TResult> onTargetRejected,
        Func<TResult> onChallengeTimeout,
        Func<TResult> onTransportFailed,
        Func<TResult> onReceiverRejected,
        Func<TResult> onTokenExpired,
        Func<TResult> onEndpointChanged,
        Func<TResult> onOwnerRevoked,
        Func<TResult> onAttemptsExhausted,
        Func<TResult> onInternalError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Verified => onVerified(),
            _ when this == TargetRejected => onTargetRejected(),
            _ when this == ChallengeTimeout => onChallengeTimeout(),
            _ when this == TransportFailed => onTransportFailed(),
            _ when this == ReceiverRejected => onReceiverRejected(),
            _ when this == TokenExpired => onTokenExpired(),
            _ when this == EndpointChanged => onEndpointChanged(),
            _ when this == OwnerRevoked => onOwnerRevoked(),
            _ when this == AttemptsExhausted => onAttemptsExhausted(),
            _ when this == InternalError => onInternalError(),
            _ => otherwise(Value)
        };

    public void Match(Action onVerified,
        Action onTargetRejected,
        Action onChallengeTimeout,
        Action onTransportFailed,
        Action onReceiverRejected,
        Action onTokenExpired,
        Action onEndpointChanged,
        Action onOwnerRevoked,
        Action onAttemptsExhausted,
        Action onInternalError,
        Action<string> otherwise)
    {
        if (this == Verified) onVerified();
        else if (this == TargetRejected) onTargetRejected();
        else if (this == ChallengeTimeout) onChallengeTimeout();
        else if (this == TransportFailed) onTransportFailed();
        else if (this == ReceiverRejected) onReceiverRejected();
        else if (this == TokenExpired) onTokenExpired();
        else if (this == EndpointChanged) onEndpointChanged();
        else if (this == OwnerRevoked) onOwnerRevoked();
        else if (this == AttemptsExhausted) onAttemptsExhausted();
        else if (this == InternalError) onInternalError();
        else otherwise(Value);
    }
}
