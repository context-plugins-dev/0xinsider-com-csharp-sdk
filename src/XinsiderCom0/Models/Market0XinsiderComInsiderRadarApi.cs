using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record Market0XinsiderComInsiderRadarApi
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("condition_id")]
    public required string ConditionId { get; init; }

    /// <summary>
    /// Canonical market question when available.
    /// </summary>
    [JsonPropertyName("title")]
    public required string? Title { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
