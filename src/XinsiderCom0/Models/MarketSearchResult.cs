using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record MarketSearchResult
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

    /// <summary>
    /// closed once Polymarket has closed trading or the market has resolved; active otherwise. The same rule labels a market on markets/search, markets/explore and market/{condition_id}/snapshot.
    /// </summary>
    [JsonPropertyName("status")]
    public required Status3 Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
