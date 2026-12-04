using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// What this deployment covers, published with every page so a client never has to guess whether an empty list means no games or no coverage.
/// </summary>
public record GamesCoverage
{
    /// <summary>
    /// Canonical sport buckets served, sorted.
    /// </summary>
    [JsonPropertyName("sports")]
    public required IReadOnlyList<string> Sports
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// League tags served, sorted. EuroLeague is euroleague under the Basketball sport bucket.
    /// </summary>
    [JsonPropertyName("leagues")]
    public required IReadOnlyList<string> Leagues
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Scopes whose source half was unavailable for this read, as &lt;sport&gt;:&lt;half&gt;. Empty means every scope answered.
    /// </summary>
    [JsonPropertyName("sources_unavailable")]
    public required IReadOnlyList<string> SourcesUnavailable
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GamesCoverage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Sports.ValueEquals(other.Sports)
            && Leagues.ValueEquals(other.Leagues)
            && SourcesUnavailable.ValueEquals(other.SourcesUnavailable)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Sports);
        hash.AddValue(Leagues);
        hash.AddValue(SourcesUnavailable);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
