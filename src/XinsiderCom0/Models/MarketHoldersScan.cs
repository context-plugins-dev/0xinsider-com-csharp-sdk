using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record MarketHoldersScan
{
    /// <summary>
    /// <c>cached</c>: the shared holder snapshot, at most 180 s old at compute time. <c>live</c>: the provider answered a fresh complete walk for this compute.
    /// </summary>
    [JsonPropertyName("source")]
    public required Source0XinsiderComMarketsApi Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Always true on a served roster. An incomplete or unstable scan is a 503, never a partial list.
    /// </summary>
    [JsonPropertyName("complete")]
    public required bool Complete { get; init; }

    /// <summary>
    /// When the provider walk that produced the holder population finished.
    /// </summary>
    [JsonPropertyName("fetched_at")]
    public required DateTimeOffset? FetchedAt { get; init; }

    /// <summary>
    /// Every distinct wallet the complete walk saw with open shares, graded or not. The roster lists the graded S/A/B subset.
    /// </summary>
    [JsonPropertyName("wallet_count")]
    public required int WalletCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
