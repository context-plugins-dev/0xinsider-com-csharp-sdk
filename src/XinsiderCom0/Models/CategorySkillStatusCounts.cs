using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Models;

public record CategorySkillStatusCounts
{
    [JsonPropertyName("live")]
    [Minimum(0)]
    public required int Live { get; init; }

    [JsonPropertyName("insufficient")]
    [Minimum(0)]
    public required int Insufficient { get; init; }

    [JsonPropertyName("stale")]
    [Minimum(0)]
    public required int Stale { get; init; }

    [JsonPropertyName("unknown")]
    [Minimum(0)]
    public required int Unknown { get; init; }

    [JsonPropertyName("degraded")]
    [Minimum(0)]
    public required int Degraded { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
