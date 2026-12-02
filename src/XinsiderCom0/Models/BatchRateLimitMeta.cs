using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record BatchRateLimitMeta
{
    [JsonPropertyName("basis")]
    public string Basis { get; } = "batch_items_per_minute";

    /// <summary>
    /// The batch item budget per minute for the caller's plan: 2500 item units on Pro, 5000 on Max. The same number X-Batch-RateLimit-Limit reports.
    /// </summary>
    [JsonPropertyName("limit")]
    public required int Limit { get; init; }

    [JsonPropertyName("remaining")]
    public required int Remaining { get; init; }

    /// <summary>
    /// Unix timestamp when the batch item window resets.
    /// </summary>
    [JsonPropertyName("reset")]
    public required int Reset { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
