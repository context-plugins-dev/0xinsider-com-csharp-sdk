using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Kind0XinsiderComReportsApi>))]
public sealed record Kind0XinsiderComReportsApi : OpenStringEnum<Kind0XinsiderComReportsApi>
{
    private Kind0XinsiderComReportsApi(string value) : base(value)
    {
    }

    public static readonly Kind0XinsiderComReportsApi Daily = new("daily");

    public static readonly Kind0XinsiderComReportsApi Weekly = new("weekly");

    public static readonly Kind0XinsiderComReportsApi Monthly = new("monthly");

    public TResult Match<TResult>(Func<TResult> onDaily,
        Func<TResult> onWeekly,
        Func<TResult> onMonthly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Daily => onDaily(),
            _ when this == Weekly => onWeekly(),
            _ when this == Monthly => onMonthly(),
            _ => otherwise(Value)
        };

    public void Match(Action onDaily, Action onWeekly, Action onMonthly, Action<string> otherwise)
    {
        if (this == Daily) onDaily();
        else if (this == Weekly) onWeekly();
        else if (this == Monthly) onMonthly();
        else otherwise(Value);
    }
}
