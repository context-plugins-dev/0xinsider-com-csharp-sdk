using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record EdgeHunterPrice
{
    /// <summary>
    /// Provider probability as a decimal string. Keep its precision until display.
    /// </summary>
    [JsonPropertyName("price")]
    public required string Price
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("basis")]
    public required Basis Basis
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Source observation clock in epoch milliseconds, represented as a string.
    /// </summary>
    [JsonPropertyName("ts")]
    public required string Ts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Backend validation clock in epoch milliseconds. Omitted when no current-source validation is available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validated_at")]
    public string? ValidatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
