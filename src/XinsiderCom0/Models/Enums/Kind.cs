using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Editorial content kind.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Kind>))]
public sealed record Kind : OpenStringEnum<Kind>
{
    private Kind(string value) : base(value)
    {
    }

    public static readonly Kind Learn = new("learn");

    public static readonly Kind Glossary = new("glossary");

    public static readonly Kind Comparison = new("comparison");

    public static readonly Kind Research = new("research");

    public static readonly Kind Strategy = new("strategy");

    public TResult Match<TResult>(Func<TResult> onLearn,
        Func<TResult> onGlossary,
        Func<TResult> onComparison,
        Func<TResult> onResearch,
        Func<TResult> onStrategy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Learn => onLearn(),
            _ when this == Glossary => onGlossary(),
            _ when this == Comparison => onComparison(),
            _ when this == Research => onResearch(),
            _ when this == Strategy => onStrategy(),
            _ => otherwise(Value)
        };

    public void Match(Action onLearn,
        Action onGlossary,
        Action onComparison,
        Action onResearch,
        Action onStrategy,
        Action<string> otherwise)
    {
        if (this == Learn) onLearn();
        else if (this == Glossary) onGlossary();
        else if (this == Comparison) onComparison();
        else if (this == Research) onResearch();
        else if (this == Strategy) onStrategy();
        else otherwise(Value);
    }
}
