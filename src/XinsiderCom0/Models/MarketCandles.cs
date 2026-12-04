using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Provider-first bucketed OHLC price candles for a market's outcome tokens, derived from our stored copy of the Polymarket CLOB prices-history series (covers open and resolved markets).
/// </summary>
public record MarketCandles
{
    /// <summary>
    /// Market condition id the candles were read for.
    /// </summary>
    [JsonPropertyName("condition_id")]
    public required string ConditionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Bucketing granularity that produced these candles.
    /// </summary>
    [JsonPropertyName("resolution")]
    public required Resolution Resolution
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One entry per present provider token (YES first, then NO); empty when no tokens have been fetched yet.
    /// </summary>
    [JsonPropertyName("outcomes")]
    public required IReadOnlyList<OutcomeCandles> Outcomes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MarketCandles? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConditionId.ValueEquals(other.ConditionId)
            && Resolution.ValueEquals(other.Resolution)
            && Outcomes.ValueEquals(other.Outcomes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConditionId);
        hash.AddValue(Resolution);
        hash.AddValue(Outcomes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
