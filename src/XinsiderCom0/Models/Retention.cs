using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Models;

public record Retention
{
    [JsonPropertyName("status")]
    public string Status { get; } = "durable_database";

    [JsonPropertyName("retained_events")]
    [Minimum(0)]
    public required int RetainedEvents { get; init; }

    [JsonPropertyName("cursor_expired")]
    public string CursorExpired { get; } = "False";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
