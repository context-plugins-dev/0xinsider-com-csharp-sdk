using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.AnyOf;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record ComboLeg
{
    [JsonPropertyName("leg_index")]
    public required long LegIndex { get; init; }

    [JsonPropertyName("outcome_index")]
    public required long OutcomeIndex { get; init; }

    [JsonPropertyName("module_id")]
    public required long ModuleId { get; init; }

    [JsonPropertyName("state")]
    public required State State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("market")]
    public required Market0XinsiderComAccountApi Market
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
