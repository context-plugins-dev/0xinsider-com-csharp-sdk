using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Full Edge Hunter signals list envelope. The view literal distinguishes advanced collections, including empty pages.
/// </summary>
public record EdgeHunterSignalsResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "list";

    [JsonPropertyName("view")]
    public string View { get; } = "signals";

    [JsonPropertyName("data")]
    public required IReadOnlyList<EdgeHunterRankedSignal> Data { get; init; }

    [JsonPropertyName("has_more")]
    public required bool HasMore { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total")]
    public int? Total { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    /// <summary>
    /// Normalized axes requested with a selector or category; omitted on an unselected default read.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selection")]
    public EdgeHunterSelection1? Selection { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
