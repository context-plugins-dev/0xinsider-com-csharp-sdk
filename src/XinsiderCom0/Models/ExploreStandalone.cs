using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ExploreStandalone
{
    [JsonPropertyName("type")]
    public string Type { get; } = "standalone";

    [JsonPropertyName("market")]
    public required ExploreMarket Market
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
