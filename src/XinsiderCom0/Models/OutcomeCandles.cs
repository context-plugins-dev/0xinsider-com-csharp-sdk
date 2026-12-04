using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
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
    public required string TokenId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Canonical side label.
    /// </summary>
    [JsonPropertyName("outcome")]
    public required Outcome Outcome
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// OHLC candles for this outcome token, ascending by bucket start.
    /// </summary>
    [JsonPropertyName("candles")]
    public required IReadOnlyList<Candle> Candles
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OutcomeCandles? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TokenId.ValueEquals(other.TokenId)
            && Outcome.ValueEquals(other.Outcome)
            && Candles.ValueEquals(other.Candles)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TokenId);
        hash.AddValue(Outcome);
        hash.AddValue(Candles);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
