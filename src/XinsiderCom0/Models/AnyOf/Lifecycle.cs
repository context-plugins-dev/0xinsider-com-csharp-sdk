using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models.AnyOf;

[JsonConverter(typeof(LifecycleConverter))]
public record Lifecycle
{
    private readonly Optional<ComboLifecycleStats> _comboLifecycleStatsValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Lifecycle(Optional<ComboLifecycleStats> comboLifecycleStatsValue, Optional<UnknownArm> unknownValue)
    {
        _comboLifecycleStatsValue = comboLifecycleStatsValue;
        _unknownValue = unknownValue;
    }

    public static Lifecycle ComboLifecycleStats(ComboLifecycleStats value) =>
        new(Optional<ComboLifecycleStats>.Some(value), default);

    internal static Lifecycle Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetComboLifecycleStats([NotNullWhen(true)] out ComboLifecycleStats? value) =>
        _comboLifecycleStatsValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Lifecycle(ComboLifecycleStats value) => ComboLifecycleStats(value);

    public TResult Match<TResult>(Func<ComboLifecycleStats, TResult> onComboLifecycleStats,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetComboLifecycleStats(out var comboLifecycleStatsValue) => onComboLifecycleStats(
                comboLifecycleStatsValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Lifecycle)} holds no value.")
        };

    public void Match(Action<ComboLifecycleStats> onComboLifecycleStats, Action<JsonElement> otherwise)
    {
        if (TryGetComboLifecycleStats(out var comboLifecycleStatsValue)) onComboLifecycleStats(
            comboLifecycleStatsValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Lifecycle)} holds no value.");
    }

    public virtual bool Equals(Lifecycle? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetComboLifecycleStats(out var value) => other.TryGetComboLifecycleStats(out var otherValue)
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

        if (TryGetComboLifecycleStats(out var comboLifecycleStatsValue))
        {
            hash.Add(0);
            hash.AddValue(comboLifecycleStatsValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class LifecycleConverter : JsonConverter<Lifecycle>
{
    public override Lifecycle Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ComboLifecycleStats>(root, options, out var comboLifecycleStatsValue))
        {
            return Lifecycle.ComboLifecycleStats(comboLifecycleStatsValue);
        }
        return Lifecycle.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Lifecycle value, JsonSerializerOptions options)
    {
        if (value.TryGetComboLifecycleStats(out var comboLifecycleStatsValue))
        {
            JsonSerializer.Serialize(writer, comboLifecycleStatsValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Lifecycle)} contains no valid value to serialize.");
        }
    }
}
