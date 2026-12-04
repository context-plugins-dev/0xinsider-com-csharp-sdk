using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models.OneOf;

/// <summary>
/// One ledger entry. Read <c>state</c> to know which shape you have; the three are disjoint.
/// </summary>
[JsonConverter(typeof(PickOfTheDayLedgerEntryConverter))]
public record PickOfTheDayLedgerEntry
{
    private readonly Optional<PickOfTheDayLedgerSealedEntry> _pickOfTheDayLedgerSealedEntryValue;

    private readonly Optional<PickOfTheDayLedgerOpenedEntry> _pickOfTheDayLedgerOpenedEntryValue;

    private readonly Optional<PickOfTheDayLedgerUncommittedEntry> _pickOfTheDayLedgerUncommittedEntryValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private PickOfTheDayLedgerEntry(Optional<PickOfTheDayLedgerSealedEntry> pickOfTheDayLedgerSealedEntryValue,
        Optional<PickOfTheDayLedgerOpenedEntry> pickOfTheDayLedgerOpenedEntryValue,
        Optional<PickOfTheDayLedgerUncommittedEntry> pickOfTheDayLedgerUncommittedEntryValue,
        Optional<UnknownArm> unknownValue)
    {
        _pickOfTheDayLedgerSealedEntryValue = pickOfTheDayLedgerSealedEntryValue;
        _pickOfTheDayLedgerOpenedEntryValue = pickOfTheDayLedgerOpenedEntryValue;
        _pickOfTheDayLedgerUncommittedEntryValue = pickOfTheDayLedgerUncommittedEntryValue;
        _unknownValue = unknownValue;
    }

    public static PickOfTheDayLedgerEntry PickOfTheDayLedgerSealedEntry(PickOfTheDayLedgerSealedEntry value) =>
        new(Optional<PickOfTheDayLedgerSealedEntry>.Some(value), default, default, default);

    public static PickOfTheDayLedgerEntry PickOfTheDayLedgerOpenedEntry(PickOfTheDayLedgerOpenedEntry value) =>
        new(default, Optional<PickOfTheDayLedgerOpenedEntry>.Some(value), default, default);

    public static PickOfTheDayLedgerEntry PickOfTheDayLedgerUncommittedEntry(PickOfTheDayLedgerUncommittedEntry value) =>
        new(default, default, Optional<PickOfTheDayLedgerUncommittedEntry>.Some(value), default);

    internal static PickOfTheDayLedgerEntry Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetPickOfTheDayLedgerSealedEntry([NotNullWhen(true)] out PickOfTheDayLedgerSealedEntry? value) =>
        _pickOfTheDayLedgerSealedEntryValue.TryGetValue(out value);

    public bool TryGetPickOfTheDayLedgerOpenedEntry([NotNullWhen(true)] out PickOfTheDayLedgerOpenedEntry? value) =>
        _pickOfTheDayLedgerOpenedEntryValue.TryGetValue(out value);

    public bool TryGetPickOfTheDayLedgerUncommittedEntry([NotNullWhen(true)] out PickOfTheDayLedgerUncommittedEntry? value) =>
        _pickOfTheDayLedgerUncommittedEntryValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator PickOfTheDayLedgerEntry(PickOfTheDayLedgerSealedEntry value) =>
        PickOfTheDayLedgerSealedEntry(value);

    public static implicit operator PickOfTheDayLedgerEntry(PickOfTheDayLedgerOpenedEntry value) =>
        PickOfTheDayLedgerOpenedEntry(value);

    public static implicit operator PickOfTheDayLedgerEntry(PickOfTheDayLedgerUncommittedEntry value) =>
        PickOfTheDayLedgerUncommittedEntry(value);

    public TResult Match<TResult>(Func<PickOfTheDayLedgerSealedEntry, TResult> onPickOfTheDayLedgerSealedEntry,
        Func<PickOfTheDayLedgerOpenedEntry, TResult> onPickOfTheDayLedgerOpenedEntry,
        Func<PickOfTheDayLedgerUncommittedEntry, TResult> onPickOfTheDayLedgerUncommittedEntry,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetPickOfTheDayLedgerSealedEntry(
                out var pickOfTheDayLedgerSealedEntryValue) => onPickOfTheDayLedgerSealedEntry(
                pickOfTheDayLedgerSealedEntryValue),
            _ when TryGetPickOfTheDayLedgerOpenedEntry(
                out var pickOfTheDayLedgerOpenedEntryValue) => onPickOfTheDayLedgerOpenedEntry(
                pickOfTheDayLedgerOpenedEntryValue),
            _ when TryGetPickOfTheDayLedgerUncommittedEntry(
                out var pickOfTheDayLedgerUncommittedEntryValue) => onPickOfTheDayLedgerUncommittedEntry(
                pickOfTheDayLedgerUncommittedEntryValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(PickOfTheDayLedgerEntry)} holds no value.")
        };

