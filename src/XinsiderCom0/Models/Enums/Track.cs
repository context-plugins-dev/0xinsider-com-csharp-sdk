using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// The scoring track that raised the flag.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Track>))]
public sealed record Track : OpenStringEnum<Track>
{
    private Track(string value) : base(value)
    {
    }

    public static readonly Track Whale = new("whale");

    public static readonly Track FreshConviction = new("fresh_conviction");

    public static readonly Track SlicedPosition = new("sliced_position");

    public TResult Match<TResult>(Func<TResult> onWhale,
        Func<TResult> onFreshConviction,
        Func<TResult> onSlicedPosition,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Whale => onWhale(),
            _ when this == FreshConviction => onFreshConviction(),
            _ when this == SlicedPosition => onSlicedPosition(),
            _ => otherwise(Value)
        };

    public void Match(Action onWhale, Action onFreshConviction, Action onSlicedPosition, Action<string> otherwise)
    {
        if (this == Whale) onWhale();
        else if (this == FreshConviction) onFreshConviction();
        else if (this == SlicedPosition) onSlicedPosition();
        else otherwise(Value);
    }
}
