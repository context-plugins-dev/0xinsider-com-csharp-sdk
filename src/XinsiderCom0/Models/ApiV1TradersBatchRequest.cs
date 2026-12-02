using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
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
    public required IReadOnlyList<string> Traders { get; init; }

    /// <summary>
    /// Shared expand flags applied to every trader item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expand")]
    public IReadOnlyList<Expand10XinsiderComTradersApi>? Expand { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
