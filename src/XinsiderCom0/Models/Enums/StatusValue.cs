using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusValue>))]
public sealed record StatusValue : OpenStringEnum<StatusValue>
{
    private StatusValue(string value) : base(value)
    {
    }

    public static readonly StatusValue Queued = new("queued");

    public static readonly StatusValue Running = new("running");

    public static readonly StatusValue Ready = new("ready");

    public static readonly StatusValue Failed = new("failed");

    public static readonly StatusValue ReconcileRequired = new("reconcile_required");

    public static readonly StatusValue Expired = new("expired");

    public static readonly StatusValue CancelRequested = new("cancel_requested");

    public static readonly StatusValue Cancelled = new("cancelled");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onRunning,
        Func<TResult> onReady,
        Func<TResult> onFailed,
        Func<TResult> onReconcileRequired,
        Func<TResult> onExpired,
        Func<TResult> onCancelRequested,
        Func<TResult> onCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == Running => onRunning(),
            _ when this == Ready => onReady(),
            _ when this == Failed => onFailed(),
            _ when this == ReconcileRequired => onReconcileRequired(),
            _ when this == Expired => onExpired(),
            _ when this == CancelRequested => onCancelRequested(),
            _ when this == Cancelled => onCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued,
        Action onRunning,
        Action onReady,
        Action onFailed,
        Action onReconcileRequired,
        Action onExpired,
        Action onCancelRequested,
        Action onCancelled,
        Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == Running) onRunning();
        else if (this == Ready) onReady();
        else if (this == Failed) onFailed();
        else if (this == ReconcileRequired) onReconcileRequired();
        else if (this == Expired) onExpired();
        else if (this == CancelRequested) onCancelRequested();
        else if (this == Cancelled) onCancelled();
        else otherwise(Value);
    }
}
