using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// The clock used for observed_at. board_snapshot is this service’s cache observation, not a provider source timestamp.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ObservationSource>))]
public sealed record ObservationSource : OpenStringEnum<ObservationSource>
{
    private ObservationSource(string value) : base(value)
    {
    }

    public static readonly ObservationSource BoardSnapshot = new("board_snapshot");

    public static readonly ObservationSource ClobDisplay = new("clob_display");

    public TResult Match<TResult>(Func<TResult> onBoardSnapshot,
        Func<TResult> onClobDisplay,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BoardSnapshot => onBoardSnapshot(),
            _ when this == ClobDisplay => onClobDisplay(),
            _ => otherwise(Value)
        };

    public void Match(Action onBoardSnapshot, Action onClobDisplay, Action<string> otherwise)
    {
        if (this == BoardSnapshot) onBoardSnapshot();
        else if (this == ClobDisplay) onClobDisplay();
        else otherwise(Value);
    }
}
