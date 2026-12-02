using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<MatchType>))]
public sealed record MatchType : OpenStringEnum<MatchType>
{
    private MatchType(string value) : base(value)
    {
    }

    public static readonly MatchType Complementary = new("COMPLEMENTARY");

    public static readonly MatchType Mint = new("MINT");

    public static readonly MatchType Merge = new("MERGE");

    public TResult Match<TResult>(Func<TResult> onComplementary,
        Func<TResult> onMint,
        Func<TResult> onMerge,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Complementary => onComplementary(),
            _ when this == Mint => onMint(),
            _ when this == Merge => onMerge(),
            _ => otherwise(Value)
        };

    public void Match(Action onComplementary, Action onMint, Action onMerge, Action<string> otherwise)
    {
        if (this == Complementary) onComplementary();
        else if (this == Mint) onMint();
        else if (this == Merge) onMerge();
        else otherwise(Value);
    }
}
