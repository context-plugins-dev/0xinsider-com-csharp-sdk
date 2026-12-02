using XinsiderCom0.Core;
using XinsiderCom0.Core.Authentication;
using XinsiderCom0.Core.Authentication.Bearer;
using XinsiderCom0.Core.Authentication.OAuth2;
using XinsiderCom0.Core.Authentication.OAuth2.AuthorizationCode;

namespace XinsiderCom0;

internal sealed class AuthSchemes
{
    public IAuthScheme BearerAuth { get; }
    public IAuthScheme Oauth2 { get; }

    public AuthSchemes(XinsiderCom0ClientOptions options, Server server, RawClient rawClient, UriFactory urlFactory)
    {
        BearerAuth =
            BearerAuthScheme.Create(
                "BearerAuth",
                options.BearerAuthProvider,
                options.BearerAuth ?? EnvironmentVariables.Get("XINSIDER_COM0_BEARER_AUTH"));
        Oauth2 =
            OAuth2RefreshableScheme<OAuth2AuthorizationCodeCredentials>.Create(
                "Oauth2",
                options.Oauth2,
                OAuth2AuthorizationCodeStrategy.ForBasicAuthRequest(
                    server.AuthServer("/authorize"),
                    server.Default("/oauth/token"),
                    rawClient,
                    urlFactory),
                options.TimeProvider,
                scope: "read webhooks export usage");
    }
}
