using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Per-sport accountable funnel for the full observation snapshot, returned on every page.
/// </summary>
public record EdgeHunterFunnelReport
{
    [JsonPropertyName("sports")]
    public required IReadOnlyList<EdgeHunterSportFunnelReport> Sports { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
