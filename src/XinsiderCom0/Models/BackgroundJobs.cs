using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Public-safe aggregate status for expected background job successful-completion heartbeats. Does not expose Redis keys, job names, raw errors, provider payloads, wallet addresses, or condition IDs.
/// </summary>
public record BackgroundJobs
{
    [JsonPropertyName("status")]
    public required StatusBackgroundJobs Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("checked")]
    public required bool Checked { get; init; }

    [JsonPropertyName("total")]
    [Minimum(0)]
    public required int Total { get; init; }

    [JsonPropertyName("healthy")]
    [Minimum(0)]
    public required int Healthy { get; init; }

    [JsonPropertyName("stale")]
    [Minimum(0)]
    public required int Stale { get; init; }

    [JsonPropertyName("missing")]
    [Minimum(0)]
    public required int Missing { get; init; }

    [JsonPropertyName("invalid")]
    [Minimum(0)]
    public required int Invalid { get; init; }

    [JsonPropertyName("unconfigured")]
    [Minimum(0)]
    public required int Unconfigured { get; init; }

    /// <summary>
    /// Heavy-periodic jobs that are stale/missing/invalid while the heavy executor is disabled (heavy_pipeline_control.executor_mode != 'active'), so this binary does not dispatch them. Observable but expected; they never drive status to 'down' (paused &gt; 0 yields 'degraded').
    /// </summary>
    [JsonPropertyName("paused")]
    [Minimum(0)]
    public required int Paused { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
