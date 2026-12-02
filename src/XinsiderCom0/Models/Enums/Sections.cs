using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Sections>))]
public sealed record Sections : OpenStringEnum<Sections>
{
    private Sections(string value) : base(value)
    {
    }

    public static readonly Sections Entries = new("entries");

    public static readonly Sections Stats = new("stats");

    public static readonly Sections Monthly = new("monthly");

    public static readonly Sections YearTotals = new("year_totals");

    public static readonly Sections Drawdown = new("drawdown");

    public TResult Match<TResult>(Func<TResult> onEntries,
        Func<TResult> onStats,
        Func<TResult> onMonthly,
        Func<TResult> onYearTotals,
        Func<TResult> onDrawdown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Entries => onEntries(),
            _ when this == Stats => onStats(),
            _ when this == Monthly => onMonthly(),
            _ when this == YearTotals => onYearTotals(),
            _ when this == Drawdown => onDrawdown(),
            _ => otherwise(Value)
        };

    public void Match(Action onEntries,
        Action onStats,
        Action onMonthly,
        Action onYearTotals,
        Action onDrawdown,
        Action<string> otherwise)
    {
        if (this == Entries) onEntries();
        else if (this == Stats) onStats();
        else if (this == Monthly) onMonthly();
        else if (this == YearTotals) onYearTotals();
        else if (this == Drawdown) onDrawdown();
        else otherwise(Value);
    }
}
