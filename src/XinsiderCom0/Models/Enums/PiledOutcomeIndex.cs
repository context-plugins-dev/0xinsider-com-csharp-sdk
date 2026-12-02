using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Provider binary-column selector: 0 selects outcome_yes/token_id_yes; 1 selects outcome_no/token_id_no. It does not identify home/away or a participant. Use piled_side together with title/event context for display.
/// </summary>
[JsonConverter(typeof(IntEnumConverter<PiledOutcomeIndex>))]
public sealed record PiledOutcomeIndex : OpenIntEnum<PiledOutcomeIndex>
{
    private PiledOutcomeIndex(long value) : base(value)
    {
    }

    public static readonly PiledOutcomeIndex Value0 = new(0L);

    public static readonly PiledOutcomeIndex Value1 = new(1L);

    public TResult Match<TResult>(Func<TResult> onValue0, Func<TResult> onValue1, Func<long, TResult> otherwise) =>
        this switch
        {
            _ when this == Value0 => onValue0(),
            _ when this == Value1 => onValue1(),
            _ => otherwise(Value)
        };

    public void Match(Action onValue0, Action onValue1, Action<long> otherwise)
    {
        if (this == Value0) onValue0();
        else if (this == Value1) onValue1();
        else otherwise(Value);
    }
}
