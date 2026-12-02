using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record Freshness
{
    [JsonPropertyName("enrichment_status")]
    public required EnrichmentStatus EnrichmentStatus { get; init; }

    [JsonPropertyName("price_status")]
    public required PriceStatus PriceStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
