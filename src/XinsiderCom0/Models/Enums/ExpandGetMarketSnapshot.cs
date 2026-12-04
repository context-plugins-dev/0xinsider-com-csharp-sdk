using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ExpandGetMarketSnapshot>))]
public sealed class ExpandGetMarketSnapshot : OpenStringEnum<ExpandGetMarketSnapshot>
{
    private ExpandGetMarketSnapshot(string value) : base(value)
    {
    }

    public static readonly ExpandGetMarketSnapshot Trust = new("trust");

    public TResult Match<TResult>(Func<TResult> onTrust, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Trust => onTrust(),
            _ => otherwise(Value)
        };

    public void Match(Action onTrust, Action<string> otherwise)
    {
        if (this == Trust) onTrust();
        else otherwise(Value);
    }
}
