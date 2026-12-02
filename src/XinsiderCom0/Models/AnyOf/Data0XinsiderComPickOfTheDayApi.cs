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
    private readonly Optional<PickOfTheDay> _pickOfTheDayValue;

    private readonly Optional<PickOfTheDayNoEntitledPicks> _pickOfTheDayNoEntitledPicksValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Data0XinsiderComPickOfTheDayApi(Optional<PickOfTheDay> pickOfTheDayValue,
        Optional<PickOfTheDayNoEntitledPicks> pickOfTheDayNoEntitledPicksValue,
        Optional<UnknownArm> unknownValue)
    {
        _pickOfTheDayValue = pickOfTheDayValue;
        _pickOfTheDayNoEntitledPicksValue = pickOfTheDayNoEntitledPicksValue;
        _unknownValue = unknownValue;
    }

    public static Data0XinsiderComPickOfTheDayApi PickOfTheDay(PickOfTheDay value) =>
        new(Optional<PickOfTheDay>.Some(value), default, default);

    public static Data0XinsiderComPickOfTheDayApi PickOfTheDayNoEntitledPicks(PickOfTheDayNoEntitledPicks value) =>
        new(default, Optional<PickOfTheDayNoEntitledPicks>.Some(value), default);

    internal static Data0XinsiderComPickOfTheDayApi Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetPickOfTheDay([NotNullWhen(true)] out PickOfTheDay? value) =>
        _pickOfTheDayValue.TryGetValue(out value);

    public bool TryGetPickOfTheDayNoEntitledPicks([NotNullWhen(true)] out PickOfTheDayNoEntitledPicks? value) =>
        _pickOfTheDayNoEntitledPicksValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Data0XinsiderComPickOfTheDayApi(PickOfTheDay value) => PickOfTheDay(value);

    public static implicit operator Data0XinsiderComPickOfTheDayApi(PickOfTheDayNoEntitledPicks value) =>
        PickOfTheDayNoEntitledPicks(value);

    public TResult Match<TResult>(Func<PickOfTheDay, TResult> onPickOfTheDay,
        Func<PickOfTheDayNoEntitledPicks, TResult> onPickOfTheDayNoEntitledPicks,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetPickOfTheDay(out var pickOfTheDayValue) => onPickOfTheDay(pickOfTheDayValue),
            _ when TryGetPickOfTheDayNoEntitledPicks(
                out var pickOfTheDayNoEntitledPicksValue) => onPickOfTheDayNoEntitledPicks(
                pickOfTheDayNoEntitledPicksValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Data0XinsiderComPickOfTheDayApi)} holds no value.")
        };

    public void Match(Action<PickOfTheDay> onPickOfTheDay,
        Action<PickOfTheDayNoEntitledPicks> onPickOfTheDayNoEntitledPicks,
        Action<JsonElement> otherwise)
    {
        if (TryGetPickOfTheDay(out var pickOfTheDayValue)) onPickOfTheDay(pickOfTheDayValue);
        else if (TryGetPickOfTheDayNoEntitledPicks(
            out var pickOfTheDayNoEntitledPicksValue)) onPickOfTheDayNoEntitledPicks(pickOfTheDayNoEntitledPicksValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Data0XinsiderComPickOfTheDayApi)} holds no value.");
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
        if (JsonSerializer.TryDeserialize<PickOfTheDay>(root, options, out var pickOfTheDayValue))
        {
            return Data0XinsiderComPickOfTheDayApi.PickOfTheDay(pickOfTheDayValue);
        }
        if (JsonSerializer.TryDeserialize<PickOfTheDayNoEntitledPicks>(
            root,
            options,
            out var pickOfTheDayNoEntitledPicksValue))
        {
            return Data0XinsiderComPickOfTheDayApi.PickOfTheDayNoEntitledPicks(pickOfTheDayNoEntitledPicksValue);
        }
        return Data0XinsiderComPickOfTheDayApi.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        Data0XinsiderComPickOfTheDayApi value,
        JsonSerializerOptions options)
    {
        if (value.TryGetPickOfTheDay(out var pickOfTheDayValue))
        {
            JsonSerializer.Serialize(writer, pickOfTheDayValue, options);
        }
        else if (value.TryGetPickOfTheDayNoEntitledPicks(out var pickOfTheDayNoEntitledPicksValue))
        {
            JsonSerializer.Serialize(writer, pickOfTheDayNoEntitledPicksValue, options);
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
