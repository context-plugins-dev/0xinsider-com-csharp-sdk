using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record TraderExportPnlWatermark
{
    [JsonPropertyName("source")]
    public required string Source { get; init; }

    [JsonPropertyName("coverage")]
    public required string Coverage { get; init; }

    [JsonPropertyName("revision")]
    public required long? Revision { get; init; }

    [JsonPropertyName("observed_at")]
    public required DateTimeOffset? ObservedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
