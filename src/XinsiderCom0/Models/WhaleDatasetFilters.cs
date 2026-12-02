using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Models;

/// <summary>
/// Normalized immutable request; [from, to), maximum 31 days; min_size rounded to cents like durable replay.
/// </summary>
public record WhaleDatasetFilters
{
    [JsonPropertyName("from")]
    public required DateTimeOffset From { get; init; }

    [JsonPropertyName("to")]
    public required DateTimeOffset To { get; init; }

    [JsonPropertyName("condition_id")]
    public required string? ConditionId { get; init; }

    [JsonPropertyName("min_size_cents")]
    [Minimum(0)]
    public required int? MinSizeCents { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
