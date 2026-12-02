using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1EventsFeedSinceResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "event_replay";

    [JsonPropertyName("data")]
    public required IReadOnlyList<EventReplayEvent> Data { get; init; }

    [JsonPropertyName("has_more")]
    public required bool HasMore { get; init; }

    [JsonPropertyName("next_cursor")]
    public required string NextCursor { get; init; }

    [JsonPropertyName("meta")]
    public required EventReplayMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
