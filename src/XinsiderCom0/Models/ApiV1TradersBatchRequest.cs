using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record ApiV1TradersBatchRequest
{
    /// <summary>
    /// Trader identities to resolve in input order.
    /// </summary>
    [JsonPropertyName("traders")]
    [MinLength(1)]
    [MaxLength(25)]
    public required IReadOnlyList<string> Traders
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Shared expand flags applied to every trader item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expand")]
    public IReadOnlyList<ExpandVariantKiupkc>? Expand { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiV1TradersBatchRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Traders.ValueEquals(other.Traders)
            && Expand.ValueEquals(other.Expand)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Traders);
        hash.AddValue(Expand);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
