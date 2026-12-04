using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ComboWindowStats
{
    [JsonPropertyName("fills")]
    public required long Fills { get; init; }

    /// <summary>
    /// Exact decimal string from the stored chain or SQL value; preserve precision until display.
    /// </summary>
    [JsonPropertyName("volume_usdc")]
    public required string VolumeUsdc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("distinct_traders")]
    public required long DistinctTraders { get; init; }

    /// <summary>
    /// Exact decimal string from the stored chain or SQL value; preserve precision until display.
    /// </summary>
    [JsonPropertyName("largest_fill_usdc")]
    public required string LargestFillUsdc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
