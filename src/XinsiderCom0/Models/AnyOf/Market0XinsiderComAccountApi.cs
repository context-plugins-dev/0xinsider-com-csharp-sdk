using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models.AnyOf;

[JsonConverter(typeof(Market0XinsiderComAccountApiConverter))]
public record Market0XinsiderComAccountApi
{
    private readonly Optional<ComboLegMarket> _comboLegMarketValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Market0XinsiderComAccountApi(Optional<ComboLegMarket> comboLegMarketValue,
        Optional<UnknownArm> unknownValue)
    {
        _comboLegMarketValue = comboLegMarketValue;
        _unknownValue = unknownValue;
    }

    public static Market0XinsiderComAccountApi ComboLegMarket(ComboLegMarket value) =>
        new(Optional<ComboLegMarket>.Some(value), default);

    internal static Market0XinsiderComAccountApi Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetComboLegMarket([NotNullWhen(true)] out ComboLegMarket? value) =>
        _comboLegMarketValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Market0XinsiderComAccountApi(ComboLegMarket value) => ComboLegMarket(value);

    public TResult Match<TResult>(Func<ComboLegMarket, TResult> onComboLegMarket,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetComboLegMarket(out var comboLegMarketValue) => onComboLegMarket(comboLegMarketValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Market0XinsiderComAccountApi)} holds no value.")
        };

    public void Match(Action<ComboLegMarket> onComboLegMarket, Action<JsonElement> otherwise)
    {
        if (TryGetComboLegMarket(out var comboLegMarketValue)) onComboLegMarket(comboLegMarketValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Market0XinsiderComAccountApi)} holds no value.");
    }

    public virtual bool Equals(Market0XinsiderComAccountApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetComboLegMarket(out var value) => other.TryGetComboLegMarket(out var otherValue)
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

        if (TryGetComboLegMarket(out var comboLegMarketValue))
        {
            hash.Add(0);
            hash.AddValue(comboLegMarketValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class Market0XinsiderComAccountApiConverter : JsonConverter<Market0XinsiderComAccountApi>
{
    public override Market0XinsiderComAccountApi Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ComboLegMarket>(root, options, out var comboLegMarketValue))
        {
            return Market0XinsiderComAccountApi.ComboLegMarket(comboLegMarketValue);
        }
        return Market0XinsiderComAccountApi.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Market0XinsiderComAccountApi value, JsonSerializerOptions options)
    {
        if (value.TryGetComboLegMarket(out var comboLegMarketValue))
        {
            JsonSerializer.Serialize(writer, comboLegMarketValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Market0XinsiderComAccountApi)} contains no valid value to serialize.");
        }
    }
}
