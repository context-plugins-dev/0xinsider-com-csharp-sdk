using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record CounterpartyMatchBreakdown
{
    [JsonPropertyName("match_type")]
    public required MatchType MatchType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("maker_fill_count")]
    public required int MakerFillCount { get; init; }

    /// <summary>
    /// Exact decimal shares.
    /// </summary>
    [JsonPropertyName("filled_shares")]
    public required string FilledShares
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
