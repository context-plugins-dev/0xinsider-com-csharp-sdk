using System.Text.Json.Serialization;

namespace XinsiderCom0.Core.Authentication.OAuth2.AuthorizationCode;

[JsonConverter(typeof(JsonStringEnumConverter<PkceMethod>))]
public enum PkceMethod
{
    S256,
    [JsonStringEnumMemberName("plain")]
    Plain,
}
