using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models.AnyOf;

[JsonConverter(typeof(Data0XinsiderComPickOfTheDayApiConverter))]
public record Data0XinsiderComPickOfTheDayApi
{
    private readonly Optional<PickOfTheDayNoEntitledPicks> _pickOfTheDayNoEntitledPicksValue;

    private readonly Optional<PickOfTheDay> _pickOfTheDayValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Data0XinsiderComPickOfTheDayApi(Optional<PickOfTheDayNoEntitledPicks> pickOfTheDayNoEntitledPicksValue,
        Optional<PickOfTheDay> pickOfTheDayValue,
        Optional<UnknownArm> unknownValue)
    {
        _pickOfTheDayNoEntitledPicksValue = pickOfTheDayNoEntitledPicksValue;
        _pickOfTheDayValue = pickOfTheDayValue;
        _unknownValue = unknownValue;
    }

    public static Data0XinsiderComPickOfTheDayApi PickOfTheDayNoEntitledPicks(PickOfTheDayNoEntitledPicks value) =>
        new(Optional<PickOfTheDayNoEntitledPicks>.Some(value), default, default);

    public static Data0XinsiderComPickOfTheDayApi PickOfTheDay(PickOfTheDay value) =>
        new(default, Optional<PickOfTheDay>.Some(value), default);

    internal static Data0XinsiderComPickOfTheDayApi Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetPickOfTheDayNoEntitledPicks([NotNullWhen(true)] out PickOfTheDayNoEntitledPicks? value) =>
        _pickOfTheDayNoEntitledPicksValue.TryGetValue(out value);

    public bool TryGetPickOfTheDay([NotNullWhen(true)] out PickOfTheDay? value) =>
        _pickOfTheDayValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Data0XinsiderComPickOfTheDayApi(PickOfTheDayNoEntitledPicks value) =>
        PickOfTheDayNoEntitledPicks(value);

    public static implicit operator Data0XinsiderComPickOfTheDayApi(PickOfTheDay value) => PickOfTheDay(value);

    public TResult Match<TResult>(Func<PickOfTheDayNoEntitledPicks, TResult> onPickOfTheDayNoEntitledPicks,
        Func<PickOfTheDay, TResult> onPickOfTheDay,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetPickOfTheDayNoEntitledPicks(
                out var pickOfTheDayNoEntitledPicksValue) => onPickOfTheDayNoEntitledPicks(
                pickOfTheDayNoEntitledPicksValue),
            _ when TryGetPickOfTheDay(out var pickOfTheDayValue) => onPickOfTheDay(pickOfTheDayValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Data0XinsiderComPickOfTheDayApi)} holds no value.")
        };

    public void Match(Action<PickOfTheDayNoEntitledPicks> onPickOfTheDayNoEntitledPicks,
        Action<PickOfTheDay> onPickOfTheDay,
        Action<JsonElement> otherwise)
    {
        if (TryGetPickOfTheDayNoEntitledPicks(out var pickOfTheDayNoEntitledPicksValue)) onPickOfTheDayNoEntitledPicks(
            pickOfTheDayNoEntitledPicksValue);
        else if (TryGetPickOfTheDay(out var pickOfTheDayValue)) onPickOfTheDay(pickOfTheDayValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Data0XinsiderComPickOfTheDayApi)} holds no value.");
    }

    public virtual bool Equals(Data0XinsiderComPickOfTheDayApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetPickOfTheDayNoEntitledPicks(out var value) => other.TryGetPickOfTheDayNoEntitledPicks(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetPickOfTheDay(out var value) => other.TryGetPickOfTheDay(out var otherValue)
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

        if (TryGetPickOfTheDayNoEntitledPicks(out var pickOfTheDayNoEntitledPicksValue))
        {
            hash.Add(0);
            hash.AddValue(pickOfTheDayNoEntitledPicksValue);
        }
        else if (TryGetPickOfTheDay(out var pickOfTheDayValue))
        {
            hash.Add(1);
            hash.AddValue(pickOfTheDayValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class Data0XinsiderComPickOfTheDayApiConverter : JsonConverter<Data0XinsiderComPickOfTheDayApi>
{
    public override Data0XinsiderComPickOfTheDayApi Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<PickOfTheDayNoEntitledPicks>(
            root,
            options,
            out var pickOfTheDayNoEntitledPicksValue))
        {
            return Data0XinsiderComPickOfTheDayApi.PickOfTheDayNoEntitledPicks(pickOfTheDayNoEntitledPicksValue);
        }
        if (JsonSerializer.TryDeserialize<PickOfTheDay>(root, options, out var pickOfTheDayValue))
        {
            return Data0XinsiderComPickOfTheDayApi.PickOfTheDay(pickOfTheDayValue);
        }
        return Data0XinsiderComPickOfTheDayApi.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        Data0XinsiderComPickOfTheDayApi value,
        JsonSerializerOptions options)
    {
        if (value.TryGetPickOfTheDayNoEntitledPicks(out var pickOfTheDayNoEntitledPicksValue))
        {
            JsonSerializer.Serialize(writer, pickOfTheDayNoEntitledPicksValue, options);
        }
        else if (value.TryGetPickOfTheDay(out var pickOfTheDayValue))
        {
            JsonSerializer.Serialize(writer, pickOfTheDayValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Data0XinsiderComPickOfTheDayApi)} contains no valid value to serialize.");
        }
    }
}
