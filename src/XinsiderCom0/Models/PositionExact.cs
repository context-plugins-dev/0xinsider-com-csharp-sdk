using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Lossless position atoms from <c>wallet_positions</c>. <c>shares</c> and <c>current_value_usd</c> are required when this object is present; other source values are omitted when the mirror has no verified value.
/// </summary>
public record PositionExact
{
    /// <summary>
    /// A lossless decimal atom rendered from the canonical NUMERIC or provider value. The value is a decimal string and must be parsed with a decimal library; it is never a display string and must not be converted through a binary float. <c>scale</c> is the source decimal scale. The field is omitted when its source is unavailable.
    /// </summary>
    [JsonPropertyName("shares")]
    public required ExactDecimal Shares
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A lossless decimal atom rendered from the canonical NUMERIC or provider value. The value is a decimal string and must be parsed with a decimal library; it is never a display string and must not be converted through a binary float. <c>scale</c> is the source decimal scale. The field is omitted when its source is unavailable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cost_basis_usd")]
    public ExactDecimal? CostBasisUsd { get; init; }

    /// <summary>
    /// Exact derived price: <c>wallet_positions.cost_basis_usd / wallet_positions.shares</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("avg_price")]
    public ExactDecimalPositionExact? AvgPrice { get; init; }

    /// <summary>
    /// A lossless decimal atom rendered from the canonical NUMERIC or provider value. The value is a decimal string and must be parsed with a decimal library; it is never a display string and must not be converted through a binary float. <c>scale</c> is the source decimal scale. The field is omitted when its source is unavailable.
    /// </summary>
    [JsonPropertyName("current_value_usd")]
    public required ExactDecimal CurrentValueUsd
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A lossless decimal atom rendered from the canonical NUMERIC or provider value. The value is a decimal string and must be parsed with a decimal library; it is never a display string and must not be converted through a binary float. <c>scale</c> is the source decimal scale. The field is omitted when its source is unavailable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("initial_value_usd")]
    public ExactDecimal? InitialValueUsd { get; init; }

    /// <summary>
    /// A lossless decimal atom rendered from the canonical NUMERIC or provider value. The value is a decimal string and must be parsed with a decimal library; it is never a display string and must not be converted through a binary float. <c>scale</c> is the source decimal scale. The field is omitted when its source is unavailable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cash_pnl")]
    public ExactDecimal? CashPnl { get; init; }

    /// <summary>
    /// A lossless decimal atom rendered from the canonical NUMERIC or provider value. The value is a decimal string and must be parsed with a decimal library; it is never a display string and must not be converted through a binary float. <c>scale</c> is the source decimal scale. The field is omitted when its source is unavailable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("realized_pnl")]
    public ExactDecimal? RealizedPnl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
