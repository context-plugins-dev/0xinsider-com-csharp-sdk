using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// How the pick settled, or pending.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Outcome20XinsiderComPickOfTheDayApi>))]
public sealed record Outcome20XinsiderComPickOfTheDayApi : OpenStringEnum<Outcome20XinsiderComPickOfTheDayApi>
{
    private Outcome20XinsiderComPickOfTheDayApi(string value) : base(value)
    {
    }

    public static readonly Outcome20XinsiderComPickOfTheDayApi Pending = new("pending");

    public static readonly Outcome20XinsiderComPickOfTheDayApi Win = new("win");

    public static readonly Outcome20XinsiderComPickOfTheDayApi Loss = new("loss");

    public static readonly Outcome20XinsiderComPickOfTheDayApi Void = new("void");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onWin,
        Func<TResult> onLoss,
        Func<TResult> onVoid,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Win => onWin(),
            _ when this == Loss => onLoss(),
            _ when this == Void => onVoid(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onWin, Action onLoss, Action onVoid, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Win) onWin();
        else if (this == Loss) onLoss();
        else if (this == Void) onVoid();
        else otherwise(Value);
    }
}
