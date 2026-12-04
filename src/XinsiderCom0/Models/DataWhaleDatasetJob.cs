using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record DataWhaleDatasetJob
{
    [JsonPropertyName("job_id")]
    public required long JobId { get; init; }

    /// <summary>
    /// queued: waiting for a worker. A running job reads queued again, with error saying why, when its worker restarts for a deploy (the next worker claims it within seconds) or stops without handing it back (requeued within a minute of its 30-minute lease lapsing); it starts again from the beginning. running: the worker is streaming rows. reconcile_required: the upload finished but the storage completion answer was lost; the reconciler reads the object back within a minute, retries a failed readback an hour later, and moves the job to ready or failed, and expires_at bounds the wait. ready: downloadable until expires_at. failed: terminal; error says why; submit a new export. expired: the retention window passed; the file is retired, the download route answers 410, submit a new export. cancel_requested: the owner cancelled a running job (POST /api/v1/trader/{address}/export/cancel); the worker stops at its next safe point and the job reads cancelled. cancelled: terminal; the owner cancelled the job and no file was published; submit a new export. A job that has not reached ready by expires_at reads failed with error 'export expired before completion'. failed, cancelled and expired rows stay readable for 48 hours, then the job answers 404.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusData Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("format")]
    public string Format { get; } = "ndjson";

    [JsonPropertyName("total_trades")]
    public required long? TotalTrades { get; init; }

    [JsonPropertyName("processed_trades")]
    public required long? ProcessedTrades { get; init; }

    [JsonPropertyName("file_size")]
    public required long? FileSize { get; init; }

    [JsonPropertyName("error")]
    public required string? Error { get; init; }

    /// <summary>
    /// True when status never changes again (ready, failed, expired, cancelled). Stop polling.
    /// </summary>
    [JsonPropertyName("terminal")]
    public required bool Terminal { get; init; }

    /// <summary>
    /// What to do next: poll the status route after poll_after_s, follow the download route, or submit a new export. Published beside status so a status value added later does not strand a client.
    /// </summary>
    [JsonPropertyName("next_action")]
    public required NextAction NextAction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Seconds to wait before polling again. Absent when terminal. 5 while queued, running or cancel_requested; 300 while reconcile_required, the cadence that state can change at.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("poll_after_s")]
    public int? PollAfterS { get; init; }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// When the worker last claimed the job; null while queued.
    /// </summary>
    [JsonPropertyName("started_at")]
    public required DateTimeOffset? StartedAt { get; init; }

    /// <summary>
    /// When the file became downloadable. null before ready, and on jobs finalized before this field existed.
    /// </summary>
    [JsonPropertyName("ready_at")]
    public required DateTimeOffset? ReadyAt { get; init; }

    [JsonPropertyName("failed_at")]
    public required DateTimeOffset? FailedAt { get; init; }

    /// <summary>
    /// The retention window: 24 hours from submit. A ready file downloads until this instant; a job that has not reached ready by it fails. A reused job (200 on submit) keeps its original window.
    /// </summary>
    [JsonPropertyName("expires_at")]
    public required DateTimeOffset ExpiresAt { get; init; }

    /// <summary>
    /// When the job became expired; null until then.
    /// </summary>
    [JsonPropertyName("expired_at")]
    public required DateTimeOffset? ExpiredAt { get; init; }

    /// <summary>
    /// Snapshot selection clock, null until the artifact is written; not provider completeness.
    /// </summary>
    [JsonPropertyName("data_as_of")]
    public required DateTimeOffset? DataAsOf { get; init; }

    /// <summary>
    /// When the owner asked to cancel the job; null otherwise. Set on every cancelled job, including one cancelled while queued. While status is cancel_requested this is the instant the worker was asked to stop.
    /// </summary>
    [JsonPropertyName("cancel_requested_at")]
    public required DateTimeOffset? CancelRequestedAt { get; init; }

    /// <summary>
    /// When the job reached cancelled; null until then.
    /// </summary>
    [JsonPropertyName("cancelled_at")]
    public required DateTimeOffset? CancelledAt { get; init; }

    /// <summary>
    /// Worker claims so far. A claim handed back when its worker restarts for a deploy is not counted, so attempt steps back by one when the job reads queued again for that reason.
    /// </summary>
    [JsonPropertyName("attempt")]
    public required int Attempt { get; init; }

    /// <summary>
    /// The job fails when attempt reaches this.
    /// </summary>
    [JsonPropertyName("max_attempts")]
    public required int MaxAttempts { get; init; }

    /// <summary>
    /// Present only while status is ready: the stored object's identity, so a client can check the download it receives.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("artifact")]
    public ArtifactData? Artifact { get; init; }

    /// <summary>
    /// Normalized immutable request; [from, to), maximum 31 days; min_size rounded to cents like durable replay.
    /// </summary>
    [JsonPropertyName("filters")]
    public required WhaleDatasetFilters Filters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
