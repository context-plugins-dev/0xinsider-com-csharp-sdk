using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// <c>large_positions_updated</c> data: one large-positions refresh finished.
/// </summary>
public record LargePositionsUpdatedData
{
    /// <summary>
    /// Positions the refresh published.
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
