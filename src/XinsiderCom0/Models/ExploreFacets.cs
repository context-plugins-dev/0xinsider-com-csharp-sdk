using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ExploreFacets
{
    [JsonPropertyName("categories")]
    public required IReadOnlyList<ExploreFacetValue> Categories
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("platforms")]
    public required IReadOnlyList<ExploreFacetValue> Platforms
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExploreFacets? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Categories.ValueEquals(other.Categories)
            && Platforms.ValueEquals(other.Platforms)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Categories);
        hash.AddValue(Platforms);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
