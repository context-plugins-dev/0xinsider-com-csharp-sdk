using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// One provider outcome in fixed YES/NO order, including its frozen token identity and independently observed quote. Null current_price means no verified current quote is available.
/// </summary>
public record EdgeHunterOutcome
{
    [JsonPropertyName("index")]
    public required IndexEnum Index
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("label")]
    public required string? Label { get; init; }

    [JsonPropertyName("provider_id")]
    public required long? ProviderId { get; init; }

    /// <summary>
    /// Frozen provider CLOB token ID for this exact outcome in YES/NO order. Null when unavailable; not a participant identity.
    /// </summary>
    [JsonPropertyName("token_id")]
    public required string? TokenId { get; init; }

    [JsonPropertyName("current_price")]
    public required EdgeHunterPrice? CurrentPrice { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
