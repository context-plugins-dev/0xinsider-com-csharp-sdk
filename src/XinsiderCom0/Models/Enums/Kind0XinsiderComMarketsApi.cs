using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Kind0XinsiderComMarketsApi>))]
public sealed record Kind0XinsiderComMarketsApi : OpenStringEnum<Kind0XinsiderComMarketsApi>
{
    private Kind0XinsiderComMarketsApi(string value) : base(value)
    {
    }

    public static readonly Kind0XinsiderComMarketsApi Provider = new("provider");

    public static readonly Kind0XinsiderComMarketsApi Database = new("database");

    public static readonly Kind0XinsiderComMarketsApi Cache = new("cache");

    public static readonly Kind0XinsiderComMarketsApi Computed = new("computed");

    public static readonly Kind0XinsiderComMarketsApi ClientInput = new("client_input");

    public static readonly Kind0XinsiderComMarketsApi Unavailable = new("unavailable");

    public TResult Match<TResult>(Func<TResult> onProvider,
        Func<TResult> onDatabase,
        Func<TResult> onCache,
        Func<TResult> onComputed,
        Func<TResult> onClientInput,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Provider => onProvider(),
            _ when this == Database => onDatabase(),
            _ when this == Cache => onCache(),
            _ when this == Computed => onComputed(),
            _ when this == ClientInput => onClientInput(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onProvider,
        Action onDatabase,
        Action onCache,
        Action onComputed,
        Action onClientInput,
        Action onUnavailable,
        Action<string> otherwise)
    {
        if (this == Provider) onProvider();
        else if (this == Database) onDatabase();
        else if (this == Cache) onCache();
        else if (this == Computed) onComputed();
        else if (this == ClientInput) onClientInput();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
