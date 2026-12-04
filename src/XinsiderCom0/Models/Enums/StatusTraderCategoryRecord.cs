using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// measured: decided cleared min_decided_for_win_rate and win_rate carries the rate. not_enough_data: the counts are real but the sample is under the floor, so no percent is published. A failed read is an error response, never a status value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusTraderCategoryRecord>))]
public sealed class StatusTraderCategoryRecord : OpenStringEnum<StatusTraderCategoryRecord>
{
    private StatusTraderCategoryRecord(string value) : base(value)
    {
    }

    public static readonly StatusTraderCategoryRecord Measured = new("measured");

    public static readonly StatusTraderCategoryRecord NotEnoughData = new("not_enough_data");

    public TResult Match<TResult>(Func<TResult> onMeasured,
        Func<TResult> onNotEnoughData,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Measured => onMeasured(),
            _ when this == NotEnoughData => onNotEnoughData(),
            _ => otherwise(Value)
        };

    public void Match(Action onMeasured, Action onNotEnoughData, Action<string> otherwise)
    {
        if (this == Measured) onMeasured();
        else if (this == NotEnoughData) onNotEnoughData();
        else otherwise(Value);
    }
}
