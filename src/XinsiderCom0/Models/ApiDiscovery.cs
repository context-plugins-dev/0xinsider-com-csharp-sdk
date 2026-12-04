using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation;
using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Models;

public record ApiDiscovery
{
    /// <summary>
    /// Canonical API origin for public V1 requests.
    /// </summary>
    [JsonPropertyName("api_base_url")]
    [Format(FormatKind.Uri)]
    public required string ApiBaseUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Full agent-readable API reference.
    /// </summary>
    [JsonPropertyName("docs_url")]
    [Format(FormatKind.Uri)]
    public required string DocsUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Canonical web-origin OpenAPI JSON document.
    /// </summary>
    [JsonPropertyName("openapi_url")]
    [Format(FormatKind.Uri)]
    public required string OpenapiUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Unauthenticated API health endpoint.
    /// </summary>
    [JsonPropertyName("health_url")]
    [Format(FormatKind.Uri)]
    public required string HealthUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("authentication")]
    public string Authentication { get; } = "Bearer API key required for data endpoints; discovery (/api/v1), health, coverage (/api/v1/coverage, and its deprecated alias /api/v1/platforms), the Pick of the Day commitment ledger (/api/v1/pick-of-the-day/ledger), and the MCP handshake (initialize, ping, tools/list on /api/v1/mcp) are public. A 401 carries WWW-Authenticate with the resource_metadata URL.";

    /// <summary>
    /// RFC 9728 protected-resource metadata for the API origin: the document every V1 401 names in its WWW-Authenticate challenge (resource, bearer_methods_supported, resource_documentation). The remote MCP server has its own document at /.well-known/oauth-protected-resource/api/v1/mcp.
    /// </summary>
    [JsonPropertyName("protected_resource_metadata_url")]
    [Format(FormatKind.Uri)]
    public required string ProtectedResourceMetadataUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The complete authenticated route index: one entry per authenticated route this spec documents, in "&lt;METHOD&gt; &lt;path&gt;" form, not a representative subset. GET /api/v1 is the unauthenticated entrypoint an agent hits first, so it hands back the whole authenticated surface rather than a sample the caller would have to guess around. The example on GET /api/v1 is abridged for readability -- the live response returns all of them. Kept in lockstep with this spec by review: it is a hand-maintained const in backend/src/api_v1/discovery.rs and no automated check compares the two, so treat this spec as authoritative if they ever disagree.
    /// </summary>
    [JsonPropertyName("authenticated_routes")]
    public required IReadOnlyList<string> AuthenticatedRoutes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiDiscovery? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApiBaseUrl.ValueEquals(other.ApiBaseUrl)
            && DocsUrl.ValueEquals(other.DocsUrl)
            && OpenapiUrl.ValueEquals(other.OpenapiUrl)
            && HealthUrl.ValueEquals(other.HealthUrl)
            && Authentication.ValueEquals(other.Authentication)
            && ProtectedResourceMetadataUrl.ValueEquals(other.ProtectedResourceMetadataUrl)
            && AuthenticatedRoutes.ValueEquals(other.AuthenticatedRoutes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApiBaseUrl);
        hash.AddValue(DocsUrl);
        hash.AddValue(OpenapiUrl);
        hash.AddValue(HealthUrl);
        hash.AddValue(Authentication);
        hash.AddValue(ProtectedResourceMetadataUrl);
        hash.AddValue(AuthenticatedRoutes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
