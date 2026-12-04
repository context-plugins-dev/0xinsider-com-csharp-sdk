using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Per-sport accountable funnel for the full observation snapshot, returned on every page.
/// </summary>
public record EdgeHunterFunnelReport
{
    [JsonPropertyName("sports")]
    public required IReadOnlyList<EdgeHunterSportFunnelReport> Sports
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EdgeHunterFunnelReport? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Sports.ValueEquals(other.Sports)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Sports);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
