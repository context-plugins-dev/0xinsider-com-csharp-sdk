using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// One competitor-bound provider moneyline price. No YES/NO inference is required.
/// </summary>
public record GameMarketPriceCompetitor
{
    /// <summary>
    /// The provider competitor id when identity is available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provider_id")]
    public long? ProviderId { get; init; }

    /// <summary>
    /// The provider competitor label.
    /// </summary>
    [JsonPropertyName("label")]
    public required string Label
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Unrounded provider price in [0, 1].
    /// </summary>
    [JsonPropertyName("price")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public required double Price { get; init; }

    /// <summary>
    /// Which provider price observation supplies this leg.
    /// </summary>
    [JsonPropertyName("price_provenance")]
    public required PriceProvenance PriceProvenance
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
