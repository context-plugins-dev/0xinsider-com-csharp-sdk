using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Shape the provider score string was parsed into. <c>two_side</c> is one aggregate per side (basketball <c>105-98</c>), <c>multi_set</c> is per-set columns (tennis <c>6-7(5-7), 6-0, 1-0</c>), <c>esports_series</c> is a maps/sets/format triplet (<c>000-000|2-0|Bo3</c>). Omitted when the score could not be parsed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScoreFormat>))]
public sealed record ScoreFormat : OpenStringEnum<ScoreFormat>
{
    private ScoreFormat(string value) : base(value)
    {
    }

    public static readonly ScoreFormat TwoSide = new("two_side");

    public static readonly ScoreFormat MultiSet = new("multi_set");

    public static readonly ScoreFormat EsportsSeries = new("esports_series");

    public TResult Match<TResult>(Func<TResult> onTwoSide,
        Func<TResult> onMultiSet,
        Func<TResult> onEsportsSeries,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TwoSide => onTwoSide(),
            _ when this == MultiSet => onMultiSet(),
            _ when this == EsportsSeries => onEsportsSeries(),
            _ => otherwise(Value)
        };

    public void Match(Action onTwoSide, Action onMultiSet, Action onEsportsSeries, Action<string> otherwise)
    {
        if (this == TwoSide) onTwoSide();
        else if (this == MultiSet) onMultiSet();
        else if (this == EsportsSeries) onEsportsSeries();
        else otherwise(Value);
    }
}
