using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models.AnyOf;

/// <summary>
/// Optional JSON-serializable error data.
/// </summary>
[JsonConverter(typeof(Data0XinsiderComMcpApiConverter))]
public record Data0XinsiderComMcpApi
{
    private readonly Optional<object> _anonymousObjectValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private readonly Optional<string> _stringValue;

    private readonly Optional<double> _doubleValue;

    private readonly Optional<bool> _boolValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Data0XinsiderComMcpApi(Optional<object> anonymousObjectValue,
        Optional<JsonElement> jsonElementValue,
        Optional<string> stringValue,
        Optional<double> doubleValue,
        Optional<bool> boolValue,
        Optional<UnknownArm> unknownValue)
    {
        _anonymousObjectValue = anonymousObjectValue;
        _jsonElementValue = jsonElementValue;
        _stringValue = stringValue;
        _doubleValue = doubleValue;
        _boolValue = boolValue;
        _unknownValue = unknownValue;
    }

    public static Data0XinsiderComMcpApi AnonymousObject(object value) =>
        new(Optional<object>.Some(value), default, default, default, default, default);

    public static Data0XinsiderComMcpApi JsonElement(JsonElement value) =>
        new(default, Optional<JsonElement>.Some(value), default, default, default, default);

    public static Data0XinsiderComMcpApi String(string value) =>
        new(default, default, Optional<string>.Some(value), default, default, default);

    public static Data0XinsiderComMcpApi Double(double value) =>
        new(default, default, default, Optional<double>.Some(value), default, default);

    public static Data0XinsiderComMcpApi Bool(bool value) =>
        new(default, default, default, default, Optional<bool>.Some(value), default);

    internal static Data0XinsiderComMcpApi Unknown(JsonElement value) =>
        new(default, default, default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetAnonymousObject([NotNullWhen(true)] out object? value) =>
        _anonymousObjectValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetString([NotNullWhen(true)] out string? value) => _stringValue.TryGetValue(out value);

    public bool TryGetDouble(out double value) => _doubleValue.TryGetValue(out value);

    public bool TryGetBool(out bool value) => _boolValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Data0XinsiderComMcpApi(string value) => String(value);

    public static implicit operator Data0XinsiderComMcpApi(double value) => Double(value);

    public static implicit operator Data0XinsiderComMcpApi(bool value) => Bool(value);

    public TResult Match<TResult>(Func<object, TResult> onAnonymousObject,
        Func<JsonElement, TResult> onJsonElement,
        Func<string, TResult> onString,
        Func<double, TResult> onDouble,
        Func<bool, TResult> onBool,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAnonymousObject(out var anonymousObjectValue) => onAnonymousObject(anonymousObjectValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetString(out var stringValue) => onString(stringValue),
            _ when TryGetDouble(out var doubleValue) => onDouble(doubleValue),
            _ when TryGetBool(out var boolValue) => onBool(boolValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Data0XinsiderComMcpApi)} holds no value.")
        };

    public void Match(Action<object> onAnonymousObject,
        Action<JsonElement> onJsonElement,
        Action<string> onString,
        Action<double> onDouble,
        Action<bool> onBool,
        Action<JsonElement> otherwise)
    {
        if (TryGetAnonymousObject(out var anonymousObjectValue)) onAnonymousObject(anonymousObjectValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetString(out var stringValue)) onString(stringValue);
        else if (TryGetDouble(out var doubleValue)) onDouble(doubleValue);
        else if (TryGetBool(out var boolValue)) onBool(boolValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Data0XinsiderComMcpApi)} holds no value.");
    }
}

file sealed class Data0XinsiderComMcpApiConverter : JsonConverter<Data0XinsiderComMcpApi>
{
    public override Data0XinsiderComMcpApi Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<object>(root, options, out var anonymousObjectValue))
        {
            return Data0XinsiderComMcpApi.AnonymousObject(anonymousObjectValue);
        }
        if (JsonSerializer.TryDeserialize<JsonElement>(root, options, out var jsonElementValue))
        {
            return Data0XinsiderComMcpApi.JsonElement(jsonElementValue);
        }
        if (root.ValueKind == JsonValueKind.String)
        {
            var value = root.GetString()!;
            return Data0XinsiderComMcpApi.String(value);
        }
        if (JsonSerializer.TryDeserialize<double>(root, options, out var doubleValue))
        {
            return Data0XinsiderComMcpApi.Double(doubleValue);
        }
        if (JsonSerializer.TryDeserialize<bool>(root, options, out var boolValue))
        {
            return Data0XinsiderComMcpApi.Bool(boolValue);
        }
        return Data0XinsiderComMcpApi.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Data0XinsiderComMcpApi value, JsonSerializerOptions options)
    {
        if (value.TryGetAnonymousObject(out var anonymousObjectValue))
        {
            JsonSerializer.Serialize(writer, anonymousObjectValue, options);
        }
        else if (value.TryGetJsonElement(out var jsonElementValue))
        {
            JsonSerializer.Serialize(writer, jsonElementValue, options);
        }
        else if (value.TryGetString(out var stringValue))
        {
            JsonSerializer.Serialize(writer, stringValue, options);
        }
        else if (value.TryGetDouble(out var doubleValue))
        {
            JsonSerializer.Serialize(writer, doubleValue, options);
        }
        else if (value.TryGetBool(out var boolValue))
        {
            JsonSerializer.Serialize(writer, boolValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Data0XinsiderComMcpApi)} contains no valid value to serialize.");
        }
    }
}
