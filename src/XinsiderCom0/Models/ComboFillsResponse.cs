using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record ComboFillsResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "list";

    [JsonPropertyName("data")]
    public required IReadOnlyList<ComboFill> Data { get; init; }

    [JsonPropertyName("sort")]
    public required Sort Sort { get; init; }

    [JsonPropertyName("window")]
    public required Window Window { get; init; }

    [JsonPropertyName("limit")]
    public required long Limit { get; init; }

    [JsonPropertyName("coverage")]
    public required ComboCoverage Coverage { get; init; }

    /// <summary>
    /// A continuation is available based on page fullness. Its next page may be empty.
    /// </summary>
    [JsonPropertyName("has_more")]
    public required bool HasMore { get; init; }

    /// <summary>
    /// Exclusive block_number:log_index continuation for recent ordering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }

    /// <summary>
    /// Continuation offset for largest or payout ordering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_offset")]
    public long? NextOffset { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    /// <summary>
    /// Not computed for combo fill pages; omitted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total")]
    public int? Total { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
