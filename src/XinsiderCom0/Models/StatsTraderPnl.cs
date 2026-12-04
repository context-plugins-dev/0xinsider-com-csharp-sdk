using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Pre-derived period stats. Present unless the request's <c>sections</c> excluded it. Always the published all/90d/30d/7d windows over the full stored history; <c>from</c>/<c>to</c> never recompute them over the request's range.
/// </summary>
public record StatsTraderPnl
{
    [JsonPropertyName("all")]
    public required All All
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("d90")]
    public required D7 D90
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("d30")]
    public required D7 D30
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("d7")]
    public required D7 D7
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
