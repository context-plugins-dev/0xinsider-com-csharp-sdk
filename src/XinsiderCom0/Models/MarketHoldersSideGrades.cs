using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record MarketHoldersSideGrades
{
    [JsonPropertyName("s")]
    public required int S { get; init; }

    [JsonPropertyName("a")]
    public required int A { get; init; }

    [JsonPropertyName("b")]
    public required int B { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
