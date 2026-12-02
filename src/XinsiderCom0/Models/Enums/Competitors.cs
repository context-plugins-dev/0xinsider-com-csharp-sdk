using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// provider_ids when every side carries a provider id, labels when only the provider's names identify them, unavailable when neither exists. Do not join on names when this reads labels.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Competitors>))]
public sealed record Competitors : OpenStringEnum<Competitors>
{
    private Competitors(string value) : base(value)
    {
    }

    public static readonly Competitors ProviderIds = new("provider_ids");

    public static readonly Competitors Labels = new("labels");

    public static readonly Competitors Unavailable = new("unavailable");

    public TResult Match<TResult>(Func<TResult> onProviderIds,
        Func<TResult> onLabels,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ProviderIds => onProviderIds(),
            _ when this == Labels => onLabels(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onProviderIds, Action onLabels, Action onUnavailable, Action<string> otherwise)
    {
        if (this == ProviderIds) onProviderIds();
        else if (this == Labels) onLabels();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
