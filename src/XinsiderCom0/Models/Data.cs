using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record Data
{
    [JsonPropertyName("user_id")]
    public required int UserId { get; init; }

    [JsonPropertyName("credential_id")]
    public required int CredentialId { get; init; }

    /// <summary>
    /// The kind of credential that made the request: api_key is a full-access developer key, oauth_grant an OAuth access token, integration_key a named integration key with fixed scopes created on https://0xinsider.com/developers. Before integration_key was added, these keys reported oauth_grant.
    /// </summary>
    [JsonPropertyName("credential_kind")]
    public required CredentialKind CredentialKind
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The credential is currently valid; revoked, expired or unknown credentials are rejected.
    /// </summary>
    [JsonPropertyName("credential_status")]
    public string CredentialStatus { get; } = "active";

    [JsonPropertyName("entitlement")]
    public required Entitlement Entitlement
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The scopes an OAuth grant or integration key carries; null for full developer-key access.
    /// </summary>
    [JsonPropertyName("scopes")]
    public required IReadOnlyList<string>? Scopes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Data? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserId.ValueEquals(other.UserId)
            && CredentialId.ValueEquals(other.CredentialId)
            && CredentialKind.ValueEquals(other.CredentialKind)
            && CredentialStatus.ValueEquals(other.CredentialStatus)
            && Entitlement.ValueEquals(other.Entitlement)
            && Scopes.ValueEquals(other.Scopes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UserId);
        hash.AddValue(CredentialId);
        hash.AddValue(CredentialKind);
        hash.AddValue(CredentialStatus);
        hash.AddValue(Entitlement);
        hash.AddValue(Scopes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
