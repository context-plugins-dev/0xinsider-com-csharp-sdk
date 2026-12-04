using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record MarketSnapshot
{
    [JsonPropertyName("market")]
    public required MarketMarketSnapshot Market
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("outcomes")]
    public required IReadOnlyList<OutcomeMarketSnapshot> Outcomes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("liquidity")]
    public required Liquidity Liquidity
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sports")]
    public required Sports Sports
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("freshness")]
    public required FreshnessMarketSnapshot Freshness
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Price and spread trust metadata. Present only when expand=trust or expand[]=trust is requested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trust")]
    public MarketSnapshotTrustMarketSnapshot? Trust { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MarketSnapshot? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Market.ValueEquals(other.Market)
            && Outcomes.ValueEquals(other.Outcomes)
            && Liquidity.ValueEquals(other.Liquidity)
            && Sports.ValueEquals(other.Sports)
            && Freshness.ValueEquals(other.Freshness)
            && Trust.ValueEquals(other.Trust)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Market);
        hash.AddValue(Outcomes);
        hash.AddValue(Liquidity);
        hash.AddValue(Sports);
        hash.AddValue(Freshness);
        hash.AddValue(Trust);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
