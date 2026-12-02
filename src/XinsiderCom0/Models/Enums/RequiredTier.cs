using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// The account or paid tier needed to open this unresolved rank.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RequiredTier>))]
public sealed record RequiredTier : OpenStringEnum<RequiredTier>
{
    private RequiredTier(string value) : base(value)
    {
    }

    public static readonly RequiredTier Account = new("account");

    public static readonly RequiredTier Insider = new("insider");

    public static readonly RequiredTier Max = new("max");

    public TResult Match<TResult>(Func<TResult> onAccount,
        Func<TResult> onInsider,
        Func<TResult> onMax,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Account => onAccount(),
            _ when this == Insider => onInsider(),
            _ when this == Max => onMax(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccount, Action onInsider, Action onMax, Action<string> otherwise)
    {
        if (this == Account) onAccount();
        else if (this == Insider) onInsider();
        else if (this == Max) onMax();
        else otherwise(Value);
    }
}
