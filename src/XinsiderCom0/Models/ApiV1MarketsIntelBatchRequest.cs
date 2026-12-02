using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record ApiV1MarketsIntelBatchRequest
{
    /// <summary>
    /// Market condition IDs to resolve in input order.
    /// </summary>
    [JsonPropertyName("condition_ids")]
    [MinLength(1)]
    [MaxLength(25)]
    public required IReadOnlyList<string> ConditionIds { get; init; }

    /// <summary>
    /// Lookback window used for flow and trade-count context.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeframe")]
    public Timeframe4? Timeframe { get; init; } = Timeframe4._24H;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
