using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Models;

public record SuspiciousTrade
{
    /// <summary>
    /// Prefixed ID (rf_...).
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// Stored score that met the live flag threshold.
    /// </summary>
    [JsonPropertyName("suspicion_score")]
    [Minimum(60.0)]
    [Maximum(100.0)]
    public required double SuspicionScore { get; init; }

    /// <summary>
    /// The live scorer persists one threshold class.
    /// </summary>
    [JsonPropertyName("severity")]
    public string Severity { get; } = "flag";

    [JsonPropertyName("trader")]
    public required Trader0XinsiderComInsiderRadarApi Trader { get; init; }

    [JsonPropertyName("market")]
    public required Market0XinsiderComInsiderRadarApi Market { get; init; }

    [JsonPropertyName("scores")]
    public required Scores0XinsiderComInsiderRadarApi Scores { get; init; }

    /// <summary>
    /// Stored whale_alerts.suspicion_signals JSON from the scorer.
    /// </summary>
    [JsonPropertyName("evidence")]
    public required object Evidence { get; init; }

    /// <summary>
    /// Stored trade timestamp.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
