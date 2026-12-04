using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;
using XinsiderCom0.Models.OneOf;

namespace XinsiderCom0.Models;

/// <summary>
/// Provider-owned moneyline state with the observation clock that can be compared with game freshness.
/// </summary>
public record GameMarketPrices
{
    [JsonPropertyName("provider")]
    public required GameMarketProviderPrices Provider
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Board cache vintage for Gamma or the older CLOB leg clock. Null when no reliable clock is available; never a Gamma-authored timestamp.
    /// </summary>
    [JsonPropertyName("observed_at")]
    public required DateTimeOffset? ObservedAt { get; init; }

    /// <summary>
    /// The clock used for observed_at. board_snapshot is this service’s cache observation, not a provider source timestamp.
    /// </summary>
    [JsonPropertyName("observation_source")]
    public required ObservationSource ObservationSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
