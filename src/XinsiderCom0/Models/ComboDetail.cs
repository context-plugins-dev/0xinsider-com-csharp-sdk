using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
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
    public required Combo Combo
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("fills")]
    [MaxLength(100)]
    public required IReadOnlyList<ComboFill> Fills
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("lifecycle")]
    public required Lifecycle Lifecycle
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("coverage")]
    public required ComboCoverage Coverage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ComboDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Access.ValueEquals(other.Access)
            && Combo.ValueEquals(other.Combo)
            && Fills.ValueEquals(other.Fills)
            && Lifecycle.ValueEquals(other.Lifecycle)
            && Coverage.ValueEquals(other.Coverage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Access);
        hash.AddValue(Combo);
        hash.AddValue(Fills);
        hash.AddValue(Lifecycle);
        hash.AddValue(Coverage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
