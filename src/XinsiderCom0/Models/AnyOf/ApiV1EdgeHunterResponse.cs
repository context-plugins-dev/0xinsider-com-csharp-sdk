using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models.AnyOf;

[JsonConverter(typeof(ApiV1EdgeHunterResponseConverter))]
public record ApiV1EdgeHunterResponse
{
    private readonly Optional<EdgeHunterObservationsResponse> _edgeHunterObservationsResponseValue;

    private readonly Optional<EdgeHunterSignalsResponse> _edgeHunterSignalsResponseValue;

    private readonly Optional<EdgeHunterBoardResponse> _edgeHunterBoardResponseValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ApiV1EdgeHunterResponse(Optional<EdgeHunterObservationsResponse> edgeHunterObservationsResponseValue,
        Optional<EdgeHunterSignalsResponse> edgeHunterSignalsResponseValue,
        Optional<EdgeHunterBoardResponse> edgeHunterBoardResponseValue,
        Optional<UnknownArm> unknownValue)
    {
        _edgeHunterObservationsResponseValue = edgeHunterObservationsResponseValue;
        _edgeHunterSignalsResponseValue = edgeHunterSignalsResponseValue;
        _edgeHunterBoardResponseValue = edgeHunterBoardResponseValue;
        _unknownValue = unknownValue;
    }

    public static ApiV1EdgeHunterResponse EdgeHunterObservationsResponse(EdgeHunterObservationsResponse value) =>
        new(Optional<EdgeHunterObservationsResponse>.Some(value), default, default, default);

    public static ApiV1EdgeHunterResponse EdgeHunterSignalsResponse(EdgeHunterSignalsResponse value) =>
        new(default, Optional<EdgeHunterSignalsResponse>.Some(value), default, default);

    public static ApiV1EdgeHunterResponse EdgeHunterBoardResponse(EdgeHunterBoardResponse value) =>
        new(default, default, Optional<EdgeHunterBoardResponse>.Some(value), default);

    internal static ApiV1EdgeHunterResponse Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetEdgeHunterObservationsResponse([NotNullWhen(true)] out EdgeHunterObservationsResponse? value) =>
        _edgeHunterObservationsResponseValue.TryGetValue(out value);

    public bool TryGetEdgeHunterSignalsResponse([NotNullWhen(true)] out EdgeHunterSignalsResponse? value) =>
        _edgeHunterSignalsResponseValue.TryGetValue(out value);

    public bool TryGetEdgeHunterBoardResponse([NotNullWhen(true)] out EdgeHunterBoardResponse? value) =>
        _edgeHunterBoardResponseValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ApiV1EdgeHunterResponse(EdgeHunterObservationsResponse value) =>
        EdgeHunterObservationsResponse(value);

    public static implicit operator ApiV1EdgeHunterResponse(EdgeHunterSignalsResponse value) =>
        EdgeHunterSignalsResponse(value);

    public static implicit operator ApiV1EdgeHunterResponse(EdgeHunterBoardResponse value) =>
        EdgeHunterBoardResponse(value);

    public TResult Match<TResult>(Func<EdgeHunterObservationsResponse, TResult> onEdgeHunterObservationsResponse,
        Func<EdgeHunterSignalsResponse, TResult> onEdgeHunterSignalsResponse,
        Func<EdgeHunterBoardResponse, TResult> onEdgeHunterBoardResponse,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetEdgeHunterObservationsResponse(
                out var edgeHunterObservationsResponseValue) => onEdgeHunterObservationsResponse(
                edgeHunterObservationsResponseValue),
            _ when TryGetEdgeHunterSignalsResponse(
                out var edgeHunterSignalsResponseValue) => onEdgeHunterSignalsResponse(edgeHunterSignalsResponseValue),
            _ when TryGetEdgeHunterBoardResponse(out var edgeHunterBoardResponseValue) => onEdgeHunterBoardResponse(
                edgeHunterBoardResponseValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ApiV1EdgeHunterResponse)} holds no value.")
        };

    public void Match(Action<EdgeHunterObservationsResponse> onEdgeHunterObservationsResponse,
        Action<EdgeHunterSignalsResponse> onEdgeHunterSignalsResponse,
        Action<EdgeHunterBoardResponse> onEdgeHunterBoardResponse,
        Action<JsonElement> otherwise)
    {
        if (TryGetEdgeHunterObservationsResponse(
            out var edgeHunterObservationsResponseValue)) onEdgeHunterObservationsResponse(
            edgeHunterObservationsResponseValue);
        else if (TryGetEdgeHunterSignalsResponse(out var edgeHunterSignalsResponseValue)) onEdgeHunterSignalsResponse(
            edgeHunterSignalsResponseValue);
        else if (TryGetEdgeHunterBoardResponse(out var edgeHunterBoardResponseValue)) onEdgeHunterBoardResponse(
            edgeHunterBoardResponseValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ApiV1EdgeHunterResponse)} holds no value.");
    }

    public virtual bool Equals(ApiV1EdgeHunterResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetEdgeHunterObservationsResponse(out var value) => other.TryGetEdgeHunterObservationsResponse(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetEdgeHunterSignalsResponse(out var value) => other.TryGetEdgeHunterSignalsResponse(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetEdgeHunterBoardResponse(out var value) => other.TryGetEdgeHunterBoardResponse(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetEdgeHunterObservationsResponse(out var edgeHunterObservationsResponseValue))
        {
            hash.Add(0);
            hash.AddValue(edgeHunterObservationsResponseValue);
        }
        else if (TryGetEdgeHunterSignalsResponse(out var edgeHunterSignalsResponseValue))
        {
            hash.Add(1);
            hash.AddValue(edgeHunterSignalsResponseValue);
        }
        else if (TryGetEdgeHunterBoardResponse(out var edgeHunterBoardResponseValue))
        {
            hash.Add(2);
            hash.AddValue(edgeHunterBoardResponseValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ApiV1EdgeHunterResponseConverter : JsonConverter<ApiV1EdgeHunterResponse>
{
    public override ApiV1EdgeHunterResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<EdgeHunterObservationsResponse>(
            root,
            options,
            out var edgeHunterObservationsResponseValue))
        {
            return ApiV1EdgeHunterResponse.EdgeHunterObservationsResponse(edgeHunterObservationsResponseValue);
        }
        if (JsonSerializer.TryDeserialize<EdgeHunterSignalsResponse>(
            root,
            options,
            out var edgeHunterSignalsResponseValue))
        {
            return ApiV1EdgeHunterResponse.EdgeHunterSignalsResponse(edgeHunterSignalsResponseValue);
        }
        if (JsonSerializer.TryDeserialize<EdgeHunterBoardResponse>(root, options, out var edgeHunterBoardResponseValue))
        {
            return ApiV1EdgeHunterResponse.EdgeHunterBoardResponse(edgeHunterBoardResponseValue);
        }
        return ApiV1EdgeHunterResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, ApiV1EdgeHunterResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetEdgeHunterObservationsResponse(out var edgeHunterObservationsResponseValue))
        {
            JsonSerializer.Serialize(writer, edgeHunterObservationsResponseValue, options);
        }
        else if (value.TryGetEdgeHunterSignalsResponse(out var edgeHunterSignalsResponseValue))
        {
            JsonSerializer.Serialize(writer, edgeHunterSignalsResponseValue, options);
        }
        else if (value.TryGetEdgeHunterBoardResponse(out var edgeHunterBoardResponseValue))
        {
            JsonSerializer.Serialize(writer, edgeHunterBoardResponseValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(ApiV1EdgeHunterResponse)} contains no valid value to serialize.");
        }
    }
}
