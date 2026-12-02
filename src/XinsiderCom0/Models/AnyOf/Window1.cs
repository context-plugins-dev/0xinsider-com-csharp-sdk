using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models.AnyOf;

[JsonConverter(typeof(Window1Converter))]
public record Window1
{
    private readonly Optional<ComboWindowStats> _comboWindowStatsValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Window1(Optional<ComboWindowStats> comboWindowStatsValue, Optional<UnknownArm> unknownValue)
    {
        _comboWindowStatsValue = comboWindowStatsValue;
        _unknownValue = unknownValue;
    }

    public static Window1 ComboWindowStats(ComboWindowStats value) =>
        new(Optional<ComboWindowStats>.Some(value), default);

    internal static Window1 Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetComboWindowStats([NotNullWhen(true)] out ComboWindowStats? value) =>
        _comboWindowStatsValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Window1(ComboWindowStats value) => ComboWindowStats(value);

    public TResult Match<TResult>(Func<ComboWindowStats, TResult> onComboWindowStats,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetComboWindowStats(out var comboWindowStatsValue) => onComboWindowStats(comboWindowStatsValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Window1)} holds no value.")
        };

    public void Match(Action<ComboWindowStats> onComboWindowStats, Action<JsonElement> otherwise)
    {
        if (TryGetComboWindowStats(out var comboWindowStatsValue)) onComboWindowStats(comboWindowStatsValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Window1)} holds no value.");
    }
}

file sealed class Window1Converter : JsonConverter<Window1>
{
    public override Window1 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ComboWindowStats>(root, options, out var comboWindowStatsValue))
        {
            return Window1.ComboWindowStats(comboWindowStatsValue);
        }
        return Window1.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Window1 value, JsonSerializerOptions options)
    {
        if (value.TryGetComboWindowStats(out var comboWindowStatsValue))
        {
            JsonSerializer.Serialize(writer, comboWindowStatsValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Window1)} contains no valid value to serialize.");
        }
    }
}
