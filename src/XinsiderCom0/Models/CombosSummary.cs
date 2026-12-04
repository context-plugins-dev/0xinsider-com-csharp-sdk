using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.AnyOf;

namespace XinsiderCom0.Models;

/// <summary>
/// Stored live combo count. Null means the first count is unavailable, never zero.
/// </summary>
public record CombosSummary
{
    [JsonPropertyName("live")]
    public required Live Live
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
