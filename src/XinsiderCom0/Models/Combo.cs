using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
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
    public required string ConditionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    public required IReadOnlyList<ComboLeg> Legs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("window")]
    public required WindowCombo Window
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("totals")]
    public required Totals Totals
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Result of the YES conjunction, independent of the wallet side or its P&amp;L.
    /// </summary>
    [JsonPropertyName("status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Reason the conjunction result cannot be verified, when unknown.
    /// </summary>
    [JsonPropertyName("status_reason")]
    public required string? StatusReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Combo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConditionId.ValueEquals(other.ConditionId)
            && LegCount.ValueEquals(other.LegCount)
            && PreparedAt.ValueEquals(other.PreparedAt)
            && LegsKnown.ValueEquals(other.LegsKnown)
            && Legs.ValueEquals(other.Legs)
            && Window.ValueEquals(other.Window)
            && Totals.ValueEquals(other.Totals)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConditionId);
        hash.AddValue(LegCount);
        hash.AddValue(PreparedAt);
        hash.AddValue(LegsKnown);
        hash.AddValue(Legs);
        hash.AddValue(Window);
        hash.AddValue(Totals);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
