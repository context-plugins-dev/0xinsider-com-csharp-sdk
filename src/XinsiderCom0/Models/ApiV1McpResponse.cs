using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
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
    public IReadOnlyDictionary<string, JsonElement>? Result
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public Error0XinsiderComMcpApi? Error { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiV1McpResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Jsonrpc.ValueEquals(other.Jsonrpc)
            && Id.ValueEquals(other.Id)
            && Result.ValueEquals(other.Result)
            && Error.ValueEquals(other.Error)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Jsonrpc);
        hash.AddValue(Id);
        hash.AddValue(Result);
        hash.AddValue(Error);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
