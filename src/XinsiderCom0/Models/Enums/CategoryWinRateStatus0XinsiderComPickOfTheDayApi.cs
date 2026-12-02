using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Why <c>category_win_rate</c> is present or absent on a <c>display_holders</c> entry: <c>measured</c> (rate present), <c>not_enough_data</c> (the wallet is below the resolved-market floor of 5 in the category), or <c>unavailable</c> (the annotation read failed; retry later). Absent entirely on <c>holders</c> entries, legacy rows, and payloads predating the field -- absence means the roster was never annotated, not a small sample.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CategoryWinRateStatus0XinsiderComPickOfTheDayApi>))]
public sealed record CategoryWinRateStatus0XinsiderComPickOfTheDayApi : OpenStringEnum<CategoryWinRateStatus0XinsiderComPickOfTheDayApi>
{
    private CategoryWinRateStatus0XinsiderComPickOfTheDayApi(string value) : base(value)
    {
    }

    public static readonly CategoryWinRateStatus0XinsiderComPickOfTheDayApi Measured = new("measured");

    public static readonly CategoryWinRateStatus0XinsiderComPickOfTheDayApi NotEnoughData = new("not_enough_data");

    public static readonly CategoryWinRateStatus0XinsiderComPickOfTheDayApi Unavailable = new("unavailable");

    public TResult Match<TResult>(Func<TResult> onMeasured,
        Func<TResult> onNotEnoughData,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Measured => onMeasured(),
            _ when this == NotEnoughData => onNotEnoughData(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onMeasured, Action onNotEnoughData, Action onUnavailable, Action<string> otherwise)
    {
        if (this == Measured) onMeasured();
        else if (this == NotEnoughData) onNotEnoughData();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
