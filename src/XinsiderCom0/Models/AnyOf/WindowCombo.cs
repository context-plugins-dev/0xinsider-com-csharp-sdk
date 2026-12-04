using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models.AnyOf;

[JsonConverter(typeof(WindowComboConverter))]
public record WindowCombo
{
    private readonly Optional<ComboWindowStats> _comboWindowStatsValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private WindowCombo(Optional<ComboWindowStats> comboWindowStatsValue, Optional<UnknownArm> unknownValue)
    {
        _comboWindowStatsValue = comboWindowStatsValue;
        _unknownValue = unknownValue;
    }

    public static WindowCombo ComboWindowStats(ComboWindowStats value) =>
        new(Optional<ComboWindowStats>.Some(value), default);

    internal static WindowCombo Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetComboWindowStats([NotNullWhen(true)] out ComboWindowStats? value) =>
        _comboWindowStatsValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator WindowCombo(ComboWindowStats value) => ComboWindowStats(value);

    public TResult Match<TResult>(Func<ComboWindowStats, TResult> onComboWindowStats,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetComboWindowStats(out var comboWindowStatsValue) => onComboWindowStats(comboWindowStatsValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(WindowCombo)} holds no value.")
        };

    public void Match(Action<ComboWindowStats> onComboWindowStats, Action<JsonElement> otherwise)
    {
        if (TryGetComboWindowStats(out var comboWindowStatsValue)) onComboWindowStats(comboWindowStatsValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(WindowCombo)} holds no value.");
    }

    public virtual bool Equals(WindowCombo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetComboWindowStats(out var value) => other.TryGetComboWindowStats(out var otherValue)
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

        if (TryGetComboWindowStats(out var comboWindowStatsValue))
        {
            hash.Add(0);
            hash.AddValue(comboWindowStatsValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class WindowComboConverter : JsonConverter<WindowCombo>
{
    public override WindowCombo Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ComboWindowStats>(root, options, out var comboWindowStatsValue))
        {
            return WindowCombo.ComboWindowStats(comboWindowStatsValue);
        }
        return WindowCombo.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, WindowCombo value, JsonSerializerOptions options)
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
            throw new JsonException($"{nameof(WindowCombo)} contains no valid value to serialize.");
        }
    }
}
