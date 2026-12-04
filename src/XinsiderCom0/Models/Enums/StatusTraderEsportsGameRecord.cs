using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// The same rule as the parent record: measured when decided cleared min_decided_for_win_rate, not_enough_data when the counts are real but the sample is under the floor. A chip on a market in this game shows this row's rate when it is measured and the Esports bucket's otherwise.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusTraderEsportsGameRecord>))]
public sealed class StatusTraderEsportsGameRecord : OpenStringEnum<StatusTraderEsportsGameRecord>
{
    private StatusTraderEsportsGameRecord(string value) : base(value)
    {
    }

    public static readonly StatusTraderEsportsGameRecord Measured = new("measured");

    public static readonly StatusTraderEsportsGameRecord NotEnoughData = new("not_enough_data");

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