    public void Match(Action<PickOfTheDayLedgerSealedEntry> onPickOfTheDayLedgerSealedEntry,
        Action<PickOfTheDayLedgerOpenedEntry> onPickOfTheDayLedgerOpenedEntry,
        Action<PickOfTheDayLedgerUncommittedEntry> onPickOfTheDayLedgerUncommittedEntry,
        Action<JsonElement> otherwise)
    {
        if (TryGetPickOfTheDayLedgerSealedEntry(
            out var pickOfTheDayLedgerSealedEntryValue)) onPickOfTheDayLedgerSealedEntry(
            pickOfTheDayLedgerSealedEntryValue);
        else if (TryGetPickOfTheDayLedgerOpenedEntry(
            out var pickOfTheDayLedgerOpenedEntryValue)) onPickOfTheDayLedgerOpenedEntry(
            pickOfTheDayLedgerOpenedEntryValue);
        else if (TryGetPickOfTheDayLedgerUncommittedEntry(
            out var pickOfTheDayLedgerUncommittedEntryValue)) onPickOfTheDayLedgerUncommittedEntry(
            pickOfTheDayLedgerUncommittedEntryValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(PickOfTheDayLedgerEntry)} holds no value.");
    }

    public virtual bool Equals(PickOfTheDayLedgerEntry? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetPickOfTheDayLedgerSealedEntry(out var value) => other.TryGetPickOfTheDayLedgerSealedEntry(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetPickOfTheDayLedgerOpenedEntry(out var value) => other.TryGetPickOfTheDayLedgerOpenedEntry(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetPickOfTheDayLedgerUncommittedEntry(
                out var value) => other.TryGetPickOfTheDayLedgerUncommittedEntry(out var otherValue)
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

        if (TryGetPickOfTheDayLedgerSealedEntry(out var pickOfTheDayLedgerSealedEntryValue))
        {
            hash.Add(0);
            hash.AddValue(pickOfTheDayLedgerSealedEntryValue);
        }
        else if (TryGetPickOfTheDayLedgerOpenedEntry(out var pickOfTheDayLedgerOpenedEntryValue))
        {
            hash.Add(1);
            hash.AddValue(pickOfTheDayLedgerOpenedEntryValue);
        }
        else if (TryGetPickOfTheDayLedgerUncommittedEntry(out var pickOfTheDayLedgerUncommittedEntryValue))
        {
            hash.Add(2);
            hash.AddValue(pickOfTheDayLedgerUncommittedEntryValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class PickOfTheDayLedgerEntryConverter : JsonConverter<PickOfTheDayLedgerEntry>
{
    public override PickOfTheDayLedgerEntry Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (!root.TryGetProperty("state", out var typeProperty) || typeProperty.ValueKind != JsonValueKind.String)
        {
            throw new JsonException("Missing or non-string 'state' discriminator field");
        }
        return typeProperty.GetString() switch
        {
            "sealed" => PickOfTheDayLedgerEntry.PickOfTheDayLedgerSealedEntry(
                root.Deserialize<PickOfTheDayLedgerSealedEntry>(options)!),
            "opened" => PickOfTheDayLedgerEntry.PickOfTheDayLedgerOpenedEntry(
                root.Deserialize<PickOfTheDayLedgerOpenedEntry>(options)!),
            "uncommitted" => PickOfTheDayLedgerEntry.PickOfTheDayLedgerUncommittedEntry(
                root.Deserialize<PickOfTheDayLedgerUncommittedEntry>(options)!),
            _ => PickOfTheDayLedgerEntry.Unknown(root)
        };
    }

    public override void Write(Utf8JsonWriter writer, PickOfTheDayLedgerEntry value, JsonSerializerOptions options)
    {
        if (value.TryGetPickOfTheDayLedgerSealedEntry(out var pickOfTheDayLedgerSealedEntryValue))
        {
            JsonSerializer.Serialize(writer, pickOfTheDayLedgerSealedEntryValue, options);
        }
        else if (value.TryGetPickOfTheDayLedgerOpenedEntry(out var pickOfTheDayLedgerOpenedEntryValue))
        {
            JsonSerializer.Serialize(writer, pickOfTheDayLedgerOpenedEntryValue, options);
        }
        else if (value.TryGetPickOfTheDayLedgerUncommittedEntry(out var pickOfTheDayLedgerUncommittedEntryValue))
        {
            JsonSerializer.Serialize(writer, pickOfTheDayLedgerUncommittedEntryValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(PickOfTheDayLedgerEntry)} contains no valid value to serialize.");
        }
    }
}
