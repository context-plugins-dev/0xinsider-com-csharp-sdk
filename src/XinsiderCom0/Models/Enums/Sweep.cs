using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// win when every decided pick on the day won, loss when every one lost, over at least three decided (win or loss) picks with nothing pending. Omitted for every other day. A void is not a result: it neither lifts a day over the floor nor spoils a sweep.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Sweep>))]
public sealed record Sweep : OpenStringEnum<Sweep>
{
    private Sweep(string value) : base(value)
    {
    }

    public static readonly Sweep Win = new("win");

    public static readonly Sweep Loss = new("loss");

    public TResult Match<TResult>(Func<TResult> onWin, Func<TResult> onLoss, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Win => onWin(),
            _ when this == Loss => onLoss(),
            _ => otherwise(Value)
        };

    public void Match(Action onWin, Action onLoss, Action<string> otherwise)
    {
        if (this == Win) onWin();
        else if (this == Loss) onLoss();
        else otherwise(Value);
    }
}
