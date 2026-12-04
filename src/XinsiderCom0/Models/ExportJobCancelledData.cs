using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// <c>export_job_cancelled</c> data: the owner's export stopped because its owner cancelled it.
/// </summary>
public record ExportJobCancelledData
{
    [JsonPropertyName("job_id")]
    public required int JobId { get; init; }

    [JsonPropertyName("status")]
    public string Status { get; } = "cancelled";

    [JsonPropertyName("format")]
    public required string Format
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("next_action")]
    public string NextAction { get; } = "resubmit";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
