using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// One outcome token's bucketed candle series.
/// </summary>
public record OutcomeCandles
{
    /// <summary>
    /// Provider CLOB token id the candles were read for.
    /// </summary>
    [JsonPropertyName("token_id")]
    public required string TokenId { get; init; }

    /// <summary>
    /// Canonical side label.
    /// </summary>
    [JsonPropertyName("outcome")]
    public required Outcome Outcome { get; init; }

    /// <summary>
    /// OHLC candles for this outcome token, ascending by bucket start.
    /// </summary>
    [JsonPropertyName("candles")]
    public required IReadOnlyList<Candle> Candles { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
