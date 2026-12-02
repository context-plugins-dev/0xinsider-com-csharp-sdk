using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models.OneOf;

[JsonConverter(typeof(GameMarketProviderPricesConverter))]
public record GameMarketProviderPrices
{
    private readonly Optional<GameMarketPricePaired> _gameMarketPricePairedValue;

    private readonly Optional<GameMarketPriceIncomplete> _gameMarketPriceIncompleteValue;

    private readonly Optional<GameMarketPriceInvalid> _gameMarketPriceInvalidValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private GameMarketProviderPrices(Optional<GameMarketPricePaired> gameMarketPricePairedValue,
        Optional<GameMarketPriceIncomplete> gameMarketPriceIncompleteValue,
        Optional<GameMarketPriceInvalid> gameMarketPriceInvalidValue,
        Optional<UnknownArm> unknownValue)
    {
        _gameMarketPricePairedValue = gameMarketPricePairedValue;
        _gameMarketPriceIncompleteValue = gameMarketPriceIncompleteValue;
        _gameMarketPriceInvalidValue = gameMarketPriceInvalidValue;
        _unknownValue = unknownValue;
    }

    public static GameMarketProviderPrices GameMarketPricePaired(GameMarketPricePaired value) =>
        new(Optional<GameMarketPricePaired>.Some(value), default, default, default);

    public static GameMarketProviderPrices GameMarketPriceIncomplete(GameMarketPriceIncomplete value) =>
        new(default, Optional<GameMarketPriceIncomplete>.Some(value), default, default);

    public static GameMarketProviderPrices GameMarketPriceInvalid(GameMarketPriceInvalid value) =>
        new(default, default, Optional<GameMarketPriceInvalid>.Some(value), default);

    internal static GameMarketProviderPrices Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetGameMarketPricePaired([NotNullWhen(true)] out GameMarketPricePaired? value) =>
        _gameMarketPricePairedValue.TryGetValue(out value);

    public bool TryGetGameMarketPriceIncomplete([NotNullWhen(true)] out GameMarketPriceIncomplete? value) =>
        _gameMarketPriceIncompleteValue.TryGetValue(out value);

    public bool TryGetGameMarketPriceInvalid([NotNullWhen(true)] out GameMarketPriceInvalid? value) =>
        _gameMarketPriceInvalidValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator GameMarketProviderPrices(GameMarketPricePaired value) =>
        GameMarketPricePaired(value);

    public static implicit operator GameMarketProviderPrices(GameMarketPriceIncomplete value) =>
        GameMarketPriceIncomplete(value);

    public static implicit operator GameMarketProviderPrices(GameMarketPriceInvalid value) =>
        GameMarketPriceInvalid(value);

    public TResult Match<TResult>(Func<GameMarketPricePaired, TResult> onGameMarketPricePaired,
        Func<GameMarketPriceIncomplete, TResult> onGameMarketPriceIncomplete,
        Func<GameMarketPriceInvalid, TResult> onGameMarketPriceInvalid,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGameMarketPricePaired(out var gameMarketPricePairedValue) => onGameMarketPricePaired(
                gameMarketPricePairedValue),
            _ when TryGetGameMarketPriceIncomplete(
                out var gameMarketPriceIncompleteValue) => onGameMarketPriceIncomplete(gameMarketPriceIncompleteValue),
            _ when TryGetGameMarketPriceInvalid(out var gameMarketPriceInvalidValue) => onGameMarketPriceInvalid(
                gameMarketPriceInvalidValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(GameMarketProviderPrices)} holds no value.")
        };

    public void Match(Action<GameMarketPricePaired> onGameMarketPricePaired,
        Action<GameMarketPriceIncomplete> onGameMarketPriceIncomplete,
        Action<GameMarketPriceInvalid> onGameMarketPriceInvalid,
        Action<JsonElement> otherwise)
    {
        if (TryGetGameMarketPricePaired(out var gameMarketPricePairedValue)) onGameMarketPricePaired(
            gameMarketPricePairedValue);
        else if (TryGetGameMarketPriceIncomplete(out var gameMarketPriceIncompleteValue)) onGameMarketPriceIncomplete(
            gameMarketPriceIncompleteValue);
        else if (TryGetGameMarketPriceInvalid(out var gameMarketPriceInvalidValue)) onGameMarketPriceInvalid(
            gameMarketPriceInvalidValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(GameMarketProviderPrices)} holds no value.");
    }
}

file sealed class GameMarketProviderPricesConverter : JsonConverter<GameMarketProviderPrices>
{
    public override GameMarketProviderPrices Read(ref Utf8JsonReader reader,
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
            "paired" => GameMarketProviderPrices.GameMarketPricePaired(root.Deserialize<GameMarketPricePaired>(
                options)!),
            "incomplete" => GameMarketProviderPrices.GameMarketPriceIncomplete(
                root.Deserialize<GameMarketPriceIncomplete>(options)!),
            "invalid" => GameMarketProviderPrices.GameMarketPriceInvalid(root.Deserialize<GameMarketPriceInvalid>(
                options)!),
            _ => GameMarketProviderPrices.Unknown(root)
        };
    }

    public override void Write(Utf8JsonWriter writer, GameMarketProviderPrices value, JsonSerializerOptions options)
    {
        if (value.TryGetGameMarketPricePaired(out var gameMarketPricePairedValue))
        {
            JsonSerializer.Serialize(writer, gameMarketPricePairedValue, options);
        }
        else if (value.TryGetGameMarketPriceIncomplete(out var gameMarketPriceIncompleteValue))
        {
            JsonSerializer.Serialize(writer, gameMarketPriceIncompleteValue, options);
        }
        else if (value.TryGetGameMarketPriceInvalid(out var gameMarketPriceInvalidValue))
        {
            JsonSerializer.Serialize(writer, gameMarketPriceInvalidValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(GameMarketProviderPrices)} contains no valid value to serialize.");
        }
    }
}
