using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// <c>export_job_expired</c> data: the owner's ready export passed retention.
/// </summary>
public record ExportJobExpiredData
{
    [JsonPropertyName("job_id")]
    public required int JobId { get; init; }

    [JsonPropertyName("status")]
    public string Status { get; } = "expired";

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
