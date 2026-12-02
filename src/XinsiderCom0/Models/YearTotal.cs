using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record YearTotal
{
    [JsonPropertyName("year")]
    public required int Year { get; init; }

    [JsonPropertyName("pnl")]
    public required double Pnl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
