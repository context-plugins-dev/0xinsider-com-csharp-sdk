using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ComboLifecycleStats
{
    [JsonPropertyName("splits")]
    public required long Splits { get; init; }

    [JsonPropertyName("merges")]
    public required long Merges { get; init; }

    [JsonPropertyName("redeems")]
    public required long Redeems { get; init; }

    [JsonPropertyName("compresses")]
    public required long Compresses { get; init; }

    /// <summary>
    /// Exact decimal string from the stored chain or SQL value; preserve precision until display.
    /// </summary>
    [JsonPropertyName("split_usdc")]
    public required string SplitUsdc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exact decimal string from the stored chain or SQL value; preserve precision until display.
    /// </summary>
    [JsonPropertyName("merge_usdc")]
    public required string MergeUsdc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exact decimal string from the stored chain or SQL value; preserve precision until display.
    /// </summary>
    [JsonPropertyName("redeemed_shares")]
    public required string RedeemedShares
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exact decimal string from the stored chain or SQL value; preserve precision until display.
    /// </summary>
    [JsonPropertyName("redeemed_usdc")]
    public required string RedeemedUsdc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exact decimal string from the stored chain or SQL value; preserve precision until display.
    /// </summary>
    [JsonPropertyName("compressed_usdc")]
    public required string CompressedUsdc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("last_event_at")]
    public required DateTimeOffset LastEventAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
