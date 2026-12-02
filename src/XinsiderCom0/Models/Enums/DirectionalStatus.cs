using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Truthful state of the directional read, which classifies each graded holder by its fresh synced legs across the game's markets and, when holder_scan_complete is true, by Polymarket's currentValue on both outcomes of this market. A wider_holder row can remain emitted with unavailable and terminal wider_holder_emitted; in_play fails closed instead and terminates as in_play_directional_unavailable.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DirectionalStatus>))]
public sealed record DirectionalStatus : OpenStringEnum<DirectionalStatus>
{
    private DirectionalStatus(string value) : base(value)
    {
    }

    public static readonly DirectionalStatus Available = new("available");

    public static readonly DirectionalStatus UnknownUngrouped = new("unknown_ungrouped");

    public static readonly DirectionalStatus UnknownStale = new("unknown_stale");

    public static readonly DirectionalStatus Unavailable = new("unavailable");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onUnknownUngrouped,
        Func<TResult> onUnknownStale,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == UnknownUngrouped => onUnknownUngrouped(),
            _ when this == UnknownStale => onUnknownStale(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable,
        Action onUnknownUngrouped,
        Action onUnknownStale,
        Action onUnavailable,
        Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == UnknownUngrouped) onUnknownUngrouped();
        else if (this == UnknownStale) onUnknownStale();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
