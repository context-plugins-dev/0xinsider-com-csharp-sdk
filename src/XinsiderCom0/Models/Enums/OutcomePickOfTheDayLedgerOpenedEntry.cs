using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// How the pick settled. Never pending: a pending pick is a sealed entry.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutcomePickOfTheDayLedgerOpenedEntry>))]
public sealed class OutcomePickOfTheDayLedgerOpenedEntry : OpenStringEnum<OutcomePickOfTheDayLedgerOpenedEntry>
{
    private OutcomePickOfTheDayLedgerOpenedEntry(string value) : base(value)
    {
    }

    public static readonly OutcomePickOfTheDayLedgerOpenedEntry Win = new("win");

    public static readonly OutcomePickOfTheDayLedgerOpenedEntry Loss = new("loss");

    public static readonly OutcomePickOfTheDayLedgerOpenedEntry Void = new("void");

    public TResult Match<TResult>(Func<TResult> onWin,
        Func<TResult> onLoss,
        Func<TResult> onVoid,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Win => onWin(),
            _ when this == Loss => onLoss(),
            _ when this == Void => onVoid(),
            _ => otherwise(Value)
        };

    public void Match(Action onWin, Action onLoss, Action onVoid, Action<string> otherwise)
    {
        if (this == Win) onWin();
        else if (this == Loss) onLoss();
        else if (this == Void) onVoid();
        else otherwise(Value);
    }
}
