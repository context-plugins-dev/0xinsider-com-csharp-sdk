using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record TraderGradeAt
{
    /// <summary>
    /// Prefixed trader id (trd_&lt;wallet&gt;).
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Resolved wallet address, lowercased.
    /// </summary>
    [JsonPropertyName("address")]
    public required string Address
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Requested event or decision time.
    /// </summary>
    [JsonPropertyName("as_of")]
    public required DateTimeOffset AsOf { get; init; }

    /// <summary>
    /// graded has a proven grade; ungraded is a proven null grade; unknown has no valid historical observation.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusTraderGradeAt Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Grade only when status is graded; null otherwise.
    /// </summary>
    [JsonPropertyName("grade")]
    public required GradeTraderGradeAt? Grade { get; init; }

    /// <summary>
    /// First proven visibility instant for this trader. Null when no observation exists. Earlier times remain unknown.
    /// </summary>
    [JsonPropertyName("available_from")]
    public required DateTimeOffset? AvailableFrom { get; init; }

    /// <summary>
    /// Proof row when status is graded or ungraded. Null when history is unknown.
    /// </summary>
    [JsonPropertyName("observation")]
    public required Observation? Observation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
