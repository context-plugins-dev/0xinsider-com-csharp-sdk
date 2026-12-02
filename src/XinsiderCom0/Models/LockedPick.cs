using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Models;

public record LockedPick
{
    [JsonPropertyName("pick_rank")]
    [Minimum(1)]
    [Maximum(30)]
    public required int PickRank { get; init; }

    [JsonPropertyName("required_tier")]
    public string RequiredTier { get; } = "max";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
