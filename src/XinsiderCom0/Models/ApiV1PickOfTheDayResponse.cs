using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.AnyOf;

namespace XinsiderCom0.Models;

public record ApiV1PickOfTheDayResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "pick_of_the_day";

    [JsonPropertyName("data")]
    public required Data0XinsiderComPickOfTheDayApi Data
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
