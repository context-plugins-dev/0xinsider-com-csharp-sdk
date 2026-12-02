using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models.AnyOf;

[JsonConverter(typeof(TotalsConverter))]
public record Totals
{
    private readonly Optional<ComboTotals> _comboTotalsValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Totals(Optional<ComboTotals> comboTotalsValue, Optional<UnknownArm> unknownValue)
    {
        _comboTotalsValue = comboTotalsValue;
        _unknownValue = unknownValue;
    }

    public static Totals ComboTotals(ComboTotals value) => new(Optional<ComboTotals>.Some(value), default);

    internal static Totals Unknown(JsonElement value) => new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetComboTotals([NotNullWhen(true)] out ComboTotals? value) =>
        _comboTotalsValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Totals(ComboTotals value) => ComboTotals(value);

    public TResult Match<TResult>(Func<ComboTotals, TResult> onComboTotals, Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetComboTotals(out var comboTotalsValue) => onComboTotals(comboTotalsValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Totals)} holds no value.")
        };

    public void Match(Action<ComboTotals> onComboTotals, Action<JsonElement> otherwise)
    {
        if (TryGetComboTotals(out var comboTotalsValue)) onComboTotals(comboTotalsValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Totals)} holds no value.");
    }
}

file sealed class TotalsConverter : JsonConverter<Totals>
{
    public override Totals Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ComboTotals>(root, options, out var comboTotalsValue))
        {
            return Totals.ComboTotals(comboTotalsValue);
        }
        return Totals.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Totals value, JsonSerializerOptions options)
    {
        if (value.TryGetComboTotals(out var comboTotalsValue))
        {
            JsonSerializer.Serialize(writer, comboTotalsValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Totals)} contains no valid value to serialize.");
        }
    }
}
