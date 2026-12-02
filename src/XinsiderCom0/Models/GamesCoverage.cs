using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// What this deployment covers, published with every page so a client never has to guess whether an empty list means no games or no coverage.
/// </summary>
public record GamesCoverage
{
    /// <summary>
    /// Canonical sport buckets served, sorted.
    /// </summary>
    [JsonPropertyName("sports")]
    public required IReadOnlyList<string> Sports { get; init; }

    /// <summary>
    /// League tags served, sorted. EuroLeague is euroleague under the Basketball sport bucket.
    /// </summary>
    [JsonPropertyName("leagues")]
    public required IReadOnlyList<string> Leagues { get; init; }

    /// <summary>
    /// Scopes whose source half was unavailable for this read, as &lt;sport&gt;:&lt;half&gt;. Empty means every scope answered.
    /// </summary>
    [JsonPropertyName("sources_unavailable")]
    public required IReadOnlyList<string> SourcesUnavailable { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
