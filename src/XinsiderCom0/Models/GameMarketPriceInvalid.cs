using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// The provider moneyline pair is invalid; no numeric pair is invented.
/// </summary>
public record GameMarketPriceInvalid
{
    [JsonPropertyName("state")]
    public string State { get; } = "invalid";

    [JsonPropertyName("reason")]
    public required ReasonGameMarketPriceInvalid Reason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether competitor A is the provider YES leg.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("competitor_a_is_yes")]
    public bool? CompetitorAIsYes { get; init; }

    /// <summary>
    /// The provider competitor id when identity is available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("competitor_a_provider_id")]
    public long? CompetitorAProviderId { get; init; }

    /// <summary>
    /// The provider competitor id when identity is available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("competitor_b_provider_id")]
    public long? CompetitorBProviderId { get; init; }

    /// <summary>
    /// How the existing sports-board writer bound prices to competitors.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("binding_provenance")]
    public GameMarketPriceBindingProvenance? BindingProvenance { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
