using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Source of the leg facts.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Source>))]
public sealed record Source : OpenStringEnum<Source>
{
    private Source(string value) : base(value)
    {
    }

    public static readonly Source Markets = new("markets");

    public static readonly Source Provider = new("provider");

    public TResult Match<TResult>(Func<TResult> onMarkets, Func<TResult> onProvider, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Markets => onMarkets(),
            _ when this == Provider => onProvider(),
            _ => otherwise(Value)
        };

    public void Match(Action onMarkets, Action onProvider, Action<string> otherwise)
    {
        if (this == Markets) onMarkets();
        else if (this == Provider) onProvider();
        else otherwise(Value);
    }
}
