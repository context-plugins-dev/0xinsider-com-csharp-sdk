using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.AnyOf;

namespace XinsiderCom0.Models;

/// <summary>
/// One combo with its newest 100 fills and all-time lifecycle totals. Paid API callers receive full access.
/// </summary>
public record ComboDetail
{
    [JsonPropertyName("access")]
    public string Access { get; } = "full";

    [JsonPropertyName("combo")]
    public required Combo Combo { get; init; }

    [JsonPropertyName("fills")]
    [MaxLength(100)]
    public required IReadOnlyList<ComboFill> Fills { get; init; }

    [JsonPropertyName("lifecycle")]
    public required Lifecycle Lifecycle { get; init; }

    [JsonPropertyName("coverage")]
    public required ComboCoverage Coverage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
