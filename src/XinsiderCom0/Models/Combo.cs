using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.AnyOf;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record Combo
{
    /// <summary>
    /// Combo identifier: 0x followed by 62 lowercase hex characters. This differs from a binary market condition ID.
    /// </summary>
    [JsonPropertyName("condition_id")]
    [RegularExpression("^0x[0-9a-f]{62}$")]
    public required string ConditionId { get; init; }

    [JsonPropertyName("leg_count")]
    public required long? LegCount { get; init; }

    [JsonPropertyName("prepared_at")]
    public required DateTimeOffset? PreparedAt { get; init; }

    /// <summary>
    /// Whether the preparation event has been indexed.
    /// </summary>
    [JsonPropertyName("legs_known")]
    public required bool LegsKnown { get; init; }

    [JsonPropertyName("legs")]
    public required IReadOnlyList<ComboLeg> Legs { get; init; }

    [JsonPropertyName("window")]
    public required Window1 Window { get; init; }

    [JsonPropertyName("totals")]
    public required Totals Totals { get; init; }

    /// <summary>
    /// Result of the YES conjunction, independent of the wallet side or its P&amp;L.
    /// </summary>
    [JsonPropertyName("status")]
    public required Status Status { get; init; }

    /// <summary>
    /// Reason the conjunction result cannot be verified, when unknown.
    /// </summary>
    [JsonPropertyName("status_reason")]
    public required string? StatusReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
