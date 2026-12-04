using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models.AnyOf;

[JsonConverter(typeof(LiveConverter))]
public record Live
{
    private readonly Optional<ComboLiveCount> _comboLiveCountValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Live(Optional<ComboLiveCount> comboLiveCountValue, Optional<UnknownArm> unknownValue)
    {
        _comboLiveCountValue = comboLiveCountValue;
        _unknownValue = unknownValue;
    }

    public static Live ComboLiveCount(ComboLiveCount value) => new(Optional<ComboLiveCount>.Some(value), default);

    internal static Live Unknown(JsonElement value) => new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetComboLiveCount([NotNullWhen(true)] out ComboLiveCount? value) =>
        _comboLiveCountValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Live(ComboLiveCount value) => ComboLiveCount(value);

    public TResult Match<TResult>(Func<ComboLiveCount, TResult> onComboLiveCount,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetComboLiveCount(out var comboLiveCountValue) => onComboLiveCount(comboLiveCountValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Live)} holds no value.")
        };

    public void Match(Action<ComboLiveCount> onComboLiveCount, Action<JsonElement> otherwise)
    {
        if (TryGetComboLiveCount(out var comboLiveCountValue)) onComboLiveCount(comboLiveCountValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Live)} holds no value.");
    }

    public virtual bool Equals(Live? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetComboLiveCount(out var value) => other.TryGetComboLiveCount(out var otherValue)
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

        if (TryGetComboLiveCount(out var comboLiveCountValue))
        {
            hash.Add(0);
            hash.AddValue(comboLiveCountValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class LiveConverter : JsonConverter<Live>
{
    public override Live Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ComboLiveCount>(root, options, out var comboLiveCountValue))
        {
            return Live.ComboLiveCount(comboLiveCountValue);
        }
        return Live.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Live value, JsonSerializerOptions options)
    {
        if (value.TryGetComboLiveCount(out var comboLiveCountValue))
        {
            JsonSerializer.Serialize(writer, comboLiveCountValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Live)} contains no valid value to serialize.");
        }
    }
}
