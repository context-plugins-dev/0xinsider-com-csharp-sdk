using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.AnyOf;

namespace XinsiderCom0.Models;

public record McpJsonRpcErrorError
{
    [JsonPropertyName("jsonrpc")]
    public string Jsonrpc { get; } = "2.0";

    [JsonPropertyName("id")]
    public required Id? Id { get; init; }

    [JsonPropertyName("error")]
    public required Error0XinsiderComMcpApi Error
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
