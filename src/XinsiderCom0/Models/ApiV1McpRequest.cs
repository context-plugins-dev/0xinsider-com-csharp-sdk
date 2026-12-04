using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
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
    public IdApiV1McpRequest? Id { get; init; }

    /// <summary>
    /// MCP method to invoke.
    /// </summary>
    [JsonPropertyName("method")]
    public required Method Method
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Method-specific MCP parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("params")]
    public IReadOnlyDictionary<string, JsonElement>? Params
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiV1McpRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Jsonrpc.ValueEquals(other.Jsonrpc)
            && Id.ValueEquals(other.Id)
            && Method.ValueEquals(other.Method)
            && Params.ValueEquals(other.Params)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Jsonrpc);
        hash.AddValue(Id);
        hash.AddValue(Method);
        hash.AddValue(Params);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
