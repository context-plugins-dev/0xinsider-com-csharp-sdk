using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.OneOf;

namespace XinsiderCom0.Models;

public record ApiV1MarketsExploreResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "list";

    [JsonPropertyName("data")]
    public required IReadOnlyList<ExploreEntry> Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("has_more")]
    public required bool HasMore { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }

    /// <summary>
    /// Total matching visible entries after grouping. Present on the first page and omitted on cursor pages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total")]
    public int? Total { get; init; }

    [JsonPropertyName("facets")]
    public required ExploreFacets Facets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When this response body was computed. Present whenever the body came from, or was just written to, the 60s explore cache. Pair it with fresh_for_seconds to derive how much longer the body may be reused: fresh_for_seconds - age(computed_at). Excluded from the ETag validator, so a body recomputed with identical data keeps its validator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computed_at")]
    public DateTimeOffset? ComputedAt { get; init; }

    /// <summary>
    /// How long the body computed at computed_at is good for, in seconds. Deliberately not pre-subtracted: a cached body cannot carry a number that changes while it sits in the cache. Excluded from the ETag validator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fresh_for_seconds")]
    public int? FreshForSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiV1MarketsExploreResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Data.ValueEquals(other.Data)
            && HasMore.ValueEquals(other.HasMore)
            && NextCursor.ValueEquals(other.NextCursor)
            && Total.ValueEquals(other.Total)
            && Facets.ValueEquals(other.Facets)
            && Meta.ValueEquals(other.Meta)
            && ComputedAt.ValueEquals(other.ComputedAt)
            && FreshForSeconds.ValueEquals(other.FreshForSeconds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Data);
        hash.AddValue(HasMore);
        hash.AddValue(NextCursor);
        hash.AddValue(Total);
        hash.AddValue(Facets);
        hash.AddValue(Meta);
        hash.AddValue(ComputedAt);
        hash.AddValue(FreshForSeconds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
