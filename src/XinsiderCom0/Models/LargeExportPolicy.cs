using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record LargeExportPolicy
{
    [JsonPropertyName("mode")]
    public string Mode { get; } = "v1_async_export";

    [JsonPropertyName("current_internal_route")]
    public required string CurrentInternalRoute
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Programmatic API-key-gated export routes (submit/status/download/cancel) and supported formats (json, ndjson, csv).
    /// </summary>
    [JsonPropertyName("v1_async")]
    public required V1Async V1Async
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("direct_streaming")]
    public required IReadOnlyDictionary<string, JsonElement> DirectStreaming
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonPropertyName("async_job")]
    public required IReadOnlyDictionary<string, JsonElement> AsyncJob
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonPropertyName("rate_limit")]
    public required IReadOnlyDictionary<string, JsonElement> RateLimit
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LargeExportPolicy? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Mode.ValueEquals(other.Mode)
            && CurrentInternalRoute.ValueEquals(other.CurrentInternalRoute)
            && V1Async.ValueEquals(other.V1Async)
            && DirectStreaming.ValueEquals(other.DirectStreaming)
            && AsyncJob.ValueEquals(other.AsyncJob)
            && RateLimit.ValueEquals(other.RateLimit)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Mode);
        hash.AddValue(CurrentInternalRoute);
        hash.AddValue(V1Async);
        hash.AddValue(DirectStreaming);
        hash.AddValue(AsyncJob);
        hash.AddValue(RateLimit);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
