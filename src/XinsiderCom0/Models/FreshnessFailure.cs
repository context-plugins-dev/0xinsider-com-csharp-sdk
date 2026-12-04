using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record FreshnessFailure
{
    /// <summary>
    /// The caller's requested whole-response freshness ceiling in seconds.
    /// </summary>
    [JsonPropertyName("max_age_s")]
    [Minimum(0)]
    public required long MaxAgeS { get; init; }

    /// <summary>
    /// Age in seconds of the oldest stored data_quality.as_of clock, when one is available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actual_age_s")]
    [Minimum(0)]
    public long? ActualAgeS { get; init; }

    /// <summary>
    /// The oldest stored data-quality clock used to calculate actual_age_s, when one is available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("as_of")]
    public DateTimeOffset? AsOf { get; init; }

    /// <summary>
    /// The trader body's whole-response data-quality status. Only fresh can satisfy max_age_s.
    /// </summary>
    [JsonPropertyName("data_quality_status")]
    public required DataQualityStatus DataQualityStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
