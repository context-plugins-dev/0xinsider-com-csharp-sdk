using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Freshness metadata for a trust-critical value. This is separate from transport cache fields in ResponseMeta.
/// </summary>
public record TrustFreshness
{
    [JsonPropertyName("status")]
    public required StatusTrustFreshness Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("as_of")]
    public DateTimeOffset? AsOf { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max_age_s")]
    [Minimum(0)]
    public int? MaxAgeS { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
