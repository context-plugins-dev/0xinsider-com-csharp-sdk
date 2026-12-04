using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Writer-backed age and coverage for this page; it is part of the representation and the ETag, while transport cache facts remain in meta.
/// </summary>
public record DataQualityApiV1PositionsResponse
{
    /// <summary>
    /// fresh when every group is fresh, unavailable when every group is unavailable, and partial in every other case.
    /// </summary>
    [JsonPropertyName("status")]
    public required Status0XinsiderComLargeTradesApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The oldest as_of among the groups that carry one: the age of the weakest clock this body rests on. Omitted when no group carries a clock.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("as_of")]
    public DateTimeOffset? AsOf { get; init; }

    /// <summary>
    /// One entry per field group. Entries may be added in later releases, so match on group rather than on position or length.
    /// </summary>
    [JsonPropertyName("field_groups")]
    public required IReadOnlyList<DataQualityGroup> FieldGroups
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataQualityApiV1PositionsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && AsOf.ValueEquals(other.AsOf)
            && FieldGroups.ValueEquals(other.FieldGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(AsOf);
        hash.AddValue(FieldGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
