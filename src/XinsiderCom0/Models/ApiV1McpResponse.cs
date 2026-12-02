using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.AnyOf;

namespace XinsiderCom0.Models;

public record ApiV1McpResponse
{
    [JsonPropertyName("jsonrpc")]
    public string Jsonrpc { get; } = "2.0";

    [JsonPropertyName("id")]
    public required Id? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("result")]
    public object? Result { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public Error0XinsiderComMcpApi? Error { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
