using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Which side of the game this market's YES leg pays. Soccer 1X2 legs are explicitly classified as home, draw or away by the provider projection. draw is a real value, not a competitor. Omitted when the provider projection cannot classify the leg, which is not the same as other.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Side0XinsiderComGamesApi>))]
public sealed record Side0XinsiderComGamesApi : OpenStringEnum<Side0XinsiderComGamesApi>
{
    private Side0XinsiderComGamesApi(string value) : base(value)
    {
    }

    public static readonly Side0XinsiderComGamesApi Home = new("home");

    public static readonly Side0XinsiderComGamesApi Away = new("away");

    public static readonly Side0XinsiderComGamesApi Draw = new("draw");

    public static readonly Side0XinsiderComGamesApi Other = new("other");

    public TResult Match<TResult>(Func<TResult> onHome,
        Func<TResult> onAway,
        Func<TResult> onDraw,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Home => onHome(),
            _ when this == Away => onAway(),
            _ when this == Draw => onDraw(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onHome, Action onAway, Action onDraw, Action onOther, Action<string> otherwise)
    {
        if (this == Home) onHome();
        else if (this == Away) onAway();
        else if (this == Draw) onDraw();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
