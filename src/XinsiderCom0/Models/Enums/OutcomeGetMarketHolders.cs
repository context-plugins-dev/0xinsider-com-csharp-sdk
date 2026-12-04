using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<OutcomeGetMarketHolders>))]
public sealed class OutcomeGetMarketHolders : OpenStringEnum<OutcomeGetMarketHolders>
{
    private OutcomeGetMarketHolders(string value) : base(value)
    {
    }

    public static readonly OutcomeGetMarketHolders Yes = new("yes");

    public static readonly OutcomeGetMarketHolders No = new("no");

    public static readonly OutcomeGetMarketHolders All = new("all");

    public TResult Match<TResult>(Func<TResult> onYes,
        Func<TResult> onNo,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Yes => onYes(),
            _ when this == No => onNo(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onYes, Action onNo, Action onAll, Action<string> otherwise)
    {
        if (this == Yes) onYes();
        else if (this == No) onNo();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
