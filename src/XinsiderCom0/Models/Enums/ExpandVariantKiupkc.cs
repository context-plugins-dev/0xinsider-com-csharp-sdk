using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ExpandVariantKiupkc>))]
public sealed class ExpandVariantKiupkc : OpenStringEnum<ExpandVariantKiupkc>
{
    private ExpandVariantKiupkc(string value) : base(value)
    {
    }

    public static readonly ExpandVariantKiupkc Strategy = new("strategy");

    public static readonly ExpandVariantKiupkc Categories = new("categories");

    public static readonly ExpandVariantKiupkc QuantMetrics = new("quant_metrics");

    public static readonly ExpandVariantKiupkc Trust = new("trust");

    public TResult Match<TResult>(Func<TResult> onStrategy,
        Func<TResult> onCategories,
        Func<TResult> onQuantMetrics,
        Func<TResult> onTrust,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Strategy => onStrategy(),
            _ when this == Categories => onCategories(),
            _ when this == QuantMetrics => onQuantMetrics(),
            _ when this == Trust => onTrust(),
            _ => otherwise(Value)
        };

    public void Match(Action onStrategy,
        Action onCategories,
        Action onQuantMetrics,
        Action onTrust,
        Action<string> otherwise)
    {
        if (this == Strategy) onStrategy();
        else if (this == Categories) onCategories();
        else if (this == QuantMetrics) onQuantMetrics();
        else if (this == Trust) onTrust();
        else otherwise(Value);
    }
}
