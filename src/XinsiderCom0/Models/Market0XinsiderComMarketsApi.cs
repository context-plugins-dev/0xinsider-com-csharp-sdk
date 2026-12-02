using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record Market0XinsiderComMarketsApi
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("condition_id")]
    public required string ConditionId { get; init; }

    [JsonPropertyName("title")]
    public required string Title { get; init; }

    [JsonPropertyName("slug")]
    public required string? Slug { get; init; }

    [JsonPropertyName("category")]
    public required string? Category { get; init; }

    /// <summary>
    /// Provider platform. Always polymarket, or null when the row carries no stored value.
    /// </summary>
    [JsonPropertyName("platform")]
    public string Platform { get; } = "polymarket";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
