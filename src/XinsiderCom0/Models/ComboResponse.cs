using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ComboResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "combo";

    /// <summary>
    /// One combo with its newest 100 fills and all-time lifecycle totals. Paid API callers receive full access.
    /// </summary>
    [JsonPropertyName("data")]
    public required ComboDetail Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
