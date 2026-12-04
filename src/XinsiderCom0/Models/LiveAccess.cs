using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation;
using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Models;

/// <summary>
/// What live data needs, and where each credential comes from. Both need a person: an account with an active Pro subscription.
/// </summary>
public record LiveAccess
{
    /// <summary>
    /// The production V1 base URL.
    /// </summary>
    [JsonPropertyName("api_base_url")]
    [Format(FormatKind.Uri)]
    public required string ApiBaseUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// What a live credential needs, in one sentence.
    /// </summary>
    [JsonPropertyName("requirement")]
    public required string Requirement
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Where a signed-in Pro user creates a live key (oxi_sk_live_).
    /// </summary>
    [JsonPropertyName("api_keys_url")]
    [Format(FormatKind.Uri)]
    public required string ApiKeysUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// RFC 8414 authorization server metadata, for an OAuth 2.1 grant the user approves.
    /// </summary>
    [JsonPropertyName("oauth_authorization_server_metadata_url")]
    [Format(FormatKind.Uri)]
    public required string OauthAuthorizationServerMetadataUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// RFC 7591 dynamic client registration for public OAuth clients.
    /// </summary>
    [JsonPropertyName("oauth_registration_endpoint")]
    [Format(FormatKind.Uri)]
    public required string OauthRegistrationEndpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Pro plan.
    /// </summary>
    [JsonPropertyName("pricing_url")]
    [Format(FormatKind.Uri)]
    public required string PricingUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The authentication walkthrough for agents.
    /// </summary>
    [JsonPropertyName("auth_guide_url")]
    [Format(FormatKind.Uri)]
    public required string AuthGuideUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
