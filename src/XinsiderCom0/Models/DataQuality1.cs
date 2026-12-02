using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Writer-backed age and coverage for this page; it is part of the representation and the ETag, while transport cache facts remain in meta.
/// </summary>
public record DataQuality1
{
    /// <summary>
    /// fresh when every group is fresh, unavailable when every group is unavailable, and partial in every other case.
    /// </summary>
    [JsonPropertyName("status")]
    public required Status0XinsiderComLargeTradesApi Status { get; init; }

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
    public required IReadOnlyList<DataQualityGroup> FieldGroups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
