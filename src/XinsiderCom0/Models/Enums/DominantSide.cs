using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// <c>yes</c> when <c>net_flow_usd</c> is 0 or more, else <c>no</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DominantSide>))]
public sealed record DominantSide : OpenStringEnum<DominantSide>
{
    private DominantSide(string value) : base(value)
    {
    }

    public static readonly DominantSide Yes = new("yes");

    public static readonly DominantSide No = new("no");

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
