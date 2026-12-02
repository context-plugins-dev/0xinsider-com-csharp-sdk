using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// complete: the page carries every durable event matching the filters after the cursor below the commit horizon, up to limit. caught_up: nothing matching after the cursor is visible below the horizon; read pending_beyond_horizon to tell an idle stream from held rows, and note next_cursor has still advanced to the horizon.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status0XinsiderComEventsApi>))]
public sealed record Status0XinsiderComEventsApi : OpenStringEnum<Status0XinsiderComEventsApi>
{
    private Status0XinsiderComEventsApi(string value) : base(value)
    {
    }

    public static readonly Status0XinsiderComEventsApi Complete = new("complete");

    public static readonly Status0XinsiderComEventsApi CaughtUp = new("caught_up");

    public TResult Match<TResult>(Func<TResult> onComplete,
        Func<TResult> onCaughtUp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Complete => onComplete(),
            _ when this == CaughtUp => onCaughtUp(),
            _ => otherwise(Value)
        };

    public void Match(Action onComplete, Action onCaughtUp, Action<string> otherwise)
    {
        if (this == Complete) onComplete();
        else if (this == CaughtUp) onCaughtUp();
        else otherwise(Value);
    }
}
