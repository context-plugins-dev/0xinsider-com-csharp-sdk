using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record Scores0XinsiderComInsiderRadarApi
{
    /// <summary>
    /// Null because the live scorer does not record this component.
    /// </summary>
    [JsonPropertyName("timing")]
    public required double? Timing { get; init; }

    /// <summary>
    /// Null because the live scorer does not record this component.
    /// </summary>
    [JsonPropertyName("edge")]
    public required double? Edge { get; init; }

    /// <summary>
    /// Numeric evidence.size when recorded; otherwise null.
    /// </summary>
    [JsonPropertyName("size")]
    public required double? Size { get; init; }

    /// <summary>
    /// Numeric evidence.fresh when recorded; otherwise null.
    /// </summary>
    [JsonPropertyName("fresh_wallet")]
    public required double? FreshWallet { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
