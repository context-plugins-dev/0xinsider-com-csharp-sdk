using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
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
    public required IReadOnlyList<string> ConditionIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Lookback window used for flow and trade-count context.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeframe")]
    public TimeframeVariantByfwzh? Timeframe { get; init; } = TimeframeVariantByfwzh._24H;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiV1MarketsIntelBatchRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConditionIds.ValueEquals(other.ConditionIds)
            && Timeframe.ValueEquals(other.Timeframe)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConditionIds);
        hash.AddValue(Timeframe);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
