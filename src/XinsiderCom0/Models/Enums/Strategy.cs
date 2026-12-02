using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Strategy>))]
public sealed record Strategy : OpenStringEnum<Strategy>
{
    private Strategy(string value) : base(value)
    {
    }

    public static readonly Strategy CategoryFocused = new("category_focused");

    public static readonly Strategy Diversified = new("diversified");

    public static readonly Strategy HighActivity = new("high_activity");

    public static readonly Strategy Mixed = new("mixed");

    public static readonly Strategy TwoSided = new("two_sided");

    public static readonly Strategy Unclassified = new("unclassified");

    public TResult Match<TResult>(Func<TResult> onCategoryFocused,
        Func<TResult> onDiversified,
        Func<TResult> onHighActivity,
        Func<TResult> onMixed,
        Func<TResult> onTwoSided,
        Func<TResult> onUnclassified,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CategoryFocused => onCategoryFocused(),
            _ when this == Diversified => onDiversified(),
            _ when this == HighActivity => onHighActivity(),
            _ when this == Mixed => onMixed(),
            _ when this == TwoSided => onTwoSided(),
            _ when this == Unclassified => onUnclassified(),
            _ => otherwise(Value)
        };

    public void Match(Action onCategoryFocused,
        Action onDiversified,
        Action onHighActivity,
        Action onMixed,
        Action onTwoSided,
        Action onUnclassified,
        Action<string> otherwise)
    {
        if (this == CategoryFocused) onCategoryFocused();
        else if (this == Diversified) onDiversified();
        else if (this == HighActivity) onHighActivity();
        else if (this == Mixed) onMixed();
        else if (this == TwoSided) onTwoSided();
        else if (this == Unclassified) onUnclassified();
        else otherwise(Value);
    }
}
