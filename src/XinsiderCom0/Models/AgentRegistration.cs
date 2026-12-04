using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// A sandbox key and the path to live access (#13959). Nothing is stored: the key cannot be listed or revoked and does not expire. Register again for a new one.
/// </summary>
public record AgentRegistration
{
    /// <summary>
    /// The sandbox key. Send it as Authorization: Bearer &lt;api_key&gt; to the sandbox. The last 8 hex characters are a checksum (the first 4 bytes of SHA-256 over the rest of the key), so the sandbox can tell a mistyped key from a real one. It is not a secret and unlocks no production data.
    /// </summary>
    [JsonPropertyName("api_key")]
    [RegularExpression("^oxi_sk_test_[0-9a-f]{64}$")]
    public required string ApiKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Always false: this key never reaches live data.
    /// </summary>
    [JsonPropertyName("livemode")]
    public bool Livemode { get; } = false;

    [JsonPropertyName("environment")]
    public string Environment { get; } = "sandbox";

    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("sandbox")]
    public required Sandbox Sandbox
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// What live data needs, and where each credential comes from. Both need a person: an account with an active Pro subscription.
    /// </summary>
    [JsonPropertyName("live_access")]
    public required LiveAccess LiveAccess
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
