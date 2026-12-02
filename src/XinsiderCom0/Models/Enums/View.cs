using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<View>))]
public sealed record View : OpenStringEnum<View>
{
    private View(string value) : base(value)
    {
    }

    public static readonly View Board = new("board");

    public static readonly View Signals = new("signals");

    public static readonly View Observations = new("observations");

    public TResult Match<TResult>(Func<TResult> onBoard,
        Func<TResult> onSignals,
        Func<TResult> onObservations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Board => onBoard(),
            _ when this == Signals => onSignals(),
            _ when this == Observations => onObservations(),
            _ => otherwise(Value)
        };

    public void Match(Action onBoard, Action onSignals, Action onObservations, Action<string> otherwise)
    {
        if (this == Board) onBoard();
        else if (this == Signals) onSignals();
        else if (this == Observations) onObservations();
        else otherwise(Value);
    }
}
