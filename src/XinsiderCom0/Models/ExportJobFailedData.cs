using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// <c>export_job_failed</c> data: the owner's asynchronous export reached a terminal failure.
/// </summary>
public record ExportJobFailedData
{
    [JsonPropertyName("job_id")]
    public required int JobId { get; init; }

    [JsonPropertyName("status")]
    public string Status { get; } = "failed";

    [JsonPropertyName("format")]
    public required string Format
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("next_action")]
    public string NextAction { get; } = "resubmit";

    [JsonPropertyName("failure_reason")]
    public required string FailureReason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
