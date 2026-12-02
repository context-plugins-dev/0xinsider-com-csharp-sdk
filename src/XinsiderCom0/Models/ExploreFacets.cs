using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ExploreFacets
{
    [JsonPropertyName("categories")]
    public required IReadOnlyList<ExploreFacetValue> Categories { get; init; }

    [JsonPropertyName("platforms")]
    public required IReadOnlyList<ExploreFacetValue> Platforms { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
