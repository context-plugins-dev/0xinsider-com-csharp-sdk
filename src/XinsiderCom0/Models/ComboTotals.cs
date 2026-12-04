using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record ComboTotals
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

    /// <summary>
    /// Exact decimal string from the stored chain or SQL value; preserve precision until display.
    /// </summary>
    [JsonPropertyName("largest_fill_usdc")]
    public required string LargestFillUsdc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("first_fill_at")]
    public required DateTimeOffset FirstFillAt { get; init; }

    [JsonPropertyName("last_fill_at")]
    public required DateTimeOffset LastFillAt { get; init; }

    /// <summary>
    /// Last taker execution normalized to YES; not a current quote.
    /// </summary>
    [JsonPropertyName("last_fill_price_yes")]
    public required string? LastFillPriceYes { get; init; }

    [JsonPropertyName("last_fill_outcome_index")]
    public required long LastFillOutcomeIndex { get; init; }

    [JsonPropertyName("last_fill_action")]
    public required LastFillAction LastFillAction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
