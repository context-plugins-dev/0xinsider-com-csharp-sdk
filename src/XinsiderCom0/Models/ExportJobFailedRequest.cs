using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ExportJobFailedRequest
{
    /// <summary>
    /// Stable event id, identical across retries of the same logical event.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("type")]
    public string Type { get; } = "export_job_failed";

    /// <summary>
    /// When the producer recorded the event; for a trade event, the fill time. Retries resend the same body, so it is not the time of the attempt.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// <c>export_job_failed</c> data: the owner's asynchronous export reached a terminal failure.
    /// </summary>
    [JsonPropertyName("data")]
    public required ExportJobFailedData Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
