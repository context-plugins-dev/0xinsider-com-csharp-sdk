using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// The outcome this wallet nets to. A wallet holding both outcomes is listed once, on its net side; see <c>other_outcome_shares</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SideMarketHolder>))]
public sealed class SideMarketHolder : OpenStringEnum<SideMarketHolder>
{
    private SideMarketHolder(string value) : base(value)
    {
    }

    public static readonly SideMarketHolder Yes = new("YES");

    public static readonly SideMarketHolder No = new("NO");

    public TResult Match<TResult>(Func<TResult> onYes, Func<TResult> onNo, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Yes => onYes(),
            _ when this == No => onNo(),
            _ => otherwise(Value)
        };

    public void Match(Action onYes, Action onNo, Action<string> otherwise)
    {
        if (this == Yes) onYes();
        else if (this == No) onNo();
        else otherwise(Value);
    }
}
