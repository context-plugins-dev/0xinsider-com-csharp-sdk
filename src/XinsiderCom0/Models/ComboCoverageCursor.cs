using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ComboCoverageCursor
{
    /// <summary>
    /// Indexed contract.
    /// </summary>
    [JsonPropertyName("contract")]
    public required string Contract { get; init; }

    [JsonPropertyName("last_block")]
    public required long LastBlock { get; init; }

    [JsonPropertyName("seed_block")]
    public required long SeedBlock { get; init; }

    [JsonPropertyName("seed_origin")]
    public required string SeedOrigin { get; init; }

    [JsonPropertyName("chain_finalized_block")]
    public required long? ChainFinalizedBlock { get; init; }

    [JsonPropertyName("lag_blocks")]
    public required long? LagBlocks { get; init; }

    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
