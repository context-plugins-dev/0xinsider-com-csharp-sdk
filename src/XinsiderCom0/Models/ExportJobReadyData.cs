using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// <c>export_job_ready</c> data: the owner's asynchronous export can be downloaded. Download authorization stays on the status and download routes.
/// </summary>
public record ExportJobReadyData
{
    [JsonPropertyName("job_id")]
    public required int JobId { get; init; }

    [JsonPropertyName("status")]
    public string Status { get; } = "ready";

    [JsonPropertyName("format")]
    public required string Format
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("next_action")]
    public string NextAction { get; } = "download";

    [JsonPropertyName("total_trades")]
    public required int? TotalTrades { get; init; }

    [JsonPropertyName("processed_trades")]
    public required int? ProcessedTrades { get; init; }

    /// <summary>
    /// Artifact size in bytes.
    /// </summary>
    [JsonPropertyName("file_size")]
    public required int? FileSize { get; init; }

    [JsonPropertyName("data_as_of")]
    public required DateTimeOffset? DataAsOf { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
