using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Index of the backed outcome within the market.
/// </summary>
[JsonConverter(typeof(IntEnumConverter<PickOutcomeIndex>))]
public sealed record PickOutcomeIndex : OpenIntEnum<PickOutcomeIndex>
{
    private PickOutcomeIndex(long value) : base(value)
    {
    }

    public static readonly PickOutcomeIndex Value0 = new(0L);

    public static readonly PickOutcomeIndex Value1 = new(1L);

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
