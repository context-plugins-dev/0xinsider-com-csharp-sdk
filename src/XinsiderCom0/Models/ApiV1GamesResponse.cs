using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1GamesResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "list";

    [JsonPropertyName("data")]
    public required IReadOnlyList<Game> Data { get; init; }

    [JsonPropertyName("has_more")]
    public required bool HasMore { get; init; }

    /// <summary>
    /// Pass as cursor for the next page. Present only when has_more is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }

    /// <summary>
    /// When this read assembled the catalog. Per-source vintage is on each game's freshness.
    /// </summary>
    [JsonPropertyName("as_of")]
    public required DateTimeOffset AsOf { get; init; }

    /// <summary>
    /// What this deployment covers, published with every page so a client never has to guess whether an empty list means no games or no coverage.
    /// </summary>
    [JsonPropertyName("coverage")]
    public required GamesCoverage Coverage { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
