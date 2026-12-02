using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1MarketHoldersResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "list";

    [JsonPropertyName("data")]
    public required IReadOnlyList<MarketHolder> Data { get; init; }

    [JsonPropertyName("has_more")]
    public required bool HasMore { get; init; }

    /// <summary>
    /// Absent on the last page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }

    /// <summary>
    /// Holders matching the request's <c>outcome</c> and <c>min_grade</c> filters across every page.
    /// </summary>
    [JsonPropertyName("total")]
    public required int Total { get; init; }

    [JsonPropertyName("market")]
    public required MarketHoldersMarket Market { get; init; }

    [JsonPropertyName("scan")]
    public required MarketHoldersScan Scan { get; init; }

    /// <summary>
    /// Roster totals BEFORE any <c>outcome</c> or <c>min_grade</c> filter, so a page always knows the whole market it was cut from.
    /// </summary>
    [JsonPropertyName("totals")]
    public required MarketHoldersTotals Totals { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
