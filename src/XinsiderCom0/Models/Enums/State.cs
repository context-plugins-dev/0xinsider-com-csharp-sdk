using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed record State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State Pending = new("pending");

    public static readonly State Won = new("won");

    public static readonly State Lost = new("lost");

    public static readonly State Void = new("void");

    public static readonly State Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onWon,
        Func<TResult> onLost,
        Func<TResult> onVoid,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Won => onWon(),
            _ when this == Lost => onLost(),
            _ when this == Void => onVoid(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onWon,
        Action onLost,
        Action onVoid,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Won) onWon();
        else if (this == Lost) onLost();
        else if (this == Void) onVoid();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
