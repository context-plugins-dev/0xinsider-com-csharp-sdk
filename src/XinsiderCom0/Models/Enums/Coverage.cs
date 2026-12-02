using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Sections represented by the artifact. JSON and NDJSON carry the full envelope and trades; CSV carries trade rows only.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Coverage>))]
public sealed record Coverage : OpenStringEnum<Coverage>
{
    private Coverage(string value) : base(value)
    {
    }

    public static readonly Coverage FullEnvelopeAndTrades = new("full_envelope_and_trades");

    public static readonly Coverage TradesOnly = new("trades_only");

    public TResult Match<TResult>(Func<TResult> onFullEnvelopeAndTrades,
        Func<TResult> onTradesOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FullEnvelopeAndTrades => onFullEnvelopeAndTrades(),
            _ when this == TradesOnly => onTradesOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onFullEnvelopeAndTrades, Action onTradesOnly, Action<string> otherwise)
    {
        if (this == FullEnvelopeAndTrades) onFullEnvelopeAndTrades();
        else if (this == TradesOnly) onTradesOnly();
        else otherwise(Value);
    }
}
