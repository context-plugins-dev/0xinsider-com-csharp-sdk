using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// queued/running are pending consent. verified means the same endpoint revision answered 2xx and activated atomically. failed/cancelled/expired are terminal and do not restart on polling or replay.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State0XinsiderComWebhooksApi>))]
public sealed record State0XinsiderComWebhooksApi : OpenStringEnum<State0XinsiderComWebhooksApi>
{
    private State0XinsiderComWebhooksApi(string value) : base(value)
    {
    }

    public static readonly State0XinsiderComWebhooksApi Queued = new("queued");

    public static readonly State0XinsiderComWebhooksApi Running = new("running");

    public static readonly State0XinsiderComWebhooksApi Verified = new("verified");

    public static readonly State0XinsiderComWebhooksApi Failed = new("failed");

    public static readonly State0XinsiderComWebhooksApi Cancelled = new("cancelled");

    public static readonly State0XinsiderComWebhooksApi Expired = new("expired");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onRunning,
        Func<TResult> onVerified,
        Func<TResult> onFailed,
        Func<TResult> onCancelled,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == Running => onRunning(),
            _ when this == Verified => onVerified(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued,
        Action onRunning,
        Action onVerified,
        Action onFailed,
        Action onCancelled,
        Action onExpired,
        Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == Running) onRunning();
        else if (this == Verified) onVerified();
        else if (this == Failed) onFailed();
        else if (this == Cancelled) onCancelled();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
