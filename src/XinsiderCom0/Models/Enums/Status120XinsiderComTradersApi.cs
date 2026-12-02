using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// queued: waiting for a worker. A running job reads queued again, with error saying why, when its worker restarts for a deploy (the next worker claims it within seconds) or stops without handing it back (requeued within a minute of its 30-minute lease lapsing); it starts again from the beginning. running: the worker is streaming rows. reconcile_required: the upload finished but the storage completion answer was lost; the reconciler reads the object back within a minute, retries a failed readback an hour later, and moves the job to ready or failed, and expires_at bounds the wait. ready: downloadable until expires_at. failed: terminal; error says why; submit a new export. expired: the retention window passed; the file is retired, the download route answers 410, submit a new export. cancel_requested: the owner cancelled a running job (POST /api/v1/trader/{address}/export/cancel); the worker stops at its next safe point and the job reads cancelled. cancelled: terminal; the owner cancelled the job and no file was published; submit a new export. A job that has not reached ready by expires_at reads failed with error 'export expired before completion'. failed, cancelled and expired rows stay readable for 48 hours, then the job answers 404.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status120XinsiderComTradersApi>))]
public sealed record Status120XinsiderComTradersApi : OpenStringEnum<Status120XinsiderComTradersApi>
{
    private Status120XinsiderComTradersApi(string value) : base(value)
    {
    }

    public static readonly Status120XinsiderComTradersApi Queued = new("queued");

    public static readonly Status120XinsiderComTradersApi Running = new("running");

    public static readonly Status120XinsiderComTradersApi Ready = new("ready");

    public static readonly Status120XinsiderComTradersApi Failed = new("failed");

    public static readonly Status120XinsiderComTradersApi ReconcileRequired = new("reconcile_required");

    public static readonly Status120XinsiderComTradersApi Expired = new("expired");

    public static readonly Status120XinsiderComTradersApi CancelRequested = new("cancel_requested");

    public static readonly Status120XinsiderComTradersApi Cancelled = new("cancelled");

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
