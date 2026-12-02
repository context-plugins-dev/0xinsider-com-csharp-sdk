using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Persisted scorer track. Null when a legacy row has no stored track label.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SuspicionTrack>))]
public sealed record SuspicionTrack : OpenStringEnum<SuspicionTrack>
{
    private SuspicionTrack(string value) : base(value)
    {
    }

    public static readonly SuspicionTrack Whale = new("whale");

    public static readonly SuspicionTrack FreshConviction = new("fresh_conviction");

    public static readonly SuspicionTrack SlicedPosition = new("sliced_position");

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
