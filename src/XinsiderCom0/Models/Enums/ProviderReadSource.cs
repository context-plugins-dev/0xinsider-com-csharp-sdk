using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Whether the provider holder page came from the shared cache or a live provider read.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProviderReadSource>))]
public sealed record ProviderReadSource : OpenStringEnum<ProviderReadSource>
{
    private ProviderReadSource(string value) : base(value)
    {
    }

    public static readonly ProviderReadSource Cached = new("cached");

    public static readonly ProviderReadSource Live = new("live");

    public TResult Match<TResult>(Func<TResult> onCached, Func<TResult> onLive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cached => onCached(),
            _ when this == Live => onLive(),
            _ => otherwise(Value)
        };

    public void Match(Action onCached, Action onLive, Action<string> otherwise)
    {
        if (this == Cached) onCached();
        else if (this == Live) onLive();
        else otherwise(Value);
    }
}
