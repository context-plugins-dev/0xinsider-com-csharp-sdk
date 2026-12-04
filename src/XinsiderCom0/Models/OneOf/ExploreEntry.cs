using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models.OneOf;

[JsonConverter(typeof(ExploreEntryConverter))]
public record ExploreEntry
{
    private readonly Optional<ExploreGroup> _exploreGroupValue;

    private readonly Optional<ExploreStandalone> _exploreStandaloneValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ExploreEntry(Optional<ExploreGroup> exploreGroupValue,
        Optional<ExploreStandalone> exploreStandaloneValue,
        Optional<UnknownArm> unknownValue)
    {
        _exploreGroupValue = exploreGroupValue;
        _exploreStandaloneValue = exploreStandaloneValue;
        _unknownValue = unknownValue;
    }

    public static ExploreEntry ExploreGroup(ExploreGroup value) =>
        new(Optional<ExploreGroup>.Some(value), default, default);

    public static ExploreEntry ExploreStandalone(ExploreStandalone value) =>
        new(default, Optional<ExploreStandalone>.Some(value), default);

    internal static ExploreEntry Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetExploreGroup([NotNullWhen(true)] out ExploreGroup? value) =>
        _exploreGroupValue.TryGetValue(out value);

    public bool TryGetExploreStandalone([NotNullWhen(true)] out ExploreStandalone? value) =>
        _exploreStandaloneValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ExploreEntry(ExploreGroup value) => ExploreGroup(value);

    public static implicit operator ExploreEntry(ExploreStandalone value) => ExploreStandalone(value);

    public TResult Match<TResult>(Func<ExploreGroup, TResult> onExploreGroup,
        Func<ExploreStandalone, TResult> onExploreStandalone,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetExploreGroup(out var exploreGroupValue) => onExploreGroup(exploreGroupValue),
            _ when TryGetExploreStandalone(out var exploreStandaloneValue) => onExploreStandalone(
                exploreStandaloneValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ExploreEntry)} holds no value.")
        };

    public void Match(Action<ExploreGroup> onExploreGroup,
        Action<ExploreStandalone> onExploreStandalone,
        Action<JsonElement> otherwise)
    {
        if (TryGetExploreGroup(out var exploreGroupValue)) onExploreGroup(exploreGroupValue);
        else if (TryGetExploreStandalone(out var exploreStandaloneValue)) onExploreStandalone(exploreStandaloneValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ExploreEntry)} holds no value.");
    }

    public virtual bool Equals(ExploreEntry? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetExploreGroup(out var value) => other.TryGetExploreGroup(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetExploreStandalone(out var value) => other.TryGetExploreStandalone(out var otherValue)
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

        if (TryGetExploreGroup(out var exploreGroupValue))
        {
            hash.Add(0);
            hash.AddValue(exploreGroupValue);
        }
        else if (TryGetExploreStandalone(out var exploreStandaloneValue))
        {
            hash.Add(1);
            hash.AddValue(exploreStandaloneValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ExploreEntryConverter : JsonConverter<ExploreEntry>
{
    public override ExploreEntry Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (!root.TryGetProperty("type", out var typeProperty) || typeProperty.ValueKind != JsonValueKind.String)
        {
            throw new JsonException("Missing or non-string 'type' discriminator field");
        }
        return typeProperty.GetString() switch
        {
            "group" => ExploreEntry.ExploreGroup(root.Deserialize<ExploreGroup>(options)!),
            "standalone" => ExploreEntry.ExploreStandalone(root.Deserialize<ExploreStandalone>(options)!),
            _ => ExploreEntry.Unknown(root)
        };
    }

    public override void Write(Utf8JsonWriter writer, ExploreEntry value, JsonSerializerOptions options)
    {
        if (value.TryGetExploreGroup(out var exploreGroupValue))
        {
            JsonSerializer.Serialize(writer, exploreGroupValue, options);
        }
        else if (value.TryGetExploreStandalone(out var exploreStandaloneValue))
        {
            JsonSerializer.Serialize(writer, exploreStandaloneValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(ExploreEntry)} contains no valid value to serialize.");
        }
    }
}
