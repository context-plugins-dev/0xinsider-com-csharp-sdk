using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Polymarket exchange contract that emitted the execution: <c>ctf_v2</c> the CTF Exchange v2, <c>neg_risk_ctf_v2</c> the Neg Risk CTF Exchange v2, <c>exchange_v3</c> ExchangeV3, which settles Polymarket Protocol V2 binary and neg-risk markets. Treat an unknown value as another exchange.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExchangeFamily>))]
public sealed record ExchangeFamily : OpenStringEnum<ExchangeFamily>
{
    private ExchangeFamily(string value) : base(value)
    {
    }

    public static readonly ExchangeFamily CtfV2 = new("ctf_v2");

    public static readonly ExchangeFamily NegRiskCtfV2 = new("neg_risk_ctf_v2");

    public static readonly ExchangeFamily ExchangeV3 = new("exchange_v3");

    public TResult Match<TResult>(Func<TResult> onCtfV2,
        Func<TResult> onNegRiskCtfV2,
        Func<TResult> onExchangeV3,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CtfV2 => onCtfV2(),
            _ when this == NegRiskCtfV2 => onNegRiskCtfV2(),
            _ when this == ExchangeV3 => onExchangeV3(),
            _ => otherwise(Value)
        };

    public void Match(Action onCtfV2, Action onNegRiskCtfV2, Action onExchangeV3, Action<string> otherwise)
    {
        if (this == CtfV2) onCtfV2();
        else if (this == NegRiskCtfV2) onNegRiskCtfV2();
        else if (this == ExchangeV3) onExchangeV3();
        else otherwise(Value);
    }
}
