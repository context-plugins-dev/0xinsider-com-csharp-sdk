using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Directional evidence provenance for Edge Hunter signals collections. The default board carries this provenance in data.directional_source and omits this optional meta field.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DirectionalSource>))]
public sealed record DirectionalSource : OpenStringEnum<DirectionalSource>
{
    private DirectionalSource(string value) : base(value)
    {
    }

    public static readonly DirectionalSource Live = new("live");

    public static readonly DirectionalSource Degraded = new("degraded");

    public TResult Match<TResult>(Func<TResult> onLive, Func<TResult> onDegraded, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Live => onLive(),
            _ when this == Degraded => onDegraded(),
            _ => otherwise(Value)
        };

    public void Match(Action onLive, Action onDegraded, Action<string> otherwise)
    {
        if (this == Live) onLive();
        else if (this == Degraded) onDegraded();
        else otherwise(Value);
    }
}
