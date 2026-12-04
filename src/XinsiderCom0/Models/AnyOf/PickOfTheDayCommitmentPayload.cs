using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models.AnyOf;

/// <summary>
/// Select using the entry commitment_version, never implicit payload shape. All historic v1 hashes remain unchanged.
/// </summary>
[JsonConverter(typeof(PickOfTheDayCommitmentPayloadConverter))]
public record PickOfTheDayCommitmentPayload
{
    private readonly Optional<PickOfTheDayCommitmentPayloadV1> _pickOfTheDayCommitmentPayloadV1Value;

    private readonly Optional<PickOfTheDayCommitmentPayloadV2> _pickOfTheDayCommitmentPayloadV2Value;

    private readonly Optional<UnknownArm> _unknownValue;

    private PickOfTheDayCommitmentPayload(Optional<PickOfTheDayCommitmentPayloadV1> pickOfTheDayCommitmentPayloadV1Value,
        Optional<PickOfTheDayCommitmentPayloadV2> pickOfTheDayCommitmentPayloadV2Value,
        Optional<UnknownArm> unknownValue)
    {
        _pickOfTheDayCommitmentPayloadV1Value = pickOfTheDayCommitmentPayloadV1Value;
        _pickOfTheDayCommitmentPayloadV2Value = pickOfTheDayCommitmentPayloadV2Value;
        _unknownValue = unknownValue;
    }

    public static PickOfTheDayCommitmentPayload PickOfTheDayCommitmentPayloadV1(PickOfTheDayCommitmentPayloadV1 value) =>
        new(Optional<PickOfTheDayCommitmentPayloadV1>.Some(value), default, default);

    public static PickOfTheDayCommitmentPayload PickOfTheDayCommitmentPayloadV2(PickOfTheDayCommitmentPayloadV2 value) =>
        new(default, Optional<PickOfTheDayCommitmentPayloadV2>.Some(value), default);

    internal static PickOfTheDayCommitmentPayload Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetPickOfTheDayCommitmentPayloadV1([NotNullWhen(true)] out PickOfTheDayCommitmentPayloadV1? value) =>
        _pickOfTheDayCommitmentPayloadV1Value.TryGetValue(out value);

    public bool TryGetPickOfTheDayCommitmentPayloadV2([NotNullWhen(true)] out PickOfTheDayCommitmentPayloadV2? value) =>
        _pickOfTheDayCommitmentPayloadV2Value.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator PickOfTheDayCommitmentPayload(PickOfTheDayCommitmentPayloadV1 value) =>
        PickOfTheDayCommitmentPayloadV1(value);

    public static implicit operator PickOfTheDayCommitmentPayload(PickOfTheDayCommitmentPayloadV2 value) =>
        PickOfTheDayCommitmentPayloadV2(value);

    public TResult Match<TResult>(Func<PickOfTheDayCommitmentPayloadV1, TResult> onPickOfTheDayCommitmentPayloadV1,
        Func<PickOfTheDayCommitmentPayloadV2, TResult> onPickOfTheDayCommitmentPayloadV2,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetPickOfTheDayCommitmentPayloadV1(
                out var pickOfTheDayCommitmentPayloadV1Value) => onPickOfTheDayCommitmentPayloadV1(
                pickOfTheDayCommitmentPayloadV1Value),
            _ when TryGetPickOfTheDayCommitmentPayloadV2(
                out var pickOfTheDayCommitmentPayloadV2Value) => onPickOfTheDayCommitmentPayloadV2(
                pickOfTheDayCommitmentPayloadV2Value),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(PickOfTheDayCommitmentPayload)} holds no value.")
        };

    public void Match(Action<PickOfTheDayCommitmentPayloadV1> onPickOfTheDayCommitmentPayloadV1,
        Action<PickOfTheDayCommitmentPayloadV2> onPickOfTheDayCommitmentPayloadV2,
        Action<JsonElement> otherwise)
    {
        if (TryGetPickOfTheDayCommitmentPayloadV1(
            out var pickOfTheDayCommitmentPayloadV1Value)) onPickOfTheDayCommitmentPayloadV1(
            pickOfTheDayCommitmentPayloadV1Value);
        else if (TryGetPickOfTheDayCommitmentPayloadV2(
            out var pickOfTheDayCommitmentPayloadV2Value)) onPickOfTheDayCommitmentPayloadV2(
            pickOfTheDayCommitmentPayloadV2Value);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(PickOfTheDayCommitmentPayload)} holds no value.");
    }

    public virtual bool Equals(PickOfTheDayCommitmentPayload? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetPickOfTheDayCommitmentPayloadV1(out var value) => other.TryGetPickOfTheDayCommitmentPayloadV1(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetPickOfTheDayCommitmentPayloadV2(out var value) => other.TryGetPickOfTheDayCommitmentPayloadV2(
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

        if (TryGetPickOfTheDayCommitmentPayloadV1(out var pickOfTheDayCommitmentPayloadV1Value))
        {
            hash.Add(0);
            hash.AddValue(pickOfTheDayCommitmentPayloadV1Value);
        }
        else if (TryGetPickOfTheDayCommitmentPayloadV2(out var pickOfTheDayCommitmentPayloadV2Value))
        {
            hash.Add(1);
            hash.AddValue(pickOfTheDayCommitmentPayloadV2Value);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class PickOfTheDayCommitmentPayloadConverter : JsonConverter<PickOfTheDayCommitmentPayload>
{
    public override PickOfTheDayCommitmentPayload Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<PickOfTheDayCommitmentPayloadV1>(
            root,
            options,
            out var pickOfTheDayCommitmentPayloadV1Value))
        {
            return PickOfTheDayCommitmentPayload.PickOfTheDayCommitmentPayloadV1(pickOfTheDayCommitmentPayloadV1Value);
        }
        if (JsonSerializer.TryDeserialize<PickOfTheDayCommitmentPayloadV2>(
            root,
            options,
            out var pickOfTheDayCommitmentPayloadV2Value))
        {
            return PickOfTheDayCommitmentPayload.PickOfTheDayCommitmentPayloadV2(pickOfTheDayCommitmentPayloadV2Value);
        }
        return PickOfTheDayCommitmentPayload.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        PickOfTheDayCommitmentPayload value,
        JsonSerializerOptions options)
    {
        if (value.TryGetPickOfTheDayCommitmentPayloadV1(out var pickOfTheDayCommitmentPayloadV1Value))
        {
            JsonSerializer.Serialize(writer, pickOfTheDayCommitmentPayloadV1Value, options);
        }
        else if (value.TryGetPickOfTheDayCommitmentPayloadV2(out var pickOfTheDayCommitmentPayloadV2Value))
        {
            JsonSerializer.Serialize(writer, pickOfTheDayCommitmentPayloadV2Value, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(PickOfTheDayCommitmentPayload)} contains no valid value to serialize.");
        }
    }
}
