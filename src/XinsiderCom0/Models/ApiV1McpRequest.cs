using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.AnyOf;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record ApiV1McpRequest
{
    /// <summary>
    /// JSON-RPC protocol version; this server accepts 2.0.
    /// </summary>
    [JsonPropertyName("jsonrpc")]
    public string Jsonrpc { get; } = "2.0";

    /// <summary>
    /// Request identifier echoed exactly in one JSON-RPC response; supported notifications omit it and receive an empty HTTP 202.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public Id1? Id { get; init; }

    /// <summary>
    /// MCP method to invoke.
    /// </summary>
    [JsonPropertyName("method")]
    public required Method Method { get; init; }

    /// <summary>
    /// Method-specific MCP parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("params")]
    public object? Params { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
