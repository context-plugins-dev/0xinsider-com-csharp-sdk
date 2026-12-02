using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record MarketSnapshot
{
    [JsonPropertyName("market")]
    public required Market1 Market { get; init; }

    [JsonPropertyName("outcomes")]
    public required IReadOnlyList<Outcome1> Outcomes { get; init; }

    [JsonPropertyName("liquidity")]
    public required Liquidity Liquidity { get; init; }

    [JsonPropertyName("sports")]
    public required Sports Sports { get; init; }

    [JsonPropertyName("freshness")]
    public required Freshness1 Freshness { get; init; }

    /// <summary>
    /// Price and spread trust metadata. Present only when expand=trust or expand[]=trust is requested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trust")]
    public MarketSnapshotTrust1? Trust { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
