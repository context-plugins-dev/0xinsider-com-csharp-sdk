using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Programmatic API-key-gated export routes (submit/status/download/cancel) and supported formats (json, ndjson, csv).
/// </summary>
public record V1Async
{
    /// <summary>
    /// POST route template to submit an export job. fresh=true asks for a snapshot read after the submit instead of reusing a finished one.
    /// </summary>
    [JsonPropertyName("submit_route")]
    public required string SubmitRoute { get; init; }

    /// <summary>
    /// GET route template to poll job status.
    /// </summary>
    [JsonPropertyName("status_route")]
    public required string StatusRoute { get; init; }

    /// <summary>
    /// GET route template that 302-redirects to the file.
    /// </summary>
    [JsonPropertyName("download_route")]
    public required string DownloadRoute { get; init; }

    /// <summary>
    /// POST route template to cancel a queued or running job.
    /// </summary>
    [JsonPropertyName("cancel_route")]
    public required string CancelRoute { get; init; }

    /// <summary>
    /// Supported ?format= values.
    /// </summary>
    [JsonPropertyName("formats")]
    public required IReadOnlyList<Format> Formats { get; init; }

    /// <summary>
    /// Possible job status values.
    /// </summary>
    [JsonPropertyName("status_values")]
    public required IReadOnlyList<StatusValue> StatusValues { get; init; }

    /// <summary>
    /// How long a finished export is retained before expiry.
    /// </summary>
    [JsonPropertyName("retention")]
    public required string Retention { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
