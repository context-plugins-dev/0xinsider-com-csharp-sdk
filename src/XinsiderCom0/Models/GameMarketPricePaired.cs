using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// A validated provider moneyline pair bound to the two competitors.
/// </summary>
public record GameMarketPricePaired
{
    [JsonPropertyName("state")]
    public string State { get; } = "paired";

    /// <summary>
    /// One competitor-bound provider moneyline price. No YES/NO inference is required.
    /// </summary>
    [JsonPropertyName("competitor_a")]
    public required GameMarketPriceCompetitor CompetitorA
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One competitor-bound provider moneyline price. No YES/NO inference is required.
    /// </summary>
    [JsonPropertyName("competitor_b")]
    public required GameMarketPriceCompetitor CompetitorB
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether competitor A is the provider YES leg.
    /// </summary>
    [JsonPropertyName("competitor_a_is_yes")]
    public required bool CompetitorAIsYes { get; init; }

    /// <summary>
    /// How the existing sports-board writer bound prices to competitors.
    /// </summary>
    [JsonPropertyName("binding_provenance")]
    public required GameMarketPriceBindingProvenance BindingProvenance
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
