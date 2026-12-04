using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record Completeness0XinsiderComLargeTradesApi
{
    [JsonPropertyName("status")]
    public string Status { get; } = "best_effort";

    /// <summary>
    /// Explains that local replay completeness can vary by market and time window.
    /// </summary>
    [JsonPropertyName("reason")]
    public required string Reason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
