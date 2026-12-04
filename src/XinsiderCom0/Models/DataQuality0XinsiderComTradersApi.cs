using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Compact data age and coverage for a response body, always present on the operations that publish it. Read status and as_of to decide whether to use the body at all, and field_groups to see which part is weak. Everything here comes from stored observation clocks, so a cached body reports the same ages a freshly computed one does: meta.cached and meta.cache_age_s stay the only transport-time facts and neither makes this block newer. The per-field audit object is still available through expand=trust; this is the default summary of the same question.
/// </summary>
public record DataQuality0XinsiderComTradersApi
{
    /// <summary>
    /// fresh when every group is fresh, unavailable when every group is unavailable, and partial in every other case.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusDataQuality Status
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

    public virtual bool Equals(DataQuality0XinsiderComTradersApi? other)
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
