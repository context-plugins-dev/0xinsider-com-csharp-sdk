using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Why <c>category_win_rate</c> is present or absent: <c>measured</c> (rate present), <c>not_enough_data</c> (under the floor of 5 decided markets in the category), or <c>unavailable</c> (the market has no canonical category, or the read failed; retry later). Always present on this route.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CategoryWinRateStatus>))]
public sealed record CategoryWinRateStatus : OpenStringEnum<CategoryWinRateStatus>
{
    private CategoryWinRateStatus(string value) : base(value)
    {
    }

    public static readonly CategoryWinRateStatus Measured = new("measured");

    public static readonly CategoryWinRateStatus NotEnoughData = new("not_enough_data");

    public static readonly CategoryWinRateStatus Unavailable = new("unavailable");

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
