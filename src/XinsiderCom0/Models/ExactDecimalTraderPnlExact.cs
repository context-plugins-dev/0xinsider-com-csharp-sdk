using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Models;

/// <summary>
/// Native Polymarket realized P&amp;L plus credited maker and taker rebates, with fees included, from the trusted matching <c>trader_trading_pnl.net_realized_pnl</c> snapshot.
/// </summary>
public record ExactDecimalTraderPnlExact
{
    /// <summary>
    /// Plain decimal text at full source precision, including a minus sign for negative values and trailing zeros when the source scale carries them. Parse as an arbitrary-precision decimal.
    /// </summary>
    [JsonPropertyName("value")]
    [RegularExpression("^-?(0|[1-9][0-9]*)(\\.[0-9]+)?$")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Unit of the value, such as <c>USD</c>, <c>USD/share</c>, or <c>shares</c>.
    /// </summary>
    [JsonPropertyName("unit")]
    public required string Unit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Number of digits after the decimal point in <c>value</c>'s source atom.
    /// </summary>
    [JsonPropertyName("scale")]
    [Minimum(0)]
    public required int Scale { get; init; }

    /// <summary>
    /// Backend-owned source or derivation basis. Treat it as provenance, not as a display label.
    /// </summary>
    [JsonPropertyName("basis")]
    public required string Basis
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
