using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1AgentsRegisterResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "agent_registration";

    /// <summary>
    /// A sandbox key and the path to live access (#13959). Nothing is stored: the key cannot be listed or revoked and does not expire. Register again for a new one.
    /// </summary>
    [JsonPropertyName("data")]
    public required AgentRegistration Data { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
