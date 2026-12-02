using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// One bucketed OHLC price candle. Prices are in provider [0, 1] units, truncated to 4 decimals at the rendering edge.
/// </summary>
public record Candle
{
    /// <summary>
    /// Bucket-start unix epoch (seconds): UTC midnight for 1d, the ISO-week Monday's UTC midnight for 1w.
    /// </summary>
    [JsonPropertyName("t")]
    public required long T { get; init; }

    /// <summary>
    /// Open price in provider [0, 1] units (first observed point in the bucket).
    /// </summary>
    [JsonPropertyName("o")]
    public required double O { get; init; }

    /// <summary>
    /// High price in provider [0, 1] units (max observed in the bucket).
    /// </summary>
    [JsonPropertyName("h")]
    public required double H { get; init; }

    /// <summary>
    /// Low price in provider [0, 1] units (min observed in the bucket).
    /// </summary>
    [JsonPropertyName("l")]
    public required double L { get; init; }

    /// <summary>
    /// Close price in provider [0, 1] units (last observed point in the bucket).
    /// </summary>
    [JsonPropertyName("c")]
    public required double C { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
