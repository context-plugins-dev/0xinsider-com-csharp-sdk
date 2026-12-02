using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Models;

public record ApiV1DatasetsWhaleTradesRequest
{
    [JsonPropertyName("from")]
    public required DateTimeOffset From { get; init; }

    [JsonPropertyName("to")]
    public required DateTimeOffset To { get; init; }

    /// <summary>
    /// Raw provider condition id or mkt_-prefixed id.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("condition_id")]
    public string? ConditionId { get; init; }

    /// <summary>
    /// USD minimum, normalized to cents like replay.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("min_size")]
    [Minimum(0.0)]
    [Maximum(1000000000000000.0)]
    public double? MinSize { get; init; }
}
