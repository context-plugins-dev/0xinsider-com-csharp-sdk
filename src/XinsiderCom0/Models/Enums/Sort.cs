using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Sort>))]
public sealed record Sort : OpenStringEnum<Sort>
{
    private Sort(string value) : base(value)
    {
    }

    public static readonly Sort Recent = new("recent");

    public static readonly Sort Largest = new("largest");

    public static readonly Sort Payout = new("payout");

    public TResult Match<TResult>(Func<TResult> onRecent,
        Func<TResult> onLargest,
        Func<TResult> onPayout,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Recent => onRecent(),
            _ when this == Largest => onLargest(),
            _ when this == Payout => onPayout(),
            _ => otherwise(Value)
        };

    public void Match(Action onRecent, Action onLargest, Action onPayout, Action<string> otherwise)
    {
        if (this == Recent) onRecent();
        else if (this == Largest) onLargest();
        else if (this == Payout) onPayout();
        else otherwise(Value);
    }
}
