using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// The kind of credential that made the request: api_key is a full-access developer key, oauth_grant an OAuth access token, integration_key a named integration key with fixed scopes created on https://0xinsider.com/developers. Before integration_key was added, these keys reported oauth_grant.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CredentialKind>))]
public sealed record CredentialKind : OpenStringEnum<CredentialKind>
{
    private CredentialKind(string value) : base(value)
    {
    }

    public static readonly CredentialKind ApiKey = new("api_key");

    public static readonly CredentialKind OauthGrant = new("oauth_grant");

    public static readonly CredentialKind IntegrationKey = new("integration_key");

    public TResult Match<TResult>(Func<TResult> onApiKey,
        Func<TResult> onOauthGrant,
        Func<TResult> onIntegrationKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ApiKey => onApiKey(),
            _ when this == OauthGrant => onOauthGrant(),
            _ when this == IntegrationKey => onIntegrationKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onApiKey, Action onOauthGrant, Action onIntegrationKey, Action<string> otherwise)
    {
        if (this == ApiKey) onApiKey();
        else if (this == OauthGrant) onOauthGrant();
        else if (this == IntegrationKey) onIntegrationKey();
        else otherwise(Value);
    }
}
