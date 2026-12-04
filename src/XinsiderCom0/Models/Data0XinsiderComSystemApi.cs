using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record Data0XinsiderComSystemApi
{
    [JsonPropertyName("status")]
    public required Status0XinsiderComSystemApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("db")]
    public required bool Db { get; init; }

    [JsonPropertyName("cache")]
    public required bool Cache { get; init; }

    [JsonPropertyName("subsystems")]
    public required Subsystems Subsystems
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
